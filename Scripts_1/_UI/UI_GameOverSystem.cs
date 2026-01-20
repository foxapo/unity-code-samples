using System;
using _Common;
using _Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _UI
{
    public class UI_GameOverSystem : UI_System
    {
        [SerializeField] private TextMeshProUGUI _gameOverText;
        [SerializeField] private Button _restartButton;

        public override Type GetProviderType()
        {
            return typeof(UI_GameOverSystem);
        }

        protected override void Awake()
        {
            base.Awake();
            _restartButton.onClick?.AddListener(() =>
            {
                EventDispatcher.DispatchEvent(Events.UI.RequestRestartGame);
            });
        }

        public override void OnTick(float deltaTime)
        {
        }

        protected override void OnPlayerSet()
        {
        }

        public override void OnGameIsNotRunning()
        {
            if (_G.GetGame().GetGameState() == GameState.TimeUp)
            {
                _gameOverText.text = "Time is up!";
                SetAlpha(1);
            }
            else if (_G.GetGame().GetGameState() == GameState.Caught)
            {
                _gameOverText.text = "You have been caught!";
                SetAlpha(1);
            }
            else
            {
                SetAlpha(0);
            }
        }

        public override void OnGameIsRunning()
        {
            SetAlpha(0);
        }
    }
}