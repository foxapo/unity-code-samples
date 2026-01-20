using System;
using _Core.Inventory;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Core
{
    public class ItemSpawner : MonoBehaviour
    {
        [SerializeField] private InventoryItem _itemToSpawn;

        private void Start()
        {
            if (_itemToSpawn != null)
            {
                _itemToSpawn.Spawn(transform.position, Quaternion.identity);
            }
            else
            {
                Debug.LogWarning("ItemSpawner: No item assigned to spawn.");
            }

            DestroyImmediate(gameObject);
        }

#if UNITY_EDITOR

        [Button("Randomize")]
        private void RandomizeItem()
        {
            // Get all scriptable objects of type InventoryItem in /Assets/Prefabs/Items/
            var assetPaths = UnityEditor.AssetDatabase.FindAssets("t:InventoryItem", new[] { "Assets/Prefabs/Items/" });
            if (assetPaths.Length == 0)
            {
                Debug.LogWarning("ItemSpawner: No InventoryItem assets found in Assets/Prefabs/Items/.");
                return;
            }

            int randomIndex = Random.Range(0, assetPaths.Length);
            string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(assetPaths[randomIndex]);
            InventoryItem randomItem = UnityEditor.AssetDatabase.LoadAssetAtPath<InventoryItem>(assetPath);
            _itemToSpawn = randomItem;
            Debug.Log("ItemSpawner: Randomized item to spawn: " + randomItem.ItemName);
        }


        private void OnDrawGizmos()
        {
            // Show text with the item name above the spawner in the scene view
            UnityEditor.Handles.color = Color.orange;
            string itemName = _itemToSpawn != null ? _itemToSpawn.ItemName : "No Item Assigned";
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.5f, itemName);
        }

#endif
    }
}