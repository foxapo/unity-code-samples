using System;
using _Common;
using _Core;
using _Core.Entity;
using _Core.Inventory;
using _Core.Sounds;
using _Core.System;
using _Game.Entity;
using DG.Tweening;
using UnityEngine;

namespace _Game.Systems
{
    public class PlayerInventory : EntityInventorySystem
    {
        [SerializeField] private Transform _backpack;
        [SerializeField] private Transform _hands;

        [SerializeField] private SoundSet_SO _itemPickSound;

        private Vector3 _originalScale;

        public Action<ItemEntity> EItemDropped;
        public Action EItemPicked; // TODO: Not processed yet

        protected override void OnEntityInitialized(EntityBase obj)
        {
            _items = new InventoryItemInstance[_inventorySize];
            if (obj is PlayerEntityBase)
            {
                EventDispatcher.RegisterEvent<InventoryItemInstance, int>(Events.UI.OnInventoryItemClicked, UI_OnInventoryItemClicked);
                EventDispatcher.RegisterEvent<ItemEntity>(Events.UI.OnInventoryItemInHandsClicked, UI_OnInventoryItemInHandsClicked);
            }

            _originalScale = _backpack.transform.localScale;
        }

        public override void OnGameStateChanged(GameState state)
        {
            base.OnGameStateChanged(state);
            if (state == GameState.TimeUp || state == GameState.Finished || state == GameState.Caught)
            {
                CleanupInventory();
                CleanupHands();
            }
        }

        private void CleanupHands()
        {
            if (_itemInHands != null)
            {
                var entity = DetachEntity(InventorySlot.Hands, Vector3.zero);
                Destroy(entity);
            }
        }

        private void CleanupInventory()
        {
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i] != null)
                {
                    DropItemAtIndex(i, true);
                }
            }

            _items = new InventoryItemInstance[_inventorySize];
        }

        protected override void OnInventoryChanged()
        {
            // Scale backpack mesh based on the number of items in the inventory
            int itemCount = 0;
            foreach (var item in _items)
            {
                if (item != null)
                {
                    itemCount++;
                }
            }


            // Scale backpack according to original scale by each item count
            _backpack.transform.DOScale(_originalScale * (1f + itemCount * 0.1f), 0.2f).SetEase(Ease.OutBack);
        }

        public override bool TakeItemToHands(ItemEntity itemEntity)
        {
            bool result = base.TakeItemToHands(itemEntity);
            if (result)
            {
                PlayPickupSound();
                EItemPicked?.Invoke();
            }

            return result;
        }

        public override bool TakeItemToInventory(InventoryItemInstance inventoryItem)
        {
            bool result = base.TakeItemToInventory(inventoryItem);

            if (result)
            {
                PlayPickupSound();
                EItemPicked?.Invoke();
            }

            return result;
        }

        public bool HasKeyItem(InventoryItem item, bool autoDestroy = false)
        {
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i] != null && _items[i].ItemData == item)
                {
                    if (autoDestroy)
                    {
                        DropItemAtIndex(i, true);
                    }

                    return true;
                }
            }

            return false;
        }

        public override void AttachEntity(EntityBase owner, InventorySlot slot)
        {
            if (owner is ItemEntity item)
            {
                if (slot == InventorySlot.Hands)
                {
                    _itemInHands = item;
                    item.transform.SetParent(_hands);
                    item.transform.localPosition = Vector3.zero;
                    item.transform.localRotation = Quaternion.identity;
                    EItemAttached?.Invoke(item);
                }
            }
        }

        public override ItemEntity DetachEntity(InventorySlot slot, Vector3 dropPosition = default)
        {
            ItemEntity droppedItem = null;
            if (slot == InventorySlot.Hands)
            {
                if (_itemInHands != null)
                {
                    droppedItem = _itemInHands;
                    _itemInHands = null;
                    droppedItem.transform.SetParent(null);

                    if (dropPosition != default) // TODO: Tweak the drop logic here (this is called from Right mouse button)
                    {
                        droppedItem.transform.position = dropPosition;
                    }

                    EItemDetached?.Invoke(droppedItem);
                }
            }

            return droppedItem;
        }

        private void PlayPickupSound()
        {
            _G.GetGame().PlaySoundOnPosition(_itemPickSound.GetRandomClip(), _owner.transform.position, 0.25f);
        }

        // UI Event handlers

        private void UI_OnInventoryItemClicked(InventoryItemInstance data, int index)
        {
            if (index == -1 || index >= _items.Length)
            {
                return;
            }

            if (_items[index] != null)
            {
                EItemDropped?.Invoke(DropItemAtIndex(index));
                PlayPickupSound();
            }
        }

        private void UI_OnInventoryItemInHandsClicked(ItemEntity data)
        {
            if (!_itemInHands)
            {
                return;
            }

            EItemDropped?.Invoke(DetachEntity(InventorySlot.Hands));
            PlayPickupSound();
        }
    }
}