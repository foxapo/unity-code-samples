using System;
using System.IO;
using _Game.Entity;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _Core.Inventory
{
    [CreateAssetMenu(fileName = "NewInventoryItem", menuName = "Inventory/Inventory Item", order = 1)]
    public class InventoryItem : ScriptableObject
    {
        public string ItemName;
        public string Description;
        public GameObject ItemPrefab;
        public ItemType ItemType = ItemType._None;
        public int ScoreValue = 0;
        public bool IsHeavy = false;
        public Texture2D Icon;

        private Sprite _cachedIconSprite;

        // Returns a Sprite, creating it only once at runtime and caching it.
        public Sprite IconSprite
        {
            get
            {
                if (_cachedIconSprite) return _cachedIconSprite;
                if (!Icon) return null;
                _cachedIconSprite = Sprite.Create(Icon,
                    new Rect(0, 0, Icon.width, Icon.height),
                    new Vector2(0.5f, 0.5f),
                    100f, 0, SpriteMeshType.FullRect);
                return _cachedIconSprite;
            }
        }

        public ItemEntity Spawn(Vector3 position, Quaternion rotation)
        {
            ItemEntity itemEntity = Object.Instantiate(ItemPrefab, position, rotation).GetComponent<ItemEntity>();
            if (itemEntity)
            {
                itemEntity.SetItem(this);
                return itemEntity;
            }
            else
            {
                Debug.LogWarning($"The ItemPrefab for {ItemName} does not have an ItemEntity component.");
            }
            
            return null;
        }

#if UNITY_EDITOR
        [Button("Load icon")]
        public void LoadIcon()
        {
            if (ItemPrefab == null)
            {
                Debug.LogWarning($"ItemPrefab is null for {ItemName}");
                return;
            }

            var prefabPath = AssetDatabase.GetAssetPath(ItemPrefab);
            var directory = Path.GetDirectoryName(prefabPath);
            var assetPath = Path.Combine(directory ?? "", ItemPrefab.name + ".png").Replace("\\", "/");

            // Try load directly from AssetDatabase first
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (tex == null)
            {
                // Resolve absolute disk path and check file existence
                var projectRoot = Path.GetDirectoryName(Application.dataPath) ?? Application.dataPath;
                var diskPath = Path.Combine(projectRoot, assetPath).Replace("/", Path.DirectorySeparatorChar.ToString());
                if (File.Exists(diskPath))
                {
                    // Import and refresh so Unity knows about the new file
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                    tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                }
            }

            if (tex != null)
            {
                Icon = tex;
                EditorUtility.SetDirty(this);
                Debug.Log($"Loaded icon for {ItemName} from {assetPath}");
            }
            else
            {
                Debug.LogWarning($"Icon file not found or failed to import at {assetPath} for item {ItemName}");
            }
        }
#endif
    }

    public class InventoryItemInstance
    {
        private InventoryItem _itemData;
        private int _quantity;
        public InventoryItem ItemData => _itemData;
        public int Quantity => _quantity;

        public InventoryItemInstance(InventoryItem itemData, int quantity)
        {
            _itemData = itemData;
            _quantity = quantity;
        }

        public InventoryItemInstance(InventoryItemInstance other)
        {
            _itemData = other._itemData;
            _quantity = other._quantity;
        }

        public void SetData(InventoryItemInstance inst)
        {
            if (inst == null)
            {
                _itemData = null;
                _quantity = 0;
                return;
            }
            _itemData = inst.ItemData;
            _quantity = inst.Quantity;
        }

        public ItemEntity Spawn(Vector3 position, Quaternion rotation)
        {
            return _itemData.Spawn(position, rotation);
        }
    }
}