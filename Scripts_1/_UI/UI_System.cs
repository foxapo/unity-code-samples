using System;
using _Common.Interfaces;
using _Core.Entity;
using DG.Tweening;
using UnityEngine;

namespace _UI
{
    public abstract class UI_System : MonoBehaviour, IUISystem
    {
        [SerializeField] private bool _isEnabledUponStart;

        protected PlayerEntityBase _player;

        protected CanvasGroup _canvasGroup;
        public abstract Type GetProviderType();

        public abstract void OnTick(float deltaTime);

        protected virtual void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            if (!_isEnabledUponStart)
            {
                gameObject.SetActive(false);
                SetAlpha(0);
            }
        }

        public void SetOwner(EntityBase owner)
        {
            _player = owner as PlayerEntityBase;
            OnPlayerSet();
        }

        protected abstract void OnPlayerSet();

        public abstract void OnGameIsNotRunning();

        public abstract void OnGameIsRunning();

        protected void SetAlpha(int alpha)
        {
            if (!Mathf.Approximately(_canvasGroup.alpha, alpha))
            {
                if (alpha == 1 && Mathf.Approximately(_canvasGroup.alpha, 0))
                {
                    gameObject.SetActive(true);
                }

                DOTween.To(() => _canvasGroup.alpha, x => _canvasGroup.alpha = x, alpha, 0.1f).SetEase(Ease.InOutSine).OnComplete(() =>
                {
                    if (alpha == 0)
                    {
                        gameObject.SetActive(false);
                    }
                });
            }
        }
    }
}