using System;
using System.Collections.Generic;
using AI;
using MapGenerationSystem;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityUtils;

namespace CameraController
{
    /// <summary>
    ///     Modern top-down 2D camera controller with zoom, WASD movement, and click-to-follow functionality
    /// </summary>
    [RequireComponent(typeof(CinemachineCamera))]
    [RequireComponent(typeof(PlayerInput))]
    public class Camera2DController : MonoBehaviour
    {
        [Header("Cinemachine")] [SerializeField]
        private CinemachineCamera cinemachineCamera;

        [Header("Movement Settings")] [SerializeField]
        private float moveSpeed = 10f;

        [SerializeField] private bool smoothMovement = true;
        [SerializeField] private float movementSmoothTime = 2f;

        [Header("Zoom Settings")] [SerializeField]
        private float minZoom = 1.5f;

        [SerializeField] private float maxZoom = 20f;
        [SerializeField] private float zoomSpeed = 20f;
        [SerializeField] private float zoomSmoothTime = 2f;

        [Header("Click to Follow")] [SerializeField]
        private LayerMask clickableLayer;

        [SerializeField] private bool requireClickableTag;
        [SerializeField] private string clickableTag = "Clickable";

        [Header("Pan Settings")] [SerializeField]
        private float panSpeed = 1f;

        [SerializeField] private bool invertPanX;
        [SerializeField] private bool invertPanY;
        private bool _bIsFollowingTarget;

        // Pan variables
        private bool _bIsPanning;
        private InputAction _clickAction;

        // Private variables

        private float _currentZoom;
        private Vector2 _lastMousePosition;
        private Camera _mainCamera;
        private InputAction _moveAction;


        // Input System
        private Vector2 _moveInput;
        private InputAction _panAction;
        private InputAction _panDragAction;

        private PlayerInput _playerInput;
        private float _targetZoom;
        private GameObject _tempTarget;
        private Vector3 _velocity = Vector3.zero;

        // Input actions
        private InputAction _zoomAction;

        private float _zoomVelocity;

        private void Awake()
        {
            _mainCamera = Camera.main;

            // Setup Input System
            _playerInput = GetComponent<PlayerInput>();
        }

        private void Start()
        {
            // Setup Cinemachine camera if not assigned
            if (cinemachineCamera == null) cinemachineCamera = GetComponent<CinemachineCamera>();

            // Initialize zoom
            _currentZoom = cinemachineCamera.Lens.OrthographicSize;
            _targetZoom = _currentZoom;

            // Setup input actions
            SetupInputActions();
        }


        private void Update()
        {
            //Movement
            HandleZoom();
            HandleMovement();
            HandlePan();
        }

        private void OnEnable()
        {
            _moveAction?.Enable();
            _zoomAction?.Enable();
            _clickAction?.Enable();
            _panAction?.Enable();
            _panDragAction?.Enable();
        }

        private void OnDisable()
        {
            _moveAction?.Disable();
            _zoomAction?.Disable();
            _clickAction?.Disable();
            _panAction?.Disable();
            _panDragAction?.Disable();
        }

        private void OnDestroy()
        {
            // Unsubscribe from events
            if (_clickAction != null) _clickAction.performed -= OnClick;

            // Unsubscribe pan events
            if (_panAction != null)
            {
                _panAction.started -= OnPanStarted;
                _panAction.canceled -= OnPanCanceled;
            }
        }

        //EVENTS
        public event Action<GoapAgent> OnClickNpc;


        public List<EBiomeType> GetVisibleTiles()
        {
            if (_mainCamera == null) return new List<EBiomeType>();

            // Get camera bounds in world space
            var height = _mainCamera.orthographicSize * 2f;
            var width = height * _mainCamera.aspect;

            var cameraPos = _mainCamera.transform.position;
            var minWorld = cameraPos - new Vector3(width / 2f, height / 2f, 0);
            var maxWorld = cameraPos + new Vector3(width / 2f, height / 2f, 0);

            return MapGeneration.Instance?.GetVisibleTiles(minWorld, maxWorld) ?? new List<EBiomeType>();
        }

        private void SetupInputActions()
        {
            // Get or create the input actions
            if (_playerInput != null && _playerInput.actions != null)
            {
                _moveAction = _playerInput.actions["Move"];
                _zoomAction = _playerInput.actions["Zoom"];
                _clickAction = _playerInput.actions["Click"];
                _panAction = _playerInput.actions["Pan"];
                _panDragAction = _playerInput.actions["PanDrag"];
            }

            // Subscribe to click action
            if (_clickAction != null) _clickAction.performed += OnClick;

            // Subscribe to pan
            if (_panAction != null)
            {
                _panAction.started += OnPanStarted;
                _panAction.canceled += OnPanCanceled;
            }
        }

        private void HandleZoom()
        {
            if (_zoomAction == null) return;

            // Get scroll wheel input from new Input System
            var scrollInput = _zoomAction.ReadValue<float>();

            if (scrollInput != 0f)
            {
                // Scale down scroll value
                _targetZoom -= scrollInput * zoomSpeed * Time.unscaledDeltaTime;
                _targetZoom = Mathf.Clamp(_targetZoom, minZoom, maxZoom);
            }

            // Smooth zoom
            _currentZoom = Mathf.SmoothDamp(_currentZoom, _targetZoom, ref _zoomVelocity, zoomSmoothTime);
            cinemachineCamera.Lens.OrthographicSize = _currentZoom;
        }

