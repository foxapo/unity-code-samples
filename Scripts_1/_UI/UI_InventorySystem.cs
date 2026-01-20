using System;
using _Core.Inventory;
using _Core.System;
using _Game.Entity;
using _Game.Systems;
using UnityEngine;

namespace _UI
{
    public class UI_InventorySystem : UI_System
    {
        [SerializeField] private EntityInventorySystem _inventorySystem;
        [SerializeField] private UI_InventoryItem _inventoryItemPrefab;
        [SerializeField] private Transform _itemsContainer;

        [SerializeField] private UI_InventoryItem[] _items;
        [SerializeField] private UI_InventoryItem _itemInHands;

        public override Type GetProviderType()
        {
            return typeof(UI_InventorySystem);
        }

        public override void OnTick(float deltaTime)
        {
        }

        protected override void OnPlayerSet()
        {
            _inventorySystem = _player.GetSystem<EntityInventorySystem>();

            Debug.Log("UI_InventorySystem - Setting up inventory UI for player: " + _player.name, gameObject);

            int invSize = _inventorySystem.GetInventorySize();
            _items = new UI_InventoryItem[invSize];

            for (int i = 0; i < invSize; i++)
            {
                var itemUI = Instantiate(_inventoryItemPrefab, _itemsContainer);
                itemUI.SetIndex(i);
                itemUI.SetItem(null);
                _items[i] = itemUI;
            }

            _inventorySystem.EItemAdded += OnItemAdded;
            _inventorySystem.EItemRemoved += OnItemRemoved;
            _inventorySystem.EItemAttached += OnItemInHandsAttached;
            _inventorySystem.EItemDetached += OnItemInHandsDetached;
        }

        public override void OnGameIsNotRunning()
        {
            SetAlpha(0);
        }

        public override void OnGameIsRunning()
        {
            SetAlpha(1);
        }

        private void OnItemAdded(InventoryItemInstance obj, int index)
        {
            if (index >= 0 && index < _items.Length)
            {
                _items[index].SetItem(obj);
            }
        }

        private void OnItemRemoved(InventoryItemInstance obj, int index)
        {
            if (index >= 0 && index < _items.Length)
            {
                _items[index].SetItem(null);
            }
        }

        private void OnItemInHandsDetached(ItemEntity item = null)
        {
            _itemInHands.SetItemInHands(null);
        }

        private void OnItemInHandsAttached(ItemEntity item)
        {
            _itemInHands.SetItemInHands(item);
        }
    }
}