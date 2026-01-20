using System;
using System.Collections.Generic;
using _Common;
using _Core.System;
using UnityEngine;
using UnityEngine.Audio;

namespace _Core.Entity
{
    public abstract class EntityBase : MonoBehaviour
    {
        [SerializeField] protected Transform _systemsContainer;

        [SerializeField] protected AudioSource _audioSource;
        public AudioSource GetAudioSource() => _audioSource;

        protected TypeRegistry<EntitySystemBase> _systems = new TypeRegistry<EntitySystemBase>();

        protected bool _hasActions = false;

        public bool HasActions() => _hasActions;

        public Action<EntityBase> EEntityInitialized;

        public virtual bool IsPlayer => false;

        protected virtual void Awake()
        {
            RegisterSystems();
            AwakeFinished();
        }

        protected abstract void AwakeFinished();

        protected virtual void Start()
        {
            EntityInitialized();
            EEntityInitialized?.Invoke(this);
        }

        protected virtual void EntityInitialized()
        {
            // Debug.Log("Entity initialized: " + gameObject.name, gameObject);
        }

        protected virtual void OnGameStateChanged(GameState gameState)
        {
            
        }

        private void RegisterSystems()
        {
            if (_systemsContainer == null)
            {
                return;
            }

            foreach (var system in _systemsContainer.GetComponents<EntitySystemBase>())
            {
                _systems.RegisterProvider(system);
                system.SetOwner(this);
                // Debug.Log("Registered system: " + system.GetProviderType().Name + " to entity: " + gameObject.name, gameObject);
            }
        }

        public T GetSystem<T>() where T : EntitySystemBase
        {
            return _systems.GetProvider<T>();
        }

        public List<EntitySystemBase> GetSystems()
        {
            return _systems.GetProviders<EntitySystemBase>() as List<EntitySystemBase>;
        }

        public void SetHasAction(bool b)
        {
            _hasActions = b;
        }

        public void PlaySound(AudioClip clip, float volume = 1.0f)
        {
            if (_audioSource)
            {
                _audioSource.PlayOneShot(clip, volume);
            }
        }

#if UNITY_EDITOR

        public void SetSystemContainer(Transform systemsContainer)
        {
            _systemsContainer = systemsContainer;
        }

#endif
    }
}