        private void HandleMovement()
        {
            if (_moveAction == null) return;

            // Get WASD input from new Input System
            _moveInput = _moveAction.ReadValue<Vector2>();

            // If any movement key is pressed, stop following clicked target
            if (_moveInput.sqrMagnitude > 0.01f)
                _bIsFollowingTarget = false;

            // Only move manually if not following a target
            if (!_bIsFollowingTarget && _moveInput.sqrMagnitude > 0.01f)
            {
                var moveDirection = new Vector3(_moveInput.x, _moveInput.y, 0f).normalized;

                //NOTE: USED UNSCALED AS INCREASING THE SPEED OF THE GAME AFFECTS THE CAMERA MOVEMENT SPEED
                var targetPosition = cinemachineCamera.transform.position +
                                     moveDirection * (moveSpeed * Time.unscaledDeltaTime);

                if (smoothMovement)
                    cinemachineCamera.transform.position = Vector3.SmoothDamp(
                        cinemachineCamera.transform.position,
                        targetPosition,
                        ref _velocity,
                        movementSmoothTime
                    );
                else
                    cinemachineCamera.transform.position = targetPosition;
            }
        }

        private void OnPanStarted(InputAction.CallbackContext context)
        {
            _bIsPanning = true;
            _lastMousePosition = Mouse.current.position.ReadValue();

            // Stop following when panning starts
            _bIsFollowingTarget = false;
        }

        private void OnPanCanceled(InputAction.CallbackContext context)
        {
            _bIsPanning = false;
        }

        private void HandlePan()
        {
            if (!_bIsPanning || _panDragAction == null) return;

            // Get mouse delta (how much the mouse moved this frame)
            var mouseDelta = _panDragAction.ReadValue<Vector2>();

            if (mouseDelta.sqrMagnitude > 0.01f)
            {
                // Convert screen space delta to world space
                // Negative because dragging right should move camera left
                var deltaX = -mouseDelta.x * panSpeed * _currentZoom * Time.unscaledDeltaTime;
                var deltaY = -mouseDelta.y * panSpeed * _currentZoom * Time.unscaledDeltaTime;

                // Apply inversion if enabled
                if (invertPanX) deltaX = -deltaX;
                if (invertPanY) deltaY = -deltaY;

                var panMovement = new Vector3(deltaX, deltaY, 0f);
                var newPosition = cinemachineCamera.transform.position + panMovement;
                newPosition.z = cinemachineCamera.transform.position.z;

                cinemachineCamera.transform.position = newPosition;
            }
        }

        private void OnClick(InputAction.CallbackContext context)
        {
            if (_mainCamera == null) return;

            var mousePosition = Mouse.current.position.ReadValue();
            var screenPos = _mainCamera.ScreenToWorldPoint(mousePosition);

            //var hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, clickableLayer);
            var colliderArr = Physics2D.OverlapAreaAll(screenPos, screenPos.Add(5), clickableLayer);

            foreach (Collider2D collider in colliderArr)
            {
                if (collider != null)
                {
                    //get sensor comp from the collider
                    var goapAgent = collider.GetComponent<GoapAgent>();

                    if (goapAgent == null) continue;

                    if (goapAgent != null)
                    {
                        FollowTarget(goapAgent.transform);

                        //Emit GOAP Agent to UI so we can display the stats and other information
                        OnClickNpc?.Invoke(goapAgent);
                        
                        return;
                    }
                }
            }
            
            StopFollowing();
        }

        /// <summary>
        ///     Makes the camera follow a specific target
        /// </summary>
        public void FollowTarget(Transform target)
        {
            if (target != null)
            {
                cinemachineCamera.Follow = target;

                var tracking = cinemachineCamera.GetComponent<CinemachinePositionComposer>();

                if (tracking != null) tracking.enabled = true;

                _bIsFollowingTarget = true;
            }
        }

        /// <summary>
        ///     Stops following any target and returns to manual control
        /// </summary>
        private void StopFollowing()
        {
            if (_bIsFollowingTarget)
            {
                var tracking = cinemachineCamera.GetComponent<CinemachinePositionComposer>();
                if (tracking != null) tracking.enabled = false;

                _bIsFollowingTarget = false;
                _velocity = Vector3.zero;
            }
        }

        /// <summary>
        ///     Instantly sets the camera position (useful for teleporting)
        /// </summary>
        public void SetPosition(Vector3 position)
        {
            StopFollowing();
            cinemachineCamera.transform.position =
                new Vector3(position.x, position.y, cinemachineCamera.transform.position.z);
        }

        /// <summary>
        ///     Sets the zoom level
        /// </summary>
        public void SetZoom(float zoom)
        {
            _targetZoom = Mathf.Clamp(zoom, minZoom, maxZoom);
        }

        public float GetCurrentZoom()
        {
            return _currentZoom;
        }
    }
}