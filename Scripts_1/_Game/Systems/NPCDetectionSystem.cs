using System;
using System.Collections.Generic;
using _Core;
using _Core.Entity;
using _Core.System;
using _Game.Entity;
using UnityEngine;

namespace _Game.Systems
{
    public class NPCDetectionSystem : EntitySystemBase
    {
        [SerializeField] private LayerMask _detectionLayerMask;
        [SerializeField] private LayerMask _obstacleLayerMask;

        [SerializeField] private float _detectionRadius = 15f;
        [SerializeField] private float _detectionAngle = 90f; // horizontal total angle
        [SerializeField] private float _verticalAngle = 60f; // vertical total angle (e.g. 60 => +/-30°)

        [SerializeField] private float _detectionInterval = 1.0f;

        [SerializeField] private float _detectionTimer = 0f;
        [SerializeField] private bool _isWaitingToLosePlayer;
        [SerializeField] private float _lostPlayerTimer;
        [SerializeField] private float _lostPlayerCooldown = 3.0f;
        [SerializeField] private RobotStatus _currentStatus = RobotStatus.Calm;

        // Use a preallocated List to avoid repeated allocations.
        [SerializeField] private PlayerEntity _detectedPlayer = null;
        [SerializeField] private Vector3 _lastSeenPlayerPosition = Vector3.zero;

        private const int MaxOverlap = 64;
        private readonly Collider[] _overlapBuffer = new Collider[MaxOverlap];
        private readonly List<ItemEntity> _detectedItems = new(MaxOverlap);

        public Action<RobotStatus> StatusChanged;
        private bool _shouldCatchPlayer = false;
        public PlayerEntity DetectedPlayer => _detectedPlayer;
        public Vector3 LastSeenPlayerPosition => _lastSeenPlayerPosition;
        public bool HasLastSeenPlayerPosition { get; private set; }
        public float DetectionAngle => _detectionAngle;
        public float DetectionRadius => _detectionRadius;
        public LayerMask ObstacleMask => _obstacleLayerMask;


        public override Type GetProviderType()
        {
            return typeof(NPCDetectionSystem);
        }

        protected override void OnEntityInitialized(EntityBase obj)
        {
        }

        public override void OnTick(float dt)
        {
            base.OnTick(dt);
            RefreshEntitiesInDetectionRange(dt);
        }

        public override void OnGameStateChanged(GameState state)
        {
            base.OnGameStateChanged(state);
            if (state == GameState.Caught || state == GameState.TimeUp || state == GameState.Finished)
            {
                _detectedPlayer = null;
                _isWaitingToLosePlayer = false;
                _lostPlayerTimer = 0f;
                _lastSeenPlayerPosition = Vector3.zero;
                HasLastSeenPlayerPosition = false;
                HandleStatusChange(RobotStatus.Calm);
            }

        }


        private void RefreshEntitiesInDetectionRange(float dt)
        {
            _detectionTimer += dt;
            if (_detectionTimer < _detectionInterval)
            {
                return;
            }

            _detectionTimer = 0f;

            PlayerEntity foundPlayer = null;

            int found = Physics.OverlapSphereNonAlloc(_owner.transform.position, _detectionRadius, _overlapBuffer, _detectionLayerMask);
            float halfHorizontal = _detectionAngle * 0.5f;
            float halfVertical = _verticalAngle * 0.5f;
            Vector3 ownerPos = _owner.transform.position;
            Transform ownerT = _owner.transform;
            Vector3 ownerForward = ownerT.forward;
            Vector3 ownerUp = ownerT.up;

            for (int i = 0; i < found; i++)
            {
                var col = _overlapBuffer[i];
                if (col == null)
                {
                    continue;
                }

                Vector3 toTarget = col.transform.position - ownerPos;
                float dist = toTarget.magnitude;
                if (dist <= 0f) continue;

                Vector3 dir = toTarget / dist;

                // Horizontal FOV: project onto plane orthogonal to owner's up
                Vector3 projForward = Vector3.ProjectOnPlane(ownerForward, ownerUp);
                Vector3 projDir = Vector3.ProjectOnPlane(dir, ownerUp);
                if (projForward.sqrMagnitude <= Mathf.Epsilon || projDir.sqrMagnitude <= Mathf.Epsilon)
                {
                    // fallback to full-angle check if projection degenerates
                    if (Vector3.Angle(ownerForward, dir) > Mathf.Max(halfHorizontal, halfVertical))
                        continue;
                }
                else
                {
                    if (Vector3.Angle(projForward, projDir) > halfHorizontal)
                        continue; // outside horizontal FOV
                }

                // Vertical FOV: compute elevation in local space (y up, z forward)
                Vector3 localDir = ownerT.InverseTransformDirection(dir);
                float elevation = Mathf.Atan2(localDir.y, localDir.z) * Mathf.Rad2Deg;
                if (Mathf.Abs(elevation) > halfVertical)
                    continue; // outside vertical FOV


                var entity = col.GetComponent<EntityBase>();
                if (entity != null)
                {
                    if (entity.IsPlayer)
                    {
                        foundPlayer = entity as PlayerEntity;
                    }
                    else
                    {
                        if (entity is ItemEntity item)
                        {
                            _detectedItems.Add(item);
                        }
                    }
                }
            }

            if (foundPlayer)
            {
                Vector3 dir = (foundPlayer.GetCenteredPosition() - ownerPos).normalized;
                float distanceToPlayer = (foundPlayer.GetCenteredPosition() - ownerPos).magnitude;

               
                if (distanceToPlayer <= 2.0f)
                {
                    // if (_currentStatus == RobotStatus.Aggressive)
                    _shouldCatchPlayer = true;
                }

                // Draw a ray to the player
                Debug.DrawLine(ownerPos, ownerPos + dir * distanceToPlayer, Color.red, 0.1f);

                if (Physics.Raycast(ownerPos, dir, out RaycastHit hit, distanceToPlayer, _obstacleLayerMask, QueryTriggerInteraction.Ignore))
                {
                    if (hit.collider.GetComponent<PlayerEntity>() != foundPlayer)
                    {
                        // Debug.LogWarning("NPCDetectionSystem: Line of sight to player blocked by: " + hit.collider.name);
                        // Obstacle in the way
                        foundPlayer = null;
                        _shouldCatchPlayer = false;
                    }
                }
            }


            HandlePlayerFoundResult(foundPlayer, dt);
        }

