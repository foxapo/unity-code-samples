using System;
using _Common;
using _Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _UI
{
    public class UI_GameFinishSystem : UI_System
    {
        [SerializeField] private TextMeshProUGUI _gameFinishText;
        [SerializeField] private Button _continueButton;

        protected override void Awake()
        {
            base.Awake();
            _continueButton.onClick?.AddListener(OnContinueButtonClicked);
        }

        private void OnContinueButtonClicked()
        {
            EventDispatcher.DispatchEvent(Events.UI.RequestFinishLevel);
        }

        public override Type GetProviderType()
        {
            return typeof(UI_GameFinishSystem);
        }

        public override void OnTick(float deltaTime)
        {
        }

        protected override void OnPlayerSet()
        {
        }

        public override void OnGameIsNotRunning()
        {
        }

        public override void OnGameIsRunning()
        {
            SetAlpha(0);
        }

        public void Show()
        {
            SetAlpha(1);
        }
    }
}