using System;
using _Common;
using _Core;
using UnityEngine;
using UnityEngine.UI;

namespace _UI
{
    public class UI_PauseSystem : UI_System
    {
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _quitGameButton;
        
        private bool _isActive = false;
        public bool IsActive => _isActive;

        protected override void Awake()
        {
            base.Awake();
            _resumeButton.onClick?.AddListener(() =>
            {
                Debug.Log("Resuming Game...");
                EventDispatcher.DispatchEvent(Events.UI.RequestResumeGame);
                TogglePauseMenu(false);
            });
            
            _quitGameButton.onClick?.AddListener(() =>
            {
                Application.Quit();
            });
        }

        public override Type GetProviderType()
        {
            return typeof(UI_PauseSystem);
        }

        public override void OnTick(float deltaTime)
        {
        }

        protected override void OnPlayerSet()
        {
        }

        public override void OnGameIsNotRunning()
        {
            if (_G.GetGame().GetGameState() == GameState.Paused)
            {
                TogglePauseMenu(true);
            }
            else
            {
                TogglePauseMenu(false);
            }
        }

        public override void OnGameIsRunning()
        {
            TogglePauseMenu(false);
        }

        public void TogglePauseMenu(bool state)
        {
            if (state)
            {
                SetAlpha(1);
                _isActive = true;
            }
            else
            {
                SetAlpha(0);
                _isActive = false;
            }
        }
    }
}