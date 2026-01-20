using System;
using System.Collections.Generic;
using _Common;
using _Core;
using _Core.Entity;
using UnityEngine;

namespace _UI
{
    [Serializable]
    public struct UI_CursorTypeSettings
    {
        public UI_CursorType CursorType;
        public Texture2D CursorTexture;
        public Vector2 Hotspot;
    }

    public class UI_Manager : MonoBehaviourSingleton<UI_Manager>
    {
        [SerializeField] private List<UI_System> _systemsToRegister;
        [SerializeField] private List<UI_CursorTypeSettings> _cursors;
        private readonly Dictionary<UI_CursorType, UI_CursorTypeSettings> _cursorTypeSettings = new Dictionary<UI_CursorType, UI_CursorTypeSettings>();
        private TypeRegistry<UI_System> _systems = new TypeRegistry<UI_System>();
        private PlayerEntityBase _player;
        private GameState _gameState = GameState.None;
        private float _dt;

        protected override void Init()
        {
            foreach (var system in _systemsToRegister)
            {
                _systems.RegisterProvider(system);
            }

            foreach (var cursor in _cursors)
            {
                _cursorTypeSettings[cursor.CursorType] = cursor;
                // Debug.Log($"Registered cursor: {cursor.CursorType} with texture {cursor.CursorTexture.name}");
            }

            EventDispatcher.RegisterEvent<PlayerEntityBase>(Events.Game.PlayerChanged, OnPlayerChanged);
            EventDispatcher.RegisterEvent<GameState>(Events.Game.GameStateChanged, OnGameStateChanged);
            EventDispatcher.RegisterEvent<UI_CursorType>(Events.UI.CursorTypeChanged, OnCursorTypeChanged);
            EventDispatcher.RegisterEvent(Events.UI.RequestTutorialOpen, OpenTutorial);
            
            _G.GetGame().GetInput().Player.Pause.performed += HandleInput_Pause;
            OnCursorTypeChanged(UI_CursorType.Default);
        }

        private void OpenTutorial()
        {
            GetSystem<UI_TutorialSystem>().Show();
        }

        public void OnCursorTypeChanged(UI_CursorType data)
        {
            // Debug.Log("Cursor type changed to: " + data);
            // Debug.Log(_cursorTypeSettings[data].CursorTexture);
            Cursor.SetCursor(_cursorTypeSettings[data].CursorTexture, _cursorTypeSettings[data].Hotspot, CursorMode.Auto);
        }

        private void HandleInput_Pause(UnityEngine.InputSystem.InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                if (GetSystem<UI_TutorialSystem>().gameObject.activeInHierarchy)
                {
                    // Do not allow pausing if tutorial is active
                    GetSystem<UI_TutorialSystem>().Hide();
                    return;
                }

                if (_G.GetGame().GetGameState() == GameState.Running)
                {
                    if (!GetSystem<UI_PauseSystem>().IsActive)
                    {
                        // Request pause menu only if no other menu is active
                        EventDispatcher.DispatchEvent(Events.UI.RequestPauseGame);
                    }
                }
                else if (_G.GetGame().GetGameState() == GameState.Paused)
                {
                    if (GetSystem<UI_PauseSystem>().IsActive)
                    {
                        // Request pause menu only if no other menu is active
                        EventDispatcher.DispatchEvent(Events.UI.RequestResumeGame);
                    }
                }
            }
        }

        private void OnGameStateChanged(GameState state)
        {
            _gameState = state;
            switch (_gameState)
            {
                case GameState.None:
                    HandleGameIsNotRunning();
                    break;
                case GameState.Running:
                    HandleGameIsRunning();
                    break;
                case GameState.Paused:
                    HandleGameIsNotRunning();
                    break;
                case GameState.Finished:
                    HandleGameIsNotRunning();
                    GetSystem<UI_GameFinishSystem>().Show();
                    break;
                case GameState.TimeUp:
                    HandleGameIsNotRunning();
                    break;
                case GameState.Caught:
                    HandleGameIsNotRunning();
                    break;
                case GameState.MainMenu:
                    HandleGameIsNotRunning();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(state), state, null);
            }
        }


        private void HandleGameIsRunning()
        {
            foreach (var system in _systems.GetAllProviders())
            {
                ((UI_System)system).OnGameIsRunning();
            }
        }

        private void HandleGameIsNotRunning()
        {
            foreach (var system in _systems.GetAllProviders())
            {
                ((UI_System)system).OnGameIsNotRunning();
            }
        }

        private void OnPlayerChanged(PlayerEntityBase player)
        {
            _player = player;
            foreach (var system in _systems.GetAllProviders())
            {
                system.SetOwner(player);
            }
        }

        public T GetSystem<T>() where T : UI_System
        {
            return _systems.GetProvider<T>();
        }

        private void Update()
        {
            if (_gameState != GameState.Running)
            {
                return;
            }

            _dt = Time.deltaTime;
            foreach (var system in _systems.GetAllProviders())
            {
                system.OnTick(_dt);
            }
        }
    }
}