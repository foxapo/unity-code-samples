using _Common;
using _Core;
using _Core.Entity;
using _Core.Inventory;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _Game.Entity
{
    public class ItemEntity : EntityBase
    {
        [SerializeField] private InventoryItem _item;
        [SerializeField] private GameObject _particles;
        [SerializeField] private float _particleSize = 0.15f;

        private InventoryItemInstance _itemInstance;

        protected override void AwakeFinished()
        {
            _itemInstance = new InventoryItemInstance(_item, 1);
            // spawn particle system
            if (_particles)
            {
                ParticleSystemRenderer renderer;

                var color = _item.ItemType.GetColor(1.0f);
                var go = Instantiate(_particles, transform.position, Quaternion.identity);
                var ps = go.GetComponent<ParticleSystem>();
                if (ps)
                {
                    var main = ps.main;
                    main.stopAction = ParticleSystemStopAction.Destroy;
                    // set parent to this
                    main.startColor = color;

                    renderer = go.GetComponent<ParticleSystemRenderer>();
                    if (renderer)
                    {
                        var block = new MaterialPropertyBlock();
                        renderer.GetPropertyBlock(block);
                        block.SetColor("_TintColor", color);
                        renderer.SetPropertyBlock(block);
                    }

                    ps.transform.SetParent(transform);
                    ps.Play();
                }

                var particleSystems = ps.GetComponentsInChildren<ParticleSystem>();
                foreach (var particleSystem in particleSystems)
                {
                    var mainModule = particleSystem.main;
                    mainModule.startColor = color;

                    renderer = particleSystem.GetComponent<ParticleSystemRenderer>();
                    if (renderer)
                    {
                        var block = new MaterialPropertyBlock();
                        renderer.GetPropertyBlock(block);
                        block.SetColor("_TintColor", color);
                        renderer.SetPropertyBlock(block);
                    }
                }

                go.transform.localScale = new Vector3(_particleSize, _particleSize, _particleSize);
            }
        }

        public InventoryItemInstance GetInventoryItem()
        {
            return _itemInstance;
        }

        public void SetItem(InventoryItem item)
        {
            _item = item;
        }

#if UNITY_EDITOR
        [Button("Update particles")]
        public void UpdateParticles()
        {
            _particles.transform.localPosition = new Vector3(_particleSize, _particleSize, _particleSize);
        }
#endif
    }
}