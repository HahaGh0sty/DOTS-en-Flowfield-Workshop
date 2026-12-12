using System;
using System.Collections.Generic;
using System.Linq;

using Buildings.BuildSystem;

using Data;

using JetBrains.Annotations;

using JUtils;

using Managers;
using UI.Cards;
using UnityEngine;



namespace UI.Inventory
{
    public class InventoryManager : SingletonBehaviour<InventoryManager>
    {
        [SerializeField] private InventoryItem _inventoryItemPrefab;  
        
        private List<InventoryItem> items = new ();
        public event Action<InventoryItem> onItemSelected = delegate {  };


        private InventoryItem CreateItem(Item item)
        {
            InventoryItem prefab = instance._inventoryItemPrefab;
            InventoryItem inventoryItem = Instantiate(prefab, instance.transform)
                .GetComponent<InventoryItem>();

            inventoryItem.item = item;
            instance.items.Add(inventoryItem);
            
            return inventoryItem;
        }


        public static InventoryItem selectedItem => BuildManager.selectedObject;
        public static event Action<InventoryItem> onItenSelected
        {
            add => instance.onItemSelected += value;
            remove {
                if (!instance) return;
                instance.onItemSelected -= value;
            }
        }


        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Keypad0) || Input.GetKeyDown(KeyCode.Alpha1))
                ItemClicked(items.Count > 0 ? items[0] : null);
            if (Input.GetKeyDown(KeyCode.Keypad1) || Input.GetKeyDown(KeyCode.Alpha2))
                ItemClicked(items.Count > 1 ? items[1] : null);
            if (Input.GetKeyDown(KeyCode.Keypad2) || Input.GetKeyDown(KeyCode.Alpha3))
                ItemClicked(items.Count > 2 ? items[2] : null);
            if (Input.GetKeyDown(KeyCode.Keypad3) || Input.GetKeyDown(KeyCode.Alpha4))
                ItemClicked(items.Count > 3 ? items[3] : null);
            if (Input.GetKeyDown(KeyCode.Keypad4) || Input.GetKeyDown(KeyCode.Alpha5))
                ItemClicked(items.Count > 4 ? items[4] : null);
            if (Input.GetKeyDown(KeyCode.Keypad5) || Input.GetKeyDown(KeyCode.Alpha6))
                ItemClicked(items.Count > 5 ? items[5] : null);
            if (Input.GetKeyDown(KeyCode.Keypad6) || Input.GetKeyDown(KeyCode.Alpha7))
                ItemClicked(items.Count > 6 ? items[6] : null);
            if (Input.GetKeyDown(KeyCode.Keypad7) || Input.GetKeyDown(KeyCode.Alpha8))
                ItemClicked(items.Count > 7 ? items[7] : null);
            if (Input.GetKeyDown(KeyCode.Keypad8) || Input.GetKeyDown(KeyCode.Alpha9))
                ItemClicked(items.Count > 8 ? items[8] : null);
            if (Input.GetKeyDown(KeyCode.Keypad9) || Input.GetKeyDown(KeyCode.Alpha0))
                ItemClicked(items.Count > 9 ? items[9] : null);
        }


        /// <summary>
        /// Adds an item to the inventory
        /// </summary>
        /// <param name="item">The item to add</param>
        /// <param name="amount">The amount to add</param>
        public static void AddItem(Item item, int amount)
        {
            InventoryItem inventoryItem = instance.items.FirstOrDefault(i => i.item == item);
            if (inventoryItem == null) inventoryItem = instance.CreateItem(item);
            
            inventoryItem.amount += amount;
        }


        /// <summary>
        /// Remove an item from the inventory
        /// </summary>
        /// <param name="item">The item to remove</param>
        public static void Remove(InventoryItem item)
        {
            instance.items.Remove(item);
            Destroy(item.gameObject);
        }


        /// <summary>
        /// Called when an item is selected
        /// </summary>
        /// <param name="inventoryItem">The selected item</param>
        public static void ItemClicked([CanBeNull] InventoryItem inventoryItem)
        {
            BuildManager.selectedObject = BuildManager.selectedObject == inventoryItem
                ? null : inventoryItem;
            instance.onItemSelected.Invoke(BuildManager.selectedObject);
        }
    }
}
