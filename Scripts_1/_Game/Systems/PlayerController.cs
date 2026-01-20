using System;
using _Common;
using _Core;
using _Core.Entity;
using _Core.System;
using _Game.Entity;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Game.Systems
{
    public class PlayerController : EntityControllerSystem
    {
        [Header("Misc")] [SerializeField] private CharacterController _characterController;
        [SerializeField] private float _cameraFollowHeight = 1.5f;
        [SerializeField] private float _cameraFollowSpeed = 10f;
        [SerializeField] private Transform _debugTarget;
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _followTarget; // rotates around yaw and follows player position

        [Header("Movement")] 
        [SerializeField] private float _moveSpeed = 3.5f;
        [SerializeField] private float _crouchSpeed = 1.0f;
        [SerializeField] private float _heavySpeed = 1.5f;

        [SerializeField] private float _rotationSpeed = 180f; // degrees per second for yaw
        [SerializeField] private LayerMask _aimLayerMask = ~0;

        [Header("Smoothing")] 
        [SerializeField] private float _inputSmoothing = 30f;
        [SerializeField] private float _dirSmoothing = 10f;
        [SerializeField] private float _accel = 18f;
        [SerializeField] private float _decel = 24f;
        [SerializeField] private float _animSnap = 15f;

        [Header("Debug")] [SerializeField] private Vector2 _smoothMoveInput;
        [SerializeField] private Vector3 _smoothFinalMoveDir;
        [SerializeField] private Vector2 _lookInput;
        [SerializeField] private Vector2 _smoothLookInput;

        [SerializeField] private bool _yawEnabled = true;
        private float _yaw;

        [SerializeField] private bool _pitchEnabled = true;
        private float _pitch;

        [SerializeField] private bool _isFreeLook = false;

        private float _verticalVelocity;
        private Vector3 _lastAimPoint;
        private Vector3 _finalMoveDir;
        private Vector3 _finalMoveVector;
        private PlayerEntity _playerEntity;
        private Vector3 _velocity;
        private bool _isMoving;
        private float _targetSpeed;
        private float _currentSpeed;
        private float _move01;
        private bool _isCrouch = false;
        private bool _isHeavy = false;

        private bool _isActive = false;

        private Vector3 _initialCharacterHeight = Vector3.zero;
        private Vector3 _initialCharacterCenter = Vector3.zero;

        protected override void Awake()
        {
            if (_camera == null) _camera = Camera.main;
            if (_followTarget != null)
                _yaw = _followTarget.eulerAngles.y;
            else if (_camera != null)
                _yaw = _camera.transform.eulerAngles.y;
        }

        private void OnEnable()
        {
        }

        private void OnDisable()
        {
        }

        public override Type GetProviderType()
        {
            return typeof(PlayerController);
        }

        protected override void OnEntityInitialized(EntityBase obj)
        {
            base.OnEntityInitialized(obj);
            _playerEntity = obj as PlayerEntity;

            _initialCharacterHeight = new Vector3(0f, _characterController.height, 0f);
            _initialCharacterCenter = _characterController.center;
        }

        public override void OnGameStateChanged(GameState data)
        {
            if (data == GameState.Running)
            {
                // _playerEntity.GetInputSystem().Player.Move.performed += Input_HandleMove;
                // _playerEntity.GetInputSystem().Player.Move.canceled += Input_HandleMove;

                _playerEntity.GetInputSystem().Player.RotateCamera.performed += _ => _isFreeLook = true;
                _playerEntity.GetInputSystem().Player.RotateCamera.canceled += _ => _isFreeLook = false;

                _playerEntity.GetInputSystem().Player.Look.performed += Input_HandleLook;
                _playerEntity.GetInputSystem().Player.Look.canceled += Input_HandleLook;

                _playerEntity.GetInputSystem().Player.Crouch.performed += Input_HandleCrouch;

                // _playerEntity.GetInputSystem().Player.Drop.performed += Input_HandleDrop;

                _playerEntity.GetSystem<EntityInventorySystem>().EItemAttached += _ => HeavyStateChanged(true);
                _playerEntity.GetSystem<EntityInventorySystem>().EItemDetached += _ => HeavyStateChanged(false);

                _isActive = true;
            }
            else
            {
                _moveInput = Vector2.zero;
                _lookInput = Vector2.zero;
                _smoothMoveInput = Vector2.zero;
                _smoothLookInput = Vector2.zero;
                _smoothFinalMoveDir = Vector2.zero;
                _animator.SetFloat(_Core.Animations.Params.XVelocity, 0f);
                _animator.SetFloat(_Core.Animations.Params.YVelocity, 0f);

                // _playerEntity.GetInputSystem().Player.Move.performed -= Input_HandleMove;
                // _playerEntity.GetInputSystem().Player.Move.canceled -= Input_HandleMove;

                _playerEntity.GetInputSystem().Player.RotateCamera.performed -= _ => _isFreeLook = true;
                _playerEntity.GetInputSystem().Player.RotateCamera.canceled -= _ => _isFreeLook = false;

                _playerEntity.GetInputSystem().Player.Look.performed -= Input_HandleLook;
                _playerEntity.GetInputSystem().Player.Look.canceled -= Input_HandleLook;
                _playerEntity.GetInputSystem().Player.Crouch.performed -= Input_HandleCrouch;
                // _playerEntity.GetInputSystem().Player.Drop.performed -= Input_HandleDrop;   

                _playerEntity.GetSystem<EntityInventorySystem>().EItemAttached -= _ => HeavyStateChanged(true);
                _playerEntity.GetSystem<EntityInventorySystem>().EItemDetached -= _ => HeavyStateChanged(false);

                _isActive = false;
            }
        }

        private void Input_HandleDrop(InputAction.CallbackContext obj)
        {
            _playerEntity.GetSystem<EntityInventorySystem>().DetachEntity(InventorySlot.Hands, GetAimPoint());
        }

        private void Input_HandleMove(InputAction.CallbackContext ctx)
        {
            _moveInput = ctx.ReadValue<Vector2>();
        }

        private void Input_HandleLook(InputAction.CallbackContext ctx)
        {
            _lookInput = ctx.ReadValue<Vector2>();
        }

        private void Input_HandleCrouch(InputAction.CallbackContext obj)
        {
            _isCrouch = !_isCrouch;
            _animator.SetBool(_Core.Animations.Params.IsCrouch, _isCrouch);
            OnCrouchChanged();
        }

        private void OnCrouchChanged()
        {
            if (_isCrouch)
            {
                // Interpolate the height of Character Controller
                _characterController.height = _initialCharacterHeight.y * 0.5f;
                _characterController.center = _initialCharacterCenter * 0.5f;
            }
            else
            {
                _characterController.height = _initialCharacterHeight.y;
                _characterController.center = _initialCharacterCenter;
            }
        }

        private void HeavyStateChanged(bool isHeavy)
        {
            _isHeavy = isHeavy;

            if (_isHeavy && _isCrouch)
            {
                _isCrouch = false;
                _animator.SetBool(_Core.Animations.Params.IsCrouch, _isCrouch);
            }

            _animator.SetLayerWeight(1, _isHeavy ? 1 : 0);
            _animator.SetBool(_Core.Animations.Params.IsHeavy, _isHeavy);
        }


        private void Update()
        {
            if (!_isActive)
                return;

            float dt = Time.deltaTime;

            SmoothInput(dt);
            SmoothLook(dt);
            ComputeMoveState();
            UpdateDirection(dt);
            UpdateRotation(dt);
            UpdateSpeed(dt);
            UpdateCameraFollowPosition(dt);
            UpdateAimPoint();
            ApplyCameraRotation(dt);
            ApplyMovement(dt);
            ApplyAnimations(dt);
        }


        // csharp
        private void SmoothInput(float dt)
        {
            Vector2 raw = _playerEntity != null
                ? _playerEntity.GetInputSystem().Player.Move.ReadValue<Vector2>()
                : _moveInput;

            // Immediate snap for keyboard (digital) presses
            bool keyboardPressed = Keyboard.current != null &&
                                   (Keyboard.current.wKey.isPressed || Keyboard.current.aKey.isPressed ||
                                    Keyboard.current.sKey.isPressed || Keyboard.current.dKey.isPressed);

            if (keyboardPressed)
            {
                _smoothMoveInput = raw;
            }
            else
            {
                // Exponential smoothing for consistent responsiveness across frame rates
                float t = 1f - Mathf.Exp(-_inputSmoothing * dt);
                _smoothMoveInput = Vector2.Lerp(_smoothMoveInput, raw, t);
            }

            // zero tiny noise
            if (_smoothMoveInput.sqrMagnitude < 1e-5f) _smoothMoveInput = Vector2.zero;
        }


        private void SmoothLook(float dt)
        {
            Vector2 targetLook = _playerEntity != null
                ? _playerEntity.GetInputSystem().Player.Look.ReadValue<Vector2>()
                : _lookInput;

            float t = 1f - Mathf.Exp(-_dirSmoothing * dt);
            _smoothLookInput = Vector2.Lerp(_smoothLookInput, targetLook, t);

            if (_smoothLookInput.sqrMagnitude < 1e-5f) _smoothLookInput = Vector2.zero;
        }

        private void ComputeMoveState()
        {
            _isMoving = _smoothMoveInput.sqrMagnitude > 0.0001f;
        }

        private void UpdateDirection(float dt)
        {
            Vector3 camF = _camera.transform.forward;
            Vector3 camR = _camera.transform.right;
            camF.y = 0f;
            camR.y = 0f;
            camF.Normalize();
            camR.Normalize();

            _finalMoveDir = camF * _smoothMoveInput.y + camR * _smoothMoveInput.x;
            if (_finalMoveDir.sqrMagnitude > 0.0001f) _finalMoveDir.Normalize();

            // simple, frame\-rate independent interpolation for final world direction
            float t = 1f - Mathf.Exp(-_dirSmoothing * dt);
            _smoothFinalMoveDir = Vector3.Lerp(_smoothFinalMoveDir, _finalMoveDir, t);

            if (_smoothFinalMoveDir.sqrMagnitude < 1e-5f) _smoothFinalMoveDir = Vector3.zero;
        }

        private void UpdateRotation(float dt)
        {
            if (_smoothFinalMoveDir.sqrMagnitude > 0.01f)
            {
                _owner.transform.rotation = Quaternion.Slerp(_owner.transform.rotation, Quaternion.LookRotation(_smoothFinalMoveDir), dt * _rotationSpeed);
            }
        }

        private void UpdateSpeed(float dt)
        {
            _targetSpeed = !_isMoving ? 0f : GetSpeed();
            float desired = _targetSpeed;
            float rate = desired > _currentSpeed ? _accel : _decel;
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, desired, rate * Time.deltaTime);
        }

        private float GetSpeed()
        {
            if (_isHeavy)
            {
                return _heavySpeed;
            }

            return _isCrouch ? _crouchSpeed : _moveSpeed;
        }

        private void UpdateCameraFollowPosition(float dt)
        {
            _followTarget.position = Vector3.Lerp(_followTarget.position, _owner.transform.position + Vector3.up * _cameraFollowHeight, dt * _cameraFollowSpeed);
        }

        private void UpdateAimPoint()
        {
            Vector2 screen = Pointer.current.position.ReadValue();
            if (Mathf.Abs(screen.x) <= 1.5f && Mathf.Abs(screen.y) <= 1.5f)
            {
                screen = new Vector2(
                    Screen.width * 0.5f + screen.x * Screen.width * 0.5f,
                    Screen.height * 0.5f + screen.y * Screen.height * 0.5f
                );
            }

            // clamp to valid screen rect to avoid rays that point off camera frustum
            screen.x = Mathf.Clamp(screen.x, 0f, Screen.width - 1f);
            screen.y = Mathf.Clamp(screen.y, 0f, Screen.height - 1f);

            // use center of screen for aiming (isometric / gamepad friendly)
            Ray ray = _camera.ScreenPointToRay(screen);
            if (Physics.Raycast(ray, out var hit, 100f, _aimLayerMask))
            {
                _lastAimPoint = hit.point;
            }
        }

        private void ApplyCameraRotation(float dt)
        {
            if (_isFreeLook)
            {
                if (_yawEnabled)
                {
                    _yaw += _smoothLookInput.x * _rotationSpeed * dt;
                }

                if (_pitchEnabled)
                {
                    _pitch -= _smoothLookInput.y * _rotationSpeed * dt;
                    _pitch = Mathf.Clamp(_pitch, -45f, 75f);
                }
            }

            _followTarget.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        private void ApplyMovement(float dt)
        {
            _finalMoveVector = _smoothFinalMoveDir * _currentSpeed;
            _verticalVelocity += Constants.GRAVITY * dt;
            _finalMoveVector.y = _verticalVelocity;
            _characterController.Move(_finalMoveVector * dt);
        }

        private void ApplyAnimations(float dt)
        {
            float targetMove01 = _isMoving ? (_isHeavy) ? 0.5f : 1f : 0f;
            _move01 = Mathf.MoveTowards(_move01, targetMove01, _animSnap * dt);

            float x = Vector3.Dot(_smoothFinalMoveDir, _owner.transform.right) * _move01;
            float y = Vector3.Dot(_smoothFinalMoveDir, _owner.transform.forward) * _move01;

            _animator.SetFloat(_Core.Animations.Params.XVelocity, x, 0.05f, dt);
            _animator.SetFloat(_Core.Animations.Params.YVelocity, y, 0.05f, dt);
        }

        private void LateUpdate()
        {
            if (_debugTarget)
            {
                _debugTarget.position = _lastAimPoint;
            }
        }


        public Vector3 GetAimPoint()
        {
            return _lastAimPoint;
        }

        public Vector3 GetCenterPosition()
        {
            return _owner.transform.position + Vector3.up * (_characterController.height * 0.5f);
        }
    }
}