using System;
using _Game.Entity;
using UnityEngine;

namespace _Game
{
    public class LootCarpetController : UnityEngine.MonoBehaviour
    {
        [SerializeField] private LootStationEntity _lootStation;

        private void OnTriggerEnter(Collider other)
        {
            Debug.Log("LootStationEntity::OnTriggerEnter - Collided with " + other.name, other.gameObject);
            if (other.TryGetComponent<PlayerEntity>(out var playerEntity))
            {
                _lootStation.OnPlayerEnter();
                playerEntity.EnterLootStation(_lootStation);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            Debug.Log("LootStationEntity::OnTriggerExit - Collided with " + other.name, other.gameObject);
            if (other.TryGetComponent<PlayerEntity>(out var playerEntity))
            {
                _lootStation.OnPlayerExit();
                playerEntity.ExitLootStation(_lootStation);
            }
        }
    }
}