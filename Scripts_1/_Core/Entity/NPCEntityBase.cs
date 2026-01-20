using System.Collections.Generic;
using _Core.System;
using UnityEngine;

namespace _Core.Entity
{
    public class NPCEntityBase : CharacterEntity
    {
        protected readonly List<EntitySystemBase> _npcSystems = new List<EntitySystemBase>();
        protected Vector3 _initialSpawnPosition;
        protected GameState _currentGameState = GameState.Running;

        protected override void Awake()
        {
            base.Awake();
            _initialSpawnPosition = transform.position;
        }

        protected override void AwakeFinished()
        {
        }
    }
}