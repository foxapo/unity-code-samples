using System;
using _Common;
using _Core;
using _Core.Entity;
using _Core.System;
using _Game.Entity;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Game.Systems
{
    public class PlayerInteraction : EntitySystemBase
    {
        private PlayerController _controller;
        private const float _raycastTick = 0.1f;
        private float _raycastTimer = 0f;
        private Collider[] _buffer = new Collider[10];
        private int _hitCount = 0;
        private Collider _hitCollider;

        [SerializeField] private float _interactionSphereRadius = 0.5f;
        [SerializeField] private LayerMask _interactionLayerMask;
        [SerializeField] private float _interactionMaxDistance = 2f;

        [Header("Debug")] [SerializeField] private EntityBase _focusedEntity;
        [SerializeField] private EntityBase _interactableEntity;
        [SerializeField] private EntityInteractionSystem _entityInteractionSystem;

        [SerializeField] private float _distanceInteractableEntity = 0f;

        public Action<EntityBase> InteractableChanged;

        private bool _isActive = false;

        public override void OnGameStateChanged(GameState state)
        {
            _isActive = state == GameState.Running;
        }

        public override Type GetProviderType()
        {
            return typeof(PlayerInteraction);
        }

        protected override void OnEntityInitialized(EntityBase obj)
        {
            if (obj is PlayerEntity player)
            {
                player.GetInputSystem().Player.Interact.performed += Input_HandleClick;
                Debug.Log("PlayerInteraction system initialized and subscribed to interact input.");
                _controller = player.GetController();
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
        }

        private void Update()
        {
            if (!_isActive)
                return;
                
            _raycastTimer += Time.deltaTime;
            if (_raycastTimer >= _raycastTick)
            {
                HandleRaycast(_raycastTimer);
                _raycastTimer = 0f;
            }
        }

        private void HandleRaycast(float dt)
        {
            if (_controller == null)
            {
                return;
            }
            
            _hitCount = Physics.OverlapSphereNonAlloc(_controller.GetAimPoint(), _interactionSphereRadius, _buffer, _interactionLayerMask);

            for (int i = 0; i < _hitCount; i++)
            {
                _hitCollider = _buffer[i];
                _focusedEntity = _hitCollider.GetComponent<EntityBase>();
                if (_focusedEntity)
                {
                    if (ValidateDistanceToInteractableEntity())
                    {
                        return;
                    }
                }
                else
                {
                    if (_hitCollider.TryGetComponent<InteractionForwarder>(out var forwarder))
                    {
                        _focusedEntity = forwarder.GetEntity();
                        if (_focusedEntity)
                        {
                            if (ValidateDistanceToInteractableEntity())
                            {
                                return;
                            }
                        }
                    }
                }
            }

            if (_interactableEntity)
            {
                OnInteractableChanged(null);
            }
        }

        private bool ValidateDistanceToInteractableEntity()
        {
            _distanceInteractableEntity = Vector3.Distance(_controller.transform.position, _focusedEntity.transform.position);
            if (_distanceInteractableEntity <= _interactionMaxDistance)
            {
                if (_interactableEntity != _focusedEntity)
                {
                    OnInteractableChanged(_focusedEntity);
                }

                return true;
            }

            return false;
        }

        private void OnInteractableChanged(EntityBase interactableEntity)
        {
            if (!interactableEntity)
            {
                // Debug.Log("No interactable entity in range.");
                ResetInteraction();
                return;
            }

            if (!interactableEntity.HasActions())
            {
                // Debug.Log("Focused entity has no actions: " + interactableEntity.name);
                ResetInteraction();
                return;
            }

            _interactableEntity = interactableEntity;
            _entityInteractionSystem = _interactableEntity.GetSystem<EntityInteractionSystem>();
            // Debug.Log("New interactable entity in range: " + _interactableEntity.name);
            InteractableChanged?.Invoke(_interactableEntity);
        }

        private void Input_HandleClick(InputAction.CallbackContext obj)
        {
            if (obj.performed)
            {
                HandleInteract();
            }
        }

        private void HandleInteract()
        {
            if (_interactableEntity != null)
            {
                // Do tween scale ping pong size

                if (!_interactableEntity.HasActions())
                {
                    return;
                }

                if (!_entityInteractionSystem.TryGetActions(_owner, out var actions))
                {
                    return;
                }

                var firstAction = actions[0];
                firstAction?.StartInteraction(_owner);
            }
        }

        public void ResetInteraction()
        {
            _interactableEntity = null;
            _entityInteractionSystem = null;
            InteractableChanged?.Invoke(null);
        }
    }
}