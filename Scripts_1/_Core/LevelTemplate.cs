using System;
using System.Collections.Generic;
using System.Linq;
using _Core.Inventory;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _Core
{
    [CreateAssetMenu(fileName = "LevelTemplate", menuName = "Level", order = 0)]
    [Serializable]
    public class LevelTemplate : ScriptableObject
    {
        [SerializeField] private string _levelName = "New Level";
        [SerializeField] private int _requiredScore = 300;
        [SerializeField] private int _timeLimit = 300;
        [SerializeField] private string _levelSceneName = "PrazdnaScena";

        [SerializeField] private InventoryItem[] _items;

        public string LevelName => _levelName;
        public int RequiredScore => _requiredScore;
        public int TimeLimit => _timeLimit;
        public string LevelSceneName => _levelSceneName;
        public List<InventoryItem> Items => _items.ToList();


#if UNITY_EDITOR

        [Button("Get All Items")]
        public void GetAllItems()
        {
            var assetPaths = UnityEditor.AssetDatabase.FindAssets("t:InventoryItem", new[] { "Assets/Prefabs/Items/" });
            if (assetPaths.Length == 0)
            {
                Debug.LogWarning("ItemSpawner: No InventoryItem assets found in Assets/Prefabs/Items/.");
                return;
            }

            _items = new InventoryItem[assetPaths.Length];
            for (int i = 0; i < assetPaths.Length; i++)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(assetPaths[i]);
                InventoryItem item = UnityEditor.AssetDatabase.LoadAssetAtPath<InventoryItem>(path);
                if (item != null)
                {
                    _items[i] = item;
                }
                else
                {
                    Debug.LogWarning($"ItemSpawner: Could not load InventoryItem at path: {path}");
                }
            }
        }

#endif
    }
}