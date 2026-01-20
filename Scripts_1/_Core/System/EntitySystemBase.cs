using System;
using _Common.Interfaces;
using _Core.Entity;
using UnityEngine;

namespace _Core.System
{
    public abstract class EntitySystemBase : MonoBehaviour, IEntitySystem
    {
        protected EntityBase _owner;
        public abstract Type GetProviderType();

        protected virtual void Awake()
        {
        }

        public EntityBase GetOwner() => _owner;

        public virtual void SetOwner(EntityBase owner)
        {
            _owner = owner;
            _owner.EEntityInitialized += OnEntityInitialized;
        }

        protected abstract void OnEntityInitialized(EntityBase obj);

        public virtual void OnTick(float dt)
        {
        }

        public virtual void OnGameStateChanged(GameState state)
        {
        }

        public virtual void OnFixedTick(float fixedDeltaTime)
        {
            
        }
    }
}