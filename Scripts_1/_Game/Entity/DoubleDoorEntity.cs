using _Core;
using _Core.Entity;
using _Core.Inventory;
using DG.Tweening;
using UnityEngine;

namespace _Game.Entity
{
    public class DoubleDoorEntity : EntityBase
    {
        [SerializeField] private bool _isOpened = false;
        [SerializeField] private bool _isLocked = false;

        [SerializeField] private InventoryItem _keyItem;
        [SerializeField] private bool _destroyKeyOnUse = true;
        
        [SerializeField] private Vector3 _openedRotation;
        [SerializeField] private Vector3 _closedRotation;
        [SerializeField] private Vector3 _lockedRotation;
        
        [SerializeField] private float _duration = 0.5f;

        [SerializeField] private AudioClip _openSound;
        [SerializeField] private AudioClip _closeSound;
        [SerializeField] private AudioClip _lockedSound;
        [SerializeField] private AudioClip _unlockSound;

        [SerializeField] private Transform _leftDoorMesh;
        [SerializeField] private Transform _rightDoorMesh;

        public InventoryItem GetKeyItem() => _keyItem;
        public bool ShouldDestroyKeyOnUse() => _destroyKeyOnUse;
        
        protected override void AwakeFinished()
        {
        }

        public bool IsOpen => _isOpened;
        public bool IsLocked => _isLocked;

        public void Open()
        {
            if (_isLocked)
            {
                _leftDoorMesh.DOLocalRotate(_lockedRotation, 0.25f, RotateMode.Fast).SetLoops(2, LoopType.Yoyo);
                _rightDoorMesh.DOLocalRotate(-_lockedRotation, 0.25f, RotateMode.Fast).SetLoops(2, LoopType.Yoyo);
                _G.GetGame().PlaySoundOnPosition(_lockedSound, _leftDoorMesh.position, 0.5f);
                return;
            }

            _leftDoorMesh.DOLocalRotate(_openedRotation, _duration, RotateMode.Fast);
            _rightDoorMesh.DOLocalRotate(-_openedRotation, _duration, RotateMode.Fast);
            _G.GetGame().PlaySoundOnPosition(_openSound, _leftDoorMesh.position, 0.5f);
            _isOpened = true;
        }

        public void Close()
        {
            _leftDoorMesh.DOLocalRotate(_closedRotation, _duration, RotateMode.Fast);
            _rightDoorMesh.DOLocalRotate(_closedRotation, _duration, RotateMode.Fast);
            _G.GetGame().PlaySoundOnPosition(_closeSound, _leftDoorMesh.position, 0.5f);
            _isOpened = false;
        }

        public void Lock()
        {
            _isLocked = true;
        }

        public void Unlock()
        {
            _G.GetGame().PlaySoundOnPosition(_unlockSound, _leftDoorMesh.position, 0.5f);
            _isLocked = false;
        }


#if UNITY_EDITOR
        [ContextMenu("Open")]
        private void OpenEditor()
        {
            Open();
        }

        [ContextMenu("Close")]
        private void CloseEditor()
        {
            Close();
        }
#endif
    }
}