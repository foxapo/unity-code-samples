using _Common;
using _Core;
using _Core.Entity;
using UnityEngine;

namespace _Game.Entity
{
    public class NPCEntity : NPCEntityBase
    {
        protected override void AwakeFinished()
        {
            base.AwakeFinished();
            foreach (var system in GetSystems())
            {
                _npcSystems.Add(system);
            }
        }

        protected override void Awake()
        {
            base.Awake();
            EventDispatcher.RegisterEvent<GameState>(Events.Game.GameStateChanged, OnGameStateChanged);
        }

        protected void Update()
        {
            if (_currentGameState != GameState.Running)
            {
                return;
            }

            var deltaTime = Time.deltaTime;
            foreach (var system in _npcSystems)
            {
                system.OnTick(deltaTime);
            }
        }

        protected override void OnGameStateChanged(GameState gameState)
        {
            base.OnGameStateChanged(gameState);
            _currentGameState = gameState;
        }
    }
}