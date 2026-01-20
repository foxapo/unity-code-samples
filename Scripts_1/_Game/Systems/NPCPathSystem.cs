using System;
using _Core;
using _Core.Entity;
using _Core.System;
using _Game.Entity;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AI;

namespace _Game.Systems
{
    public class NPCPathSystem : EntitySystemBase
    {
        [Header("Patrol Path")] [SerializeField]
        private Transform[] _pathNodes;

        [SerializeField] private Vector3[] _pathPoints;
        [SerializeField] private int _startingNodeIndex;
        [SerializeField] private Vector3 _startingPoint;
        [SerializeField] private Vector3 _currentTargetNode;

        [Header("NavMesh")] [SerializeField] private NavMeshAgent _agent;
        [SerializeField] private float _repathInterval = 0.1f;

        [Header("Movement")] [SerializeField] private float _rotationSpeed = 5f;
        [SerializeField] private float _moveSpeed = 2f;
        [SerializeField] private float _nodeReachThreshold = 0.5f;

        [Header("Idle at Nodes")] [Range(0f, 1f)] [SerializeField]
        private float _idleChance = 0.25f;

        [SerializeField] private float _idleMinSeconds = 3f;
        [SerializeField] private float _idleMaxSeconds = 5f;

        // runtime
        private bool _isIdling;
        private float _idleTimer;
        private float _idleDuration;

        private Vector3 _lastMoveDirection = Vector3.forward;
        private float _pitch = 1.0f;
        private AudioSource _audioSource;

        private NPCDetectionSystem _detectionSystem;
        private RobotStatus _currentStatus = RobotStatus.Calm;

        private float _repathTimer;

        private bool _isInitialized = false;

        public override Type GetProviderType()
        {
            return typeof(NPCPathSystem);
        }

        protected override void OnEntityInitialized(EntityBase obj)
        {
            // NavMeshAgent
            if (_agent == null)
            {
                _agent = _owner.GetComponent<NavMeshAgent>();
            }

            if (_agent == null)
            {
                Debug.LogWarning("NPCPathSystem: Missing NavMeshAgent on owner, disabling.", this);
                enabled = false;
                return;
            }

            // agent bude řešit pohyb, rotaci si děláme sami
            _agent.updateRotation = false;
            _agent.updateUpAxis = true;
            _agent.speed = _moveSpeed;

            // Patrol path init
            if (_pathNodes != null && _pathNodes.Length > 0)
            {
                InitPatrolPath();
            }
            else
            {
                Debug.LogWarning("NPCPathSystem: No path nodes assigned.");
            }

            // Audio
            if (_owner.GetAudioSource())
            {
                _audioSource = _owner.GetAudioSource();
                _audioSource.pitch = _pitch;
            }

            // Detection
            if (obj is RobotEntity robot)
            {
                _detectionSystem = robot.GetSystem<NPCDetectionSystem>();
                if (_detectionSystem != null)
                {
                    _detectionSystem.StatusChanged += OnDetectionStatusChanged;
                }
            }

            if (!_agent)
            {
                _agent = _owner.GetComponent<NavMeshAgent>();
            }

            if (!_agent)
            {
                Debug.LogError("NPCPathSystem: NavMeshAgent is not assigned and could not be found on the owner.", this);
                return;
            }

            _isInitialized = true;
        }

        private void InitPatrolPath()
        {
            _startingPoint = GetClosestNode(out _startingNodeIndex);
            _currentTargetNode = _pathNodes[_startingNodeIndex].position;
            _lastMoveDirection = (_currentTargetNode - _owner.transform.position).normalized;
            if (_lastMoveDirection == Vector3.zero)
                _lastMoveDirection = _owner.transform.forward;
            _agent.SetDestination(_currentTargetNode);
        }

        private void OnDestroy()
        {
            if (_detectionSystem != null)
            {
                _detectionSystem.StatusChanged -= OnDetectionStatusChanged;
            }
        }

        public override void OnGameStateChanged(GameState state)
        {
            base.OnGameStateChanged(state);

            if (state == GameState.Paused)
            {
                _agent.isStopped = true;
            }
            else if (state == GameState.Running)
            {
                _agent.isStopped = false;
            }
            
            if (state == GameState.Caught || state == GameState.Finished || state == GameState.TimeUp)
            {
                InitPatrolPath();
            }
        }

        private Vector3 GetClosestNode(out int index)
        {
            Vector3 currentPosition = _owner.transform.position;
            float closestDistanceSqr = Mathf.Infinity;
            Vector3 closestNode = Vector3.zero;
            index = -1;

            if (_pathNodes == null || _pathNodes.Length == 0)
                return currentPosition;

            for (int i = 0; i < _pathNodes.Length; i++)
            {
                Vector3 directionToNode = _pathNodes[i].position - currentPosition;
                float dSqrToNode = directionToNode.sqrMagnitude;
                if (dSqrToNode < closestDistanceSqr)
                {
                    closestDistanceSqr = dSqrToNode;
                    closestNode = _pathNodes[i].position;
                    index = i;
                }
            }

            return closestNode;
        }

        private Vector3 GetNextNodePosition(out int index)
        {
            if (_pathNodes == null || _pathNodes.Length == 0)
            {
                index = -1;
                return Vector3.zero;
            }

            _startingNodeIndex = (_startingNodeIndex + 1) % _pathNodes.Length;
            index = _startingNodeIndex;
            return _pathNodes[_startingNodeIndex].position;
        }

        [Button("Get Path Points")]
        private void GetPathPoints()
        {
            if (_pathNodes == null) return;
            _pathPoints = new Vector3[_pathNodes.Length];
            for (int i = 0; i < _pathNodes.Length; i++)
            {
                _pathPoints[i] = _pathNodes[i].position;
            }
        }