        private void HandlePlayerFoundResult(PlayerEntity foundPlayer, float dt)
        {
            if (foundPlayer)
            {
                // Player seen: accept immediately, cancel any pending loss
                _detectedPlayer = foundPlayer;
                
                // Save the last position of the player seen
                _lastSeenPlayerPosition = foundPlayer.transform.position;
                HasLastSeenPlayerPosition = true;
                
                _isWaitingToLosePlayer = false;
                _lostPlayerTimer = 0f;
                HandleStatusChange(RobotStatus.Aggressive);

                if (_shouldCatchPlayer)
                {
                    _detectedPlayer.OnCaughtByEnemy(_owner);
                    _shouldCatchPlayer = false;
                }
            }
            else
            {
                // No player found this tick
                if (_detectedPlayer)
                {
                    // If not already waiting, start the cooldown to confirm loss
                    if (!_isWaitingToLosePlayer)
                    {
                        _isWaitingToLosePlayer = true;
                        _lostPlayerTimer = 0f;
                        HandleStatusChange(RobotStatus.Alerted);
                    }
                    else
                    {
                        // already waiting: accumulate timer and clear after cooldown
                        _lostPlayerTimer += dt;
                        if (_lostPlayerTimer >= _lostPlayerCooldown)
                        {
                            _detectedPlayer = null;
                            _isWaitingToLosePlayer = false;
                            _lostPlayerTimer = 0f;
                            _lastSeenPlayerPosition = Vector3.zero; // Reset last seen position
                            HasLastSeenPlayerPosition = false;

                            HandleStatusChange(RobotStatus.Calm);
                        }
                    }
                }
                else
                {
                    // no detected player and none found: ensure waiting flag reset
                    _isWaitingToLosePlayer = false;
                    _lostPlayerTimer = 0f;
                }
            }
        }

        private void HandleStatusChange(RobotStatus status)
        {
            if (status == _currentStatus)
            {
                return;
            }

            _currentStatus = status;
            StatusChanged?.Invoke(status);
        }

#if UNITY_EDITOR


        private void OnDrawGizmos()
        {
            // Gizmos.color = Color.yellow;
            // Gizmos.DrawWireSphere(transform.position, _detectionRadius);

            Vector3 forward = transform.forward;
            float halfH = _detectionAngle * 0.5f;
            float halfV = _verticalAngle * 0.5f;
            int segments = 24;

            // Horizontal fan (same as before)
            Vector3 prevPoint = Vector3.zero;
            for (int i = 0; i <= segments; i++)
            {
                float t = (float)i / segments;
                float angle = Mathf.Lerp(-halfH, halfH, t);
                Quaternion rot = Quaternion.AngleAxis(angle, transform.up);
                Vector3 dir = rot * forward;
                Vector3 point = transform.position + dir * _detectionRadius;

                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(transform.position, point);

                if (i > 0)
                {
                    Gizmos.DrawLine(prevPoint, point); // arc outline
                }

                prevPoint = point;
            }

            // Vertical bounds lines: top and bottom
            Quaternion topRot = Quaternion.AngleAxis(halfV, transform.right);
            Quaternion bottomRot = Quaternion.AngleAxis(-halfV, transform.right);
            Vector3 topDir = topRot * forward;
            Vector3 bottomDir = bottomRot * forward;

            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, transform.position + topDir * _detectionRadius);
            Gizmos.DrawLine(transform.position, transform.position + bottomDir * _detectionRadius);

            // Draw simple vertical arc (connecting top and bottom across forward plane)
            Vector3 prevV = transform.position + bottomDir * _detectionRadius;
            int vSegments = 12;
            for (int i = 1; i <= vSegments; i++)
            {
                float t = (float)i / vSegments;
                float elev = Mathf.Lerp(-halfV, halfV, t);
                Quaternion r = Quaternion.AngleAxis(elev, transform.right);
                Vector3 p = transform.position + (r * forward) * _detectionRadius;
                Gizmos.DrawLine(prevV, p);
                prevV = p;
            }
        }


#endif
    }
}