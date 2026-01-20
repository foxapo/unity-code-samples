using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _Core
{
    public class Level : MonoBehaviour
    {
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Transform[] _levelGeometryToDisable;
        [SerializeField] private bool _disableRenderersInLevelGeometry = true;

        [SerializeField] private List<ItemSpawner> _itemSpawners;
        [SerializeField] private List<Vector3> _itemSpawnPoints = new List<Vector3>();
        
        private void Awake()
        {
            if (_disableRenderersInLevelGeometry)
            {
                // Destroy all renderers in level geometry to optimize performance
                foreach (var parent in _levelGeometryToDisable)
                {
                    var renderers = parent.GetComponentsInChildren<Renderer>();
                    foreach (var r in renderers)
                    {
                        Destroy(r);
                    }
                }
            }
        }

        public Transform GetSpawnPoint()
        {
            return _spawnPoint;
        }
        
        public List<Vector3> GetItemSpawnPoints()
        {
            return _itemSpawnPoints;
        }
        
        #if UNITY_EDITOR
        [Button("Initialize spawwn points")]
        public void InitializeSpawnPoints()
        {
            _itemSpawnPoints = new List<Vector3>();
            foreach (var itemSpawner in _itemSpawners)
            {
                _itemSpawnPoints.Add(itemSpawner.transform.position);
                itemSpawner.gameObject.SetActive(false);
            }
        }
        #endif
    }
}