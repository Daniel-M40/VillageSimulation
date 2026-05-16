using Components.Movement;
using Entities.Villager;
using Level.World;
using MapGenerationSystem;
using UnityEngine;

namespace Components.VillagerAnimator
{
    [RequireComponent(typeof(MovementComponent))]
    public class VillagerAnimator : MonoBehaviour
    {
        [SerializeField] private RuntimeAnimatorController landAnimator;
        [SerializeField] private RuntimeAnimatorController waterAnimator;

        private Animator _animator;
        private EBiomeType _currentBiome;
        private Vector2 _lastDirection;
        private MovementComponent _movementComponent;
        private SpriteRenderer _renderer;
        private VillagerAI _villager;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _villager = GetComponent<VillagerAI>();
            _renderer = GetComponent<SpriteRenderer>();
            _movementComponent = GetComponent<MovementComponent>();

            _movementComponent.OnMoveDirectionChanged += HandleMovement;
            _movementComponent.OnReachedDestination += HandleMovementStop;
            _villager.OnTaskStart += HandleCollectingStart;
            _villager.OnTaskCompleted += HandleCollectingStop;
        }

        private void FixedUpdate()
        {
            CheckBiomeChange();
        }

        private void CheckBiomeChange()
        {
            var biomeType = GoapWorldRegistry.Instance.GetBiomeAtWorldPosition(transform.position);

            if (biomeType != _currentBiome)
            {
                _currentBiome = biomeType;

                // Swap animator controller based on biome
                var newController = biomeType == EBiomeType.Water ? waterAnimator : landAnimator;

                if (_animator.runtimeAnimatorController != newController)
                {
                    // Store current state before swapping
                    var wasWalking = _animator.GetBool("IsWalking");
                    var wasCollecting = _animator.GetBool("IsCollecting");

                    _animator.runtimeAnimatorController = newController;

                    // Restore state after swapping
                    _animator.SetFloat("InputX", _lastDirection.x);
                    _animator.SetFloat("InputY", _lastDirection.y);
                    _animator.SetFloat("LastInputX", _lastDirection.x);
                    _animator.SetFloat("LastInputY", _lastDirection.y);
                    _animator.SetBool("IsWalking", wasWalking);
                    _animator.SetBool("IsCollecting", wasCollecting);
                }
            }
        }

        private void HandleMovement(Vector2 direction)
        {
            _lastDirection = direction;
            _animator.SetFloat("InputX", direction.x);
            _animator.SetFloat("InputY", direction.y);
            _animator.SetBool("IsWalking", true);

            // Flip sprite if facing left
            _renderer.flipX = direction.x < 0;
        }

        private void HandleMovementStop()
        {
            _animator.SetFloat("LastInputX", _lastDirection.x);
            _animator.SetFloat("LastInputY", _lastDirection.y);
            _animator.SetBool("IsWalking", false);
        }

        private void HandleCollectingStart()
        {
            _animator.SetFloat("LastInputX", _lastDirection.x);
            _animator.SetFloat("LastInputY", _lastDirection.y);
            _animator.SetBool("IsCollecting", true);
        }

        private void HandleCollectingStop()
        {
            _animator.SetFloat("LastInputX", _lastDirection.x);
            _animator.SetFloat("LastInputY", _lastDirection.y);
            _animator.SetBool("IsCollecting", false);
        }
    }
}