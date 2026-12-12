using System;

using TMPro;

using UI.Inventory;

using UnityEngine;
using UnityEngine.UI;



namespace UI.Cards
{
    
    [RequireComponent(typeof(Button))]
    public class PickableCard : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private TMP_Text _cardText;
        [SerializeField] private TMP_Text _amountText;
        [SerializeField] private RawImage _cardImage;
        
        [Header("Color")]
        [SerializeField] private Color _commonColor;
        [SerializeField] private Color _rareColor;
        [SerializeField] private Color _epicColor;
        [SerializeField] private Color _legendaryColor;

        private Button   _button;
        private RawImage _background;
        private Card     _card;
        

        #region Properties

        public Card card
        {
            get => _card;
            set {
                _card = value;
                if (!_card) return;
                
                _cardText.text = _card.item.itemName;
                _amountText.text = 'x' + _card.amount.ToString();
                _cardImage.texture  = _card.item.icon;
                _background.texture = _card.texture;
            }
        }
        
        #endregion
        
        
        private void Awake()
        {
            _button = GetComponent<Button>();
            _background = GetComponent<RawImage>();
        }


        private void Start()
        {
            _button.onClick.AddListener(OnClick);
        }


        private void OnDestroy()
        {
            if (_button) _button.onClick.RemoveListener(OnClick);
        }


        private void OnClick()
        {
            InventoryManager.AddItem(_card.item, _card.amount);
            CardManager.instance.CardPicked();
        }
    }
}