        private void AdvanceToNextNode()
        {
            var previousNode = _currentTargetNode;
            _currentTargetNode = GetNextNodePosition(out _);

            if (_currentTargetNode == Vector3.zero) return;

            // NavMesh destination
            if (NavMesh.SamplePosition(_currentTargetNode, out var hit, 2f, NavMesh.AllAreas))
            {
                _agent.SetDestination(hit.position);
            }
            else
            {
                _agent.SetDestination(_currentTargetNode);
            }

            // Audio pitch podobně jako dřív – pokud jdeme výš, trochu zvednout
            if (previousNode.y < _currentTargetNode.y)
            {
                ChangeAudioPitch(0.1f);
            }
            else
            {
                ChangeAudioPitch(0.0f);
            }
        }

        public override void OnTick(float dt)
        {
            base.OnTick(dt);

            if (!_isInitialized) return;


            if (_isIdling)
            {
                UpdateIdle(dt);
            }
            else
            {
                switch (_currentStatus)
                {
                    case RobotStatus.Calm:
                        UpdatePatrol(dt);
                        break;
                    case RobotStatus.Alerted:
                        UpdateGoToLastSeen(dt);
                        break;
                    case RobotStatus.Aggressive:
                        UpdateChasePlayer(dt);
                        break;
                }
            }

            UpdateRotation(dt);
        }

        // -----------------------------
        // Idle
        // -----------------------------
        private void GoIdle(float duration)
        {
            _isIdling = true;
            _idleDuration = duration;
            _idleTimer = 0f;

            if (_agent != null)
            {
                _agent.isStopped = true;
            }

            ChangeAudioPitch(-0.1f);
        }

        private void UpdateIdle(float dt)
        {
            _idleTimer += dt;
            if (_idleTimer >= _idleDuration)
            {
                _isIdling = false;
                _idleTimer = 0f;

                if (_agent != null)
                {
                    _agent.isStopped = false;
                }

                // Po idle v Calm stavu pokračuj v patrolu
                if (_currentStatus == RobotStatus.Calm && _pathNodes != null && _pathNodes.Length > 0)
                {
                    AdvanceToNextNode();
                }
            }
        }

        private void ChangeAudioPitch(float value)
        {
            if (_audioSource)
            {
                _audioSource.DOPitch(_pitch + value, 0.5f);
            }
        }

        // -----------------------------
        // Patrol (Calm)
        // -----------------------------
        private void UpdatePatrol(float dt)
        {
            if (_pathNodes == null || _pathNodes.Length == 0)
                return;

            if (_agent.pathPending)
                return;

            float remaining = _agent.remainingDistance;
            if (remaining == Mathf.Infinity || remaining < 0f)
                return;

            if (remaining <= Mathf.Max(_agent.stoppingDistance, _nodeReachThreshold))
            {
                // roll for idle
                if (UnityEngine.Random.value < _idleChance)
                {
                    GoIdle(UnityEngine.Random.Range(_idleMinSeconds, _idleMaxSeconds));
                }
                else
                {
                    AdvanceToNextNode();
                }
            }
        }

        // -----------------------------
        // Chase (Aggressive)
        // -----------------------------
        private void UpdateChasePlayer(float dt)
        {
            if (_detectionSystem == null) return;
            var player = _detectionSystem.DetectedPlayer;
            if (player == null) return;

            _repathTimer -= dt;
            if (_repathTimer > 0f) return;
            _repathTimer = _repathInterval;

            Vector3 targetPos = player.transform.position;
            if (NavMesh.SamplePosition(targetPos, out var hit, 2f, NavMesh.AllAreas))
            {
                _agent.SetDestination(hit.position);
            }
            else
            {
                _agent.SetDestination(targetPos);
            }
        }

        // -----------------------------
        // Last Seen (Alerted)
        // -----------------------------
        private void UpdateGoToLastSeen(float dt)
        {
            if (_detectionSystem == null || !_detectionSystem.HasLastSeenPlayerPosition)
                return;
            Vector3 lastSeen = _detectionSystem.LastSeenPlayerPosition;
            if (NavMesh.SamplePosition(lastSeen, out var hit, 2f, NavMesh.AllAreas))
            {
                _agent.SetDestination(hit.position);
            }
            else
            {
                _agent.SetDestination(lastSeen);
            }
        }

        private void UpdateRotation(float dt)
        {
            Vector3 velocity = _agent.desiredVelocity;
            velocity.y = 0f;

            if (velocity.sqrMagnitude > 0.001f)
            {
                _lastMoveDirection = velocity.normalized;
            }

            if (_lastMoveDirection == Vector3.zero)
                return;

            Quaternion look = Quaternion.LookRotation(_lastMoveDirection, Vector3.up);
            // BEZ pitch – necháváš X/Z tilt na RobotControlleru
            Quaternion targetRot = Quaternion.Euler(0f, look.eulerAngles.y, 0f);
            _owner.transform.rotation = Quaternion.Slerp(_owner.transform.rotation, targetRot, Mathf.Clamp01(_rotationSpeed * dt));
        }

        // -----------------------------
        // Reakce na změnu stavu z Detection systému
        // -----------------------------
        private void OnDetectionStatusChanged(RobotStatus status)
        {
            _currentStatus = status;

            switch (status)
            {
                case RobotStatus.Calm:
                    _agent.speed = _moveSpeed;
                    GoIdle(1.0f);
                    break;

                case RobotStatus.Alerted:
                    _agent.speed = 2.85f;
                    GoIdle(0.5f);
                    break;
                case RobotStatus.Aggressive:
                    _isIdling = false;
                    _idleTimer = 0f;
                    _agent.speed = 3.75f;
                    _agent.isStopped = false;
                    break;
                default:
                    return;
            }
        }
    }
}