using System;
using _Core;
using TMPro;
using UnityEngine;

namespace _UI
{
    public class UI_TimerSystem : UI_System
    {
        [SerializeField] private TextMeshProUGUI _timerText;

        private bool _isActive = false;

        public override Type GetProviderType()
        {
            return typeof(UI_TimerSystem);
        }

        public override void OnTick(float deltaTime)
        {
            if (!_isActive)
                return;

            _G.GetGame().GetRemainingTime(out var minutes, out var seconds);
            _timerText.text = $"{minutes:00}:{seconds:00}";
        }

        protected override void OnPlayerSet()
        {
            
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
    }
}