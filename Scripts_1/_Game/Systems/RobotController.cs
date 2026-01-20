using System;
using _Core.Entity;
using _Game.Entity;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace _Game.Systems
{
    public class RobotController : NPCController
    {
        [SerializeField] private Transform _bodyTransform;
        [SerializeField] private Transform _rotorTransform;
        [SerializeField] private float _rotorSpeed = 100f;

        [Header("Levitation")] 
        [SerializeField] private bool _enableLevitation = true;
        [SerializeField] private float _levitationAmplitude = 0.25f;
        [SerializeField] private float _levitationFrequency = 1f;

        [SerializeField] private float _tiltAmplitude = 5f;
        [SerializeField] private float _tiltFrequency = 1f;

        // cycles per second
        [SerializeField] private bool _useLocalPosition = true;

        private Vector3 _initialPosition;

        private float _levitationTime;
        private float _tiltTime;

        private float _defaultLevitationAmplitude;
        private float _defaultLevitationFrequency;

        private float _defaultTiltAmplitude;
        private float _defaultTiltFrequency;

        private bool _isNotifyInProgress = false;

        [SerializeField] private AudioSource _audioSource;

        // private Sequence _statusSequence;

        public override Type GetProviderType()
        {
            return typeof(RobotController);
        }

        protected override void OnEntityInitialized(EntityBase obj)
        {
            base.OnEntityInitialized(obj);
            _initialPosition = _useLocalPosition ? _bodyTransform.localPosition : _bodyTransform.position;
            _levitationTime = 0f;
            
            _defaultLevitationAmplitude = _levitationAmplitude;
            _defaultLevitationFrequency = _levitationFrequency;
            _defaultTiltAmplitude = _tiltAmplitude;
            _defaultTiltFrequency = _tiltFrequency;
            
            obj.GetSystem<NPCDetectionSystem>().StatusChanged += OnDetectionStatusChanged;
        }


        public override void OnTick(float dt)
        {
            base.OnTick(dt);
            if (_rotorTransform != null)
            {
                _rotorTransform.Rotate(Vector3.up, _rotorSpeed * dt);
            }


            if (_enableLevitation)
            {
                _levitationTime += dt;
                _tiltTime += dt;

                float yOffset = Mathf.Sin(_levitationTime * _levitationFrequency * Mathf.PI * 2f) * _levitationAmplitude;
                float zOffset = Mathf.Cos(_tiltTime * _tiltFrequency * Mathf.PI * 2f) * _tiltAmplitude * 0.5f;

                Vector3 pos = _initialPosition + Vector3.up * yOffset;
                Vector3 rot = _bodyTransform.localRotation.eulerAngles;

                rot.z = zOffset * 10f; // Tilt effect

                if (_useLocalPosition)
                {
                    _bodyTransform.localPosition = pos;
                    _bodyTransform.localRotation = Quaternion.Euler(rot);
                }
                else
                {
                    _bodyTransform.position = pos;
                    _bodyTransform.rotation = Quaternion.Euler(rot);
                }
            }
        }

        private void OnDetectionStatusChanged(RobotStatus status)
        {
            NotifyStatusChange(status).Forget();
        }

        private async UniTaskVoid NotifyStatusChange(RobotStatus status)
        {
            if (_isNotifyInProgress)
            {
                return;
            }

            _isNotifyInProgress = true;

            float multiplier = status switch
            {
                RobotStatus.Alerted => 1.25f,
                RobotStatus.Aggressive => 1.5f,
                _ => 1f
            };

            float duration = 1.0f;

            _levitationAmplitude = _defaultLevitationAmplitude * multiplier;
            _levitationFrequency = _defaultLevitationFrequency * multiplier;
            _tiltAmplitude = _defaultTiltAmplitude * multiplier;
            _tiltFrequency = _defaultTiltFrequency * multiplier;

            await UniTask.Delay((int)(duration * 1000));

            _levitationAmplitude = _defaultLevitationAmplitude;
            _levitationFrequency = _defaultLevitationFrequency;
            _tiltAmplitude = _defaultTiltAmplitude;
            _tiltFrequency = _defaultTiltFrequency;

            _isNotifyInProgress = false;
        }

        // private void PlayAlertTween()
        // {
        //     // avoid stacking sequences
        //     _statusSequence?.Kill();
        //
        //     float targetLevAmp = _defaultLevitationAmplitude * AlertMultiplier;
        //     float targetLevFreq = _defaultLevitationFrequency * AlertMultiplier;
        //     float targetTiltAmp = _defaultTiltAmplitude * AlertMultiplier;
        //     float targetTiltFreq = _defaultTiltFrequency * AlertMultiplier;
        //
        //     _statusSequence = DOTween.Sequence();
        //     // tween up
        //     _statusSequence.Append(DOTween.To(() => _levitationAmplitude, x => _levitationAmplitude = x, targetLevAmp, AlertTweenDuration));
        //     _statusSequence.Join(DOTween.To(() => _levitationFrequency, x => _levitationFrequency = x, targetLevFreq, AlertTweenDuration));
        //     _statusSequence.Join(DOTween.To(() => _tiltAmplitude, x => _tiltAmplitude = x, targetTiltAmp, AlertTweenDuration));
        //     _statusSequence.Join(DOTween.To(() => _tiltFrequency, x => _tiltFrequency = x, targetTiltFreq, AlertTweenDuration));
        //
        //     // hold
        //     _statusSequence.AppendInterval(AlertHoldSeconds);
        //
        //     // tween back
        //     _statusSequence.Append(DOTween.To(() => _levitationAmplitude, x => _levitationAmplitude = x, _defaultLevitationAmplitude, AlertTweenDuration));
        //     _statusSequence.Join(DOTween.To(() => _levitationFrequency, x => _levitationFrequency = x, _defaultLevitationFrequency, AlertTweenDuration));
        //     _statusSequence.Join(DOTween.To(() => _tiltAmplitude, x => _tiltAmplitude = x, _defaultTiltAmplitude, AlertTweenDuration));
        //     _statusSequence.Join(DOTween.To(() => _tiltFrequency, x => _tiltFrequency = x, _defaultTiltFrequency, AlertTweenDuration));
        //
        //     _statusSequence.SetEase(Ease.InOutSine);
        //     _statusSequence.Play();
        // }
    }
}