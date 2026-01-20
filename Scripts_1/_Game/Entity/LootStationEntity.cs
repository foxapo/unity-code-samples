using System.Collections.Generic;
using _Common;
using _Core;
using _Core.Entity;
using _Core.System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _Game.Entity
{
    public class LootStationEntity : EntityBase
    {
        [SerializeField] private AudioClip _itemCollectSound;
        [SerializeField] private AudioClip _itemCollect2Sound;

        [SerializeField] private AudioClip _errorSound;

        [SerializeField] private AudioClip _playerEnterSound;
        [SerializeField] private AudioClip _playerExitSound;

        [SerializeField] private List<ItemEntity> _items;

        [SerializeField] private Transform[] _boxesLids;

        [SerializeField] private Transform _collectPointA;
        [SerializeField] private Transform _collectPointB;

        [SerializeField] private Renderer _pcRenderer;
        [SerializeField] private TextMeshPro _counterText;

        [SerializeField] private Material _carpetMaterial;

        [SerializeField] private Material _screenMaterial;
        [SerializeField] private TextMeshPro _totalScoreText;
        [SerializeField] private TextMeshPro _requiredScoreText;
        [SerializeField] private TextMeshPro _totalItemsText;

        private int _lastScore = 0;
        private int _totalScore = 0;
        private bool _displayState = true; // First time true to initialize texts
        private bool _playerPresence = false;

        private MaterialPropertyBlock _mpb;

        protected override void AwakeFinished()
        {
            _mpb = new MaterialPropertyBlock();
            if (_pcRenderer)
            {
                _pcRenderer.GetPropertyBlock(_mpb);
            }

            ToggleText(false);
        }

        protected override void Start()
        {
            base.Start();
            EventDispatcher.RegisterEvent<GameState>(Events.Game.GameStateChanged, OnGameStateChanged);
        }

        protected override void OnGameStateChanged(GameState gameState)
        {
            base.OnGameStateChanged(gameState);
            if (gameState == GameState.Finished || gameState == GameState.TimeUp || gameState == GameState.Caught || gameState == GameState.None)
            {
                // Reset score
                _totalScore = 0;
                _lastScore = 0;
                UpdateScore();
                ToggleText(false);
                CleanupItems();
            }
        }

        private void CleanupItems()
        {
            if (_items.Count > 0)
            {
                // Drop all items
                foreach (var item in _items)
                {
                    if (item)
                    {
                        Destroy(item.gameObject);
                    }
                }
                _items.Clear();
            }
        }

        public void OnPlayerEnter()
        {
            // Enable emission on
            // _mpb.SetInt("_Emission", 1);
            // _pcRenderer.SetPropertyBlock(_mpb);
            _pcRenderer.material.EnableKeyword("_EMISSION");
            _screenMaterial.EnableKeyword("_EMISSION");
            _carpetMaterial.EnableKeyword("_EMISSION");
            ToggleText(true);
            PlaySound(_playerEnterSound);
            _playerPresence = true;
        }

        public void OnPlayerExit()
        {
            // _mpb.SetInt("_Emission", 0);
            // _pcRenderer.SetPropertyBlock(_mpb);
            _pcRenderer.material.DisableKeyword("_EMISSION");
            _screenMaterial.DisableKeyword("_EMISSION");
            _carpetMaterial.DisableKeyword("_EMISSION");
            ToggleText(false);
            PlaySound(_playerExitSound);
            _playerPresence = false;
        }

        private void ToggleText(bool state)
        {
            if (state == _displayState)
            {
                return;
            }
            
            _displayState = state;
            if (_displayState)
            {
                _counterText.text = _items.Count.ToString();
                _totalScoreText.text = _totalScore.ToString();
                _requiredScoreText.text = _G.GetGame().GetLevel().RequiredScore.ToString();
                _totalItemsText.text = _G.GetGame().GetItemsCount();
            }
            else
            {
                _counterText.text = string.Empty;
                _totalScoreText.text = string.Empty;
                _requiredScoreText.text = string.Empty;
                _totalItemsText.text = string.Empty;
            }
        }

        public void AddItem(ItemEntity item)
        {
            if (!item)
            {
                return;
            }

            item.GetSystem<EntityInteractionSystem>().ClearActions();
            // Shake with transform
            transform.DOPunchScale(Vector3.up * 0.1f, 0.3f, 10, 1f).SetEase(Ease.OutSine);
            _items.Add(item);

            // Update counter text
            _counterText.text = _items.Count.ToString();
            if (GetAudioSource())
            {
                GetAudioSource().Play();
            }
        }

        public void OpenLids()
        {
            foreach (var lid in _boxesLids)
            {
                // Tween x local rotation to 90 degrees over 0.5 seconds
                lid.DOLocalRotate(new Vector3(90f, lid.localEulerAngles.y, lid.localEulerAngles.z), 0.5f).SetEase(Ease.OutBack);
            }
        }

        public void CloseLids()
        {
            foreach (var lid in _boxesLids)
            {
                // Tween x local rotation to 0 degrees over 0.5 seconds
                lid.DOLocalRotate(new Vector3(0f, lid.localEulerAngles.y, lid.localEulerAngles.z), 0.5f).SetEase(Ease.InBack);
            }
        }

        public bool ProcessLoot(EntityBase actor)
        {
            if (actor is PlayerEntity player)
            {
                if (_items.Count > 0 && !player.HasItemInHands())
                {
                    OpenLids();
                    PlaySound(_itemCollectSound);
                    PlaySound(_itemCollect2Sound, 0.5f);
                    for (int i = 0; i < _items.Count; i++)
                    {
                        var item = _items[i];
                        if (!item) continue;

                        // Select random collect point 
                        Transform targetPoint = (Random.value > 0.5f) ? _collectPointA : _collectPointB;
                        var capturedItem = item;

                        int scorePerItem = capturedItem.GetInventoryItem().ItemData.ScoreValue;
                        _totalScore += scorePerItem;
                        _G.GetGame().UnregisterItem();

                        var capturedTarget = targetPoint;
                        var seq = DOTween.Sequence();
                        seq.Append(capturedItem.transform.DOMove(capturedTarget.position, 0.5f).SetEase(Ease.InOutQuad));
                        seq.Join(capturedItem.transform.DOPunchScale(Vector3.one * 0.5f, 0.35f, 8, 1f).SetEase(Ease.OutBack));
                        seq.Insert(0f, capturedItem.transform.DORotate(new Vector3(0f, 360f, 0f), 0.5f, RotateMode.FastBeyond360).SetEase(Ease.OutCubic));
                        seq.SetDelay(i * 0.2f).OnComplete(() =>
                        {
                            _items.Remove(capturedItem);
                            _counterText.text = _items.Count.ToString();
                            GetAudioSource().Play();
                            Destroy(capturedItem.gameObject);
                        });
                    }

                    UpdateScore();
                    return true;
                }

                PlaySound(_errorSound);
                // SHake with lids
                foreach (var lid in _boxesLids)
                {
                    lid.DOPunchRotation(new Vector3(10f, 0f, 0f), 0.5f, 10, 1f).SetEase(Ease.InOutSine);
                }
            }

            return false;
        }

        private void OnScoreUpdated()
        {
            EventDispatcher.DispatchEvent(Events.Game.ScoreChanged, _totalScore);
        }

        private void UpdateScore()
        {
            int startScore = _lastScore;
            int endScore = _totalScore;
            float duration = 1.5f;
            float elapsed = 0f;
            DOTween.To(() => elapsed, x => elapsed = x, duration, duration).OnUpdate(() =>
            {
                float t = Mathf.Clamp01(elapsed / duration);
                int currentScore = Mathf.RoundToInt(Mathf.Lerp(startScore, endScore, t));
                _totalScoreText.text = currentScore.ToString();
                _totalItemsText.text = _G.GetGame().GetItemsCount();
            }).OnComplete(() =>
            {
                _lastScore = _totalScore;
                ToggleText(_playerPresence);
                OnScoreUpdated();
            });
        }
    }
}