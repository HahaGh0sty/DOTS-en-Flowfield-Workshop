using Data;

using UnityEngine;



namespace UI.Cards
{
    [CreateAssetMenu(fileName = "New Card", menuName = "Card")]
    public class Card : ScriptableObject
    {
        public CardRarity rarity;
        public Item       item;
        public int        amount;
        public Texture    texture;
    }
}
