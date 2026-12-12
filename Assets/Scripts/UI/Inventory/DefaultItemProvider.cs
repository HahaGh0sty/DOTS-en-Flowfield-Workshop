using System;

using Data;

using UnityEngine;



namespace UI.Inventory
{
    public class DefaultItemProvider : MonoBehaviour
    {
        [SerializeField] private ItemData[] _items;


        private void Start()
        {
            foreach (ItemData itemData in _items) {
                InventoryManager.AddItem(itemData.item, itemData.amount);
            }
        }



        [System.Serializable]
        struct ItemData
        {
            public Item item;
            public int amount;
        }
    }
}
