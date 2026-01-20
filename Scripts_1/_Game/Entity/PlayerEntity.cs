using System;
using System.Collections.Generic;
using _Common;
using _Core;
using _Core.Entity;
using _Core.System;
using _Game.Systems;
using UnityEngine;

namespace _Game.Entity
{
    public class PlayerEntity : PlayerEntityBase
    {
        private readonly List<EntitySystemBase> _playerSystems = new List<EntitySystemBase>();
        private LootStationEntity _lootStation;
        private GameState _gameState;

        public InputSystem_Actions GetInputSystem()
        {
            return _G.GetGame().GetInput();
        }
        public PlayerController GetController() => _controller;

        protected override void AwakeFinished()
        {
            base.AwakeFinished();
            _controller = GetSystem<PlayerController>();
            foreach (var system in GetSystems())
            {
                _playerSystems.Add(system);
            }
        }

        public override void SetPositionToSpawnPoint(Transform spawnPoint)
        {
            Debug.Log("Setting player position to spawn point: " + spawnPoint, this);
            _controller.enabled = false;
            transform.position = spawnPoint.transform.position;
            transform.rotation = spawnPoint.transform.rotation;
            Physics.SyncTransforms();
            _controller.enabled = true;
        }

        protected override void EntityInitialized()
        {
            base.EntityInitialized();
            if (GetSystem<EntityInventorySystem>() is PlayerInventory playerInventory)
            {
                playerInventory.EItemDropped += OnEntityDropped;
            }

            _G.GetGame().RegisterPlayer(this);
        }

        protected override void Start()
        {
            base.Start();
            OnGameStateChanged(GameState.None);
            EventDispatcher.RegisterEvent<GameState>(Events.Game.GameStateChanged, OnGameStateChanged);
        }


        protected override void OnGameStateChanged(GameState gameState)
        {
            _gameState = gameState;
            GetSystem<PlayerController>().OnGameStateChanged(gameState);
            GetSystem<PlayerInteraction>().OnGameStateChanged(gameState);
            GetSystem<EntityInventorySystem>().OnGameStateChanged(gameState);

            if (gameState == GameState.None)
            {
                
            }
        }

        private void OnEntityDropped(ItemEntity itemEntity)
        {
            if (_lootStation)
            {
                _lootStation.AddItem(itemEntity);
            }
        }

        protected void Update()
        {
            if (_gameState != GameState.Running)
            {
                return;
            }

            var deltaTime = Time.deltaTime;
            foreach (var system in _playerSystems)
            {
                system.OnTick(deltaTime);
            }
        }

        // private void FixedUpdate()
        // {
        //     if (_gameState != GameState.Running)
        //     {
        //         return;
        //     }
        //
        //     GetSystem<PlayerInteraction>().OnFixedTick(Time.fixedDeltaTime);
        // }

        public LootStationEntity GetLootStation() => _lootStation;

        public void EnterLootStation(LootStationEntity lootStationEntity)
        {
            _lootStation = lootStationEntity;
        }

        public void ExitLootStation(LootStationEntity lootStationEntity)
        {
            _lootStation = null;
        }

        public Vector3 GetCenteredPosition()
        {
            return _controller.GetCenterPosition();
        }

        public override void OnCaughtByEnemy(EntityBase npc)
        {
            EPlayerDied?.Invoke();
        }
    }
}