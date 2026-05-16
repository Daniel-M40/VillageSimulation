using System;
using UnityEngine;

namespace Assets.Scripts.Interfaces
{
    public interface IMovementComponent
    {
        //ATTRIBUTES
        float MovementSpeed { get; set; }
        Action OnReachedDestination { get; set; }
        Action<Vector2> OnMoveDirectionChanged { get; set; }
        Transform transform { get; }


        //FUNCTION
        void SetDestination(Vector2 destination);
        void MoveTo();
        void Stop();
        bool HasReachedDestination();

        bool HasPath();
    }
}