using System;
using _Core.Entity;
using _Core.Inventory;
using _Game.Entity;
using UnityEngine;

namespace _Core.System
{
    public class EntityInventorySystem : EntitySystemBase
    {
        [SerializeField] protected InventoryItemInstance[] _items;
        
        [SerializeField] protected ItemEntity _itemInHands;

        public Action<InventoryItemInstance, int> EItemAdded;
        public Action<InventoryItemInstance, int> EItemRemoved;

        public Action<ItemEntity> EItemAttached;
        public Action<ItemEntity> EItemDetached;

        [SerializeField] protected int _inventorySize = 6;

        public int GetItemCount()
        {
            return _items.Length;
        }

        public int GetInventorySize()
        {
            return _inventorySize;
        }

        public override Type GetProviderType()
        {
            return typeof(EntityInventorySystem);
        }

        protected override void OnEntityInitialized(EntityBase obj)
        {
            // Override in the children class
        }
        
        protected virtual void OnInventoryChanged()
        {
            // Override in the children class
        }

        public bool IsItemInHands()
        {
            return _itemInHands != null;
        }

        public virtual bool TakeItemToHands(ItemEntity itemEntity)
        {
            if (itemEntity != null && _itemInHands == null)
            {
                _itemInHands = itemEntity;
                return true;
            }
            else
            {
                return false;
            }
        }

        public virtual bool TakeItemToInventory(InventoryItemInstance inventoryItem)
        {
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i] == null)
                {
                    _items[i] = new InventoryItemInstance(inventoryItem);
                    EItemAdded?.Invoke(_items[i], i);
                    OnInventoryChanged();
                    return true;
                }
            }

            return false;
        }

        //
        // [ContextMenu("Remove last item")]
        // public void RemoveLastItem()
        // {
        //     if (_items.Count > 0)
        //     {
        //         int idx = _items.Count - 1;
        //         EItemRemoved?.Invoke(_items[idx], idx);
        //         _items.RemoveAt(_items.Count - 1);
        //     }
        // }

        protected ItemEntity DropItemAtIndex(int index, bool destroy = false)
        {
            ItemEntity droppedItem = null;
            if (index >= 0 && index < _items.Length)
            {
                if (!destroy)
                    droppedItem = _items[index].Spawn(_owner.transform.position, Quaternion.identity);
                _items[index] = null;
                EItemRemoved?.Invoke(_items[index], index);
                OnInventoryChanged();
            }
            return droppedItem;
        }


        public virtual void AttachEntity(EntityBase entity, InventorySlot slot)
        {
            // Override in the children class
        }

        public virtual ItemEntity DetachEntity(InventorySlot slot, Vector3 dropPosition = default)
        {
            // Override in the children class
            return null;
        }
    }
}