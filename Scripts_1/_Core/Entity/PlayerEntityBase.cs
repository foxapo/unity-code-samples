using System;
using _Core.System;
using _Game.Entity;
using _Game.Systems;
using UnityEngine;

namespace _Core.Entity
{
    public abstract class PlayerEntityBase : CharacterEntity
    {
        public override bool IsPlayer => true;

        [SerializeField] protected PlayerController _controller;

        public Action EPlayerDied;

        protected override void AwakeFinished()
        {
            _controller = GetSystem<PlayerController>();
        }

        public bool HasItemInHands()
        {
            return GetSystem<EntityInventorySystem>().IsItemInHands();
        }

        public abstract void SetPositionToSpawnPoint(Transform spawnPoint);

        public abstract void OnCaughtByEnemy(EntityBase npc);
    }
}