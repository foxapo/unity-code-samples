using System;
using _Core;
using _Core.Actions;
using _Core.Entity;
using _Core.System;
using _Game.Systems;
using TMPro;
using UnityEngine;

namespace _UI
{
    public class UI_InteractionSystem : UI_System
    {
        [SerializeField] private TextMeshProUGUI _interactableTooltip;
        [SerializeField] private Camera _mainCamera;

        private PlayerInteraction _interactionSystem;

        private EntityBase _target;
        private EntityInteractionSystem _targetInteractionSystem;

        private bool _isActive = false;

        public override Type GetProviderType()
        {
            return typeof(EntityInteractionSystem);
        }

        protected override void OnPlayerSet()
        {
            _interactionSystem = _player.GetSystem<PlayerInteraction>();
            _interactionSystem.InteractableChanged += OnInteractableChanged;
            _mainCamera = Camera.main;
        }

        public override void OnGameIsNotRunning()
        {
            SetAlpha(0);
            _isActive = false;
        }

        public override void OnGameIsRunning()
        {
            SetAlpha(1);
            _isActive = true;
        }


        public override void OnTick(float deltaTime)
        {
            if (!_isActive)
            {
                return;
            }

            var position = _player.GetSystem<PlayerController>().GetAimPoint();
            Vector3 screenPoint = _mainCamera.WorldToScreenPoint(position);
            _interactableTooltip.transform.position = screenPoint + new Vector3(0, 30, 0);
        }

        private void OnInteractableChanged(EntityBase obj)
        {
            _target = obj;
            if (_target)
            {
                _targetInteractionSystem = _target.GetSystem<EntityInteractionSystem>();
                var actions = _targetInteractionSystem.GetActions(_interactionSystem.GetOwner());
                if (actions.Count > 0)
                {
                    ActionRuntime action = actions[0];
                    _interactableTooltip.text = action.DisplayName;
                    _interactableTooltip.gameObject.SetActive(true);
                    UI_Manager.Instance.OnCursorTypeChanged(action.CursorType);
                }
                else
                {
                    _interactableTooltip.gameObject.SetActive(false);
                    UI_Manager.Instance.OnCursorTypeChanged(UI_CursorType.Default);
                }
                _isActive = true;
            }
            else
            {
                _interactableTooltip.gameObject.SetActive(false);
                UI_Manager.Instance.OnCursorTypeChanged(UI_CursorType.Default);
                _isActive = false;
            }
        }
    }
}