using System;
using _Common;
using _Core;
using _Core.Inventory;
using _Game.Entity;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _UI
{
    public class UI_InventoryItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private InventorySlot _slot = InventorySlot.Inventory;
        [SerializeField] private Transform _itemPreview;
        [SerializeField] private TextMeshProUGUI _itemName;
        [SerializeField] private Button _button;
        [SerializeField] private Image _slotBackground;
        [SerializeField] private Image _slotItemImage;

        private ItemEntity _itemEntity;
        private InventoryItemInstance _itemInstance;
        private int _index = -1;

        public void Awake()
        {
            _itemPreview.gameObject.SetActive(false);
            _itemPreview.localScale = Vector3.zero;
            _button.onClick.AddListener(UI_OnClick);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(UI_OnClick);
        }

        public void SetIndex(int index)
        {
            _index = index;
        }

        public void SetItem(InventoryItemInstance itemInstance)
        {
            if (itemInstance == null)
            {
                _itemPreview.DOScale(Vector3.zero, 0.2f).OnComplete(() => { _itemPreview.gameObject.SetActive(false); });
                _itemInstance = null;
            }
            else
            {
                _slotItemImage.sprite = itemInstance.ItemData.IconSprite;
                _slotBackground.color = itemInstance.ItemData.ItemType.GetColor();
                _itemPreview.localScale = Vector3.zero;
                _itemPreview.gameObject.SetActive(true);
                _itemInstance = itemInstance;
                _itemName.text = itemInstance.ItemData.ItemName;
                _itemPreview.DOScale(Vector3.one, 0.2f);
            }
        }

        public void SetItemInHands(ItemEntity itemEntity)
        {
            if (!itemEntity)
            {
               SetItem(null);
               _itemEntity = null;
            }
            else
            {
                _itemEntity = itemEntity;
                _itemInstance = null;
                SetItem(_itemEntity.GetInventoryItem());
            }
        }

        private void UI_OnClick()
        {
            if (_itemInstance != null)
            {
                if (_slot == InventorySlot.Inventory)
                    EventDispatcher.DispatchEvent(Events.UI.OnInventoryItemClicked, _itemInstance, _index);
                else if (_slot == InventorySlot.Hands)
                    EventDispatcher.DispatchEvent(Events.UI.OnInventoryItemInHandsClicked, _itemEntity);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            // Debug.Log("OnPointerEnter");
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            // Debug.Log("OnPointerExit");
        }
    }
}