using System;
using _Common;
using _Core;
using _Game.Systems;
using UnityEngine;
using UnityEngine.AI;

namespace _Game.Entity
{
    public enum RobotStatus
    {
        Calm,
        Alerted,
        Aggressive
    }

    public class RobotEntity : NPCEntity
    {
        [SerializeField] private AudioSource _alarmSoundSource;

        [SerializeField] private AudioClip _aggressiveSound;
        [SerializeField] private AudioClip _alertSound;
        [SerializeField] private AudioClip _calmSound;


        private NavMeshAgent _navMeshAgent;

        protected override void Awake()
        {
            base.Awake();
            _initialSpawnPosition = transform.position;
        }

        protected override void EntityInitialized()
        {
            base.EntityInitialized();
            _navMeshAgent = GetComponent<NavMeshAgent>();
            GetSystem<NPCDetectionSystem>().StatusChanged += HandleStatusChanged;
        }

        private void HandleStatusChanged(RobotStatus status)
        {
            switch (status)
            {
                case RobotStatus.Calm:
                    _alarmSoundSource.PlayOneShot(_calmSound);
                    break;
                case RobotStatus.Alerted:
                    _alarmSoundSource.PlayOneShot(_alertSound);
                    break;
                case RobotStatus.Aggressive:
                    _alarmSoundSource.PlayOneShot(_aggressiveSound);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(status), status, null);
            }
        }

        protected override void OnGameStateChanged(GameState gameState)
        {
            base.OnGameStateChanged(gameState);
            if (gameState == GameState.None)
            {
                _navMeshAgent.Warp(_initialSpawnPosition);
            }
            
            GetSystem<RobotController>()?.OnGameStateChanged(gameState);
            GetSystem<NPCDetectionSystem>()?.OnGameStateChanged(gameState);
            GetSystem<NPCPathSystem>()?.OnGameStateChanged(gameState);
        }
    }
}