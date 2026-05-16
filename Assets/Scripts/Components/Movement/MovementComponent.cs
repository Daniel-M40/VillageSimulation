using System;
using Assets.Scripts.Interfaces;
using UnityEngine;

namespace Components.Movement
{
    public class MovementComponent : MonoBehaviour, IMovementComponent
    {
        private Vector2 _destination;
        private Transform _targetTransform;

        private void Awake()
        {
            _targetTransform = transform.parent != null ? transform.parent : transform;
        }

        public Action OnReachedDestination { get; set; }
        public Action<Vector2> OnMoveDirectionChanged { get; set; }
        public new Transform transform => gameObject.transform;
        
        public float MovementSpeed { get; set; } = 10;


        public void SetDestination(Vector2 destination)
        {
            _destination = destination;

            destination = (_destination - (Vector2)_targetTransform.position).normalized;
            OnMoveDirectionChanged?.Invoke(destination);
        }

        public void MoveTo()
        {
            // Move parent or self
            _targetTransform.position = Vector2.MoveTowards(
                _targetTransform.position,
                _destination,
                MovementSpeed * Time.deltaTime
            );

            if (HasReachedDestination()) OnReachedDestination?.Invoke();
        }

        public void Stop()
        {
            OnReachedDestination?.Invoke();
            _destination = _targetTransform.position;
        }

        public bool HasReachedDestination()
        {
            return Vector2.Distance(_targetTransform.position, _destination) < 0.1f;
        }

        public bool HasPath()
        {
            return _destination != Vector2.zero;
        }
    }
}