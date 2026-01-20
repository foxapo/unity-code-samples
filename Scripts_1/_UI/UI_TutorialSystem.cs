using System;
using _Core;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _UI
{
    public class UI_TutorialSystem : UI_System
    {
        [SerializeField] private GameObject[] _tutorialPages;
        [SerializeField] private Button _button;
        
        private int _currentPageIndex = 0;

        protected override void Awake()
        {
            base.Awake();
            _button.onClick.AddListener(OnContinueButtonClicked);
        }

        private void OnContinueButtonClicked()
        {
            _tutorialPages[_currentPageIndex].transform.DOScale(0, 0.1f).SetEase(Ease.InBounce).OnComplete(() =>
            {
                _currentPageIndex++;
                if (_currentPageIndex < _tutorialPages.Length)
                {
                    _tutorialPages[_currentPageIndex].transform.localScale = Vector3.zero;
                    _tutorialPages[_currentPageIndex].SetActive(true);
                    _tutorialPages[_currentPageIndex].transform.DOScale(1, 0.3f).SetEase(Ease.OutBack);
                }
                else
                {
                    Hide();
                    _currentPageIndex = 0;
                    // Reset all pages for next time
                    foreach (var page in _tutorialPages)
                    {
                        page.SetActive(false);
                    }
                    _tutorialPages[0].SetActive(true);
                    _tutorialPages[0].transform.localScale = Vector3.one;
                }
            });
        }

        public override Type GetProviderType()
        {
            return typeof(UI_TutorialSystem);
        }

        public void Show()
        {
            SetAlpha(1);
            if (_G.GetGame().GetGameState() == GameState.MainMenu)
            {
                UI_Manager.Instance.GetSystem<UI_MainMenuSystem>().gameObject.SetActive(false);
            }
        }

        public void Hide()
        {
            SetAlpha(0);
            if (_G.GetGame().GetGameState() == GameState.MainMenu)
            {
                UI_Manager.Instance.GetSystem<UI_MainMenuSystem>().gameObject.SetActive(true);
            }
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