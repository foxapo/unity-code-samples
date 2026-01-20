using System;
using _Common;
using _Core;
using UnityEngine;
using UnityEngine.UI;

namespace _UI
{
    public class UI_MainMenuSystem : UI_System
    {
        [SerializeField] private Button _startButton;
        [SerializeField] private Button _quitButton;
        [SerializeField] private Button _tutorialButton;
        [SerializeField] private Button _creditsButton;
        
        protected override void Awake()
        {
            base.Awake();
            _startButton.onClick.AddListener(OnStartButtonClicked);
            _quitButton.onClick.AddListener(Application.Quit);
            _tutorialButton.onClick.AddListener(OnTutorialButtonClicked);
            _creditsButton.onClick.AddListener(OnCreditsButtonClicked);
        }

        private void OnCreditsButtonClicked()
        {
            
        }

        private void OnTutorialButtonClicked()
        {
            EventDispatcher.DispatchEvent(Events.UI.RequestTutorialOpen);
        }

        private void OnStartButtonClicked()
        {
            EventDispatcher.DispatchEvent(Events.UI.RequestStartGame);
            gameObject.SetActive(false);
        }

        public override Type GetProviderType()
        {
            return typeof(UI_MainMenuSystem);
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
        }
    }
}