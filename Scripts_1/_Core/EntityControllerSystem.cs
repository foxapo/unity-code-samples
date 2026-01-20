using System;
using _Core.Entity;
using _Core.System;
using UnityEngine;

namespace _Core
{
    public class EntityControllerSystem : EntitySystemBase
    {
        [SerializeField] protected Animator _animator;

        [SerializeField] protected Vector2 _moveInput;

        public override Type GetProviderType()
        {
            return typeof(EntityControllerSystem);
        }

        public override void OnTick(float dt)
        {
            
        }

        protected override void OnEntityInitialized(EntityBase obj)
        {
        }
    }
}