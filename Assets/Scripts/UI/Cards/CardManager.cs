using System.Linq;
using Data;
using Enemies;
using JUtils;
using Managers;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;



namespace UI.Cards
{
    public class CardManager : SingletonBehaviour<CardManager>
    {
        [SerializeField] private PickableCard _pickableCardPrefab;
        [SerializeField] private int _spawnAmount;
        [SerializeField] private CardFolder[] _cardFolders;

        private PickableCard[] _cards;
        
        private Random _random;

        private Button _button;
        private Image  _image;

        protected override void Awake()
        {
            base.Awake();
            _button = GetComponent<Button>();
            _image  = GetComponent<Image>();
        }


        private void Start()
        {
            _random = new Random(SeedProvider.seed);
        }


        [Button]
        public void SpawnCards()
        {
            _cards = new PickableCard[_spawnAmount];
            
            for(int i = 0; i < _spawnAmount; i++)
            {
                GameObject obj = Instantiate(_pickableCardPrefab.gameObject, transform);
                PickableCard pickableCard = obj.GetComponent<PickableCard>();
                pickableCard.card = RandomUniqueCard();
                
                _cards[i] = pickableCard;
            }
            
            _button.enabled = true;
            _image.enabled  = true;
        }


        public Card RandomUniqueCard()
        {
            while (true) {
                Card card = RandomCard();
                if (Contains(card)) continue;
                return card;
            }
        }


        public bool Contains(Card card)
        {
            Item item = card.item;
            return _cards.Any(picked => picked && picked.card.item == item);
        }


        private Card RandomCard()
        {
            int wave  = WaveSpawner.instance.currentWave;
            float[] rarities = new float[_cardFolders.Length];
            
            for (int i = 0; i < _cardFolders.Length; i++) {
                rarities[i] = _cardFolders[i].GetRarity(wave);
            }
            
            float total  = rarities.Sum();
            double target = _random.NextDouble() * total;
            
            for (int i = 0; i < rarities.Length; i++) {
                target -= rarities[i];
                if (target > 0) continue;

                return _cardFolders[i].cards.Random(_random);
            }
            
            return _cardFolders[0].cards.Random(_random);
            

            // var rarity = _random.Next(_raritySum);
            //     
            // if (rarity < _commonRarity)
            //     return _commonCards.Random(_random);
            //     
            // if (rarity < _rareRarity + _commonRarity)
            //     return _rareCards.Random(_random);
            //
            // if (WaveSpawner.instance.currentWave < _rateGettableAtWave)
            //     return _rareCards.Random(_random);
            //
            // return _epicCards.Random(_random);
        }
        
        
        public void CardPicked()
        {
            _button.enabled = false;
            _image.enabled  = false;
            
            foreach (PickableCard card in _cards) {
                Destroy(card.gameObject);
            }
            
            GameManager.instance.CardsSpawned();

            _cards = null;
        }
    }



    [System.Serializable]
    public struct CardFolder
    {
        public string         name;
        public CardRarity     rarity;
        public Texture2D      cardTexture;
        public AnimationCurve rarityCurve;

        public Card[] cards => _cards ??= GetCardsInFolder();
        private Card[] _cards;


        public Card[] GetCardsInFolder()
        {
            Card[] loaded = Resources.LoadAll<Card>($"cards/{name}");

            foreach (Card card in loaded) {
                card.rarity  = rarity;
                card.texture = cardTexture;
            }
            
            return loaded;
        }


        public float GetRarity(int wave) => rarityCurve.Evaluate(wave);
    }
}
