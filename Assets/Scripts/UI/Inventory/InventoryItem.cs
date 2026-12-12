using System;
using System.Globalization;

using Buildings.BuildSystem;

using Data;

using Managers;

using TMPro;

using UnityEngine;
using UnityEngine.UI;



namespace UI.Inventory
{
    public class InventoryItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _amountText;
        [SerializeField] private RawImage _icon;
        [SerializeField] private Item _item;

        private int    _amount;
        private Image  _image;
        private Button _button;


        #region Properties
        
        public Item item
        {
            get => _item;
            set {
                bool isDeleteTool = value is DeleteItem;
                _nameText.enabled = !isDeleteTool;
                _amountText.enabled = !isDeleteTool;
                
                _nameText.text = value.itemName;
                _icon.texture = value.icon;
                _item = value;
            }
        }
        
        
        public int amount
        {
            get => _amount;
            set
            {
                _amount = value;
                _amountText.text = _amount.ToString(CultureInfo.InvariantCulture);

                if (value <= 0) InventoryManager.Remove(this);
            }
        }

        #endregion


        private void Awake()
        {
            _image  = GetComponent<Image>();
            _button = GetComponent<Button>();
        }


        private void Start()
        {
            InventoryManager.onItenSelected += OnItemSelected;
            _button.onClick.AddListener(OnClick);
            
            OnItemSelected(InventoryManager.selectedItem);
        }


        private void OnClick()
        {
            InventoryManager.ItemClicked(this);
        }


        private void OnItemSelected(InventoryItem item)
        {
            Color color = item == this
                ? new Color(0, 0, 0, 0.2f)
                : new Color(1, 1, 1, 0.0f);
            
            _image.color = color;
        }


        private void OnDestroy()
        {
            InventoryManager.onItenSelected -= OnItemSelected;
            if (BuildManager.selectedObject == this)
                InventoryManager.ItemClicked(null);
        }
    }
}
