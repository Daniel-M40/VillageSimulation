using System;
using Assets.Scripts.Interfaces;
using UnityEngine;

namespace AI.Strategies.Action
{
    public class MoveStrategy : IActionStrategy
    {
        private readonly IMovementComponent agent;
        private readonly Func<Vector3> location;

        public MoveStrategy(IMovementComponent agent, Func<Vector3> location)
        {
            this.agent = agent;
            this.location = location;
        }

        public bool CanPerform => !Complete;
        public bool InProgress { get; set; }
        public bool Complete => agent.HasReachedDestination();

        public void Start()
        {
            InProgress = true;

            var targetPos = location();
            Vector2 position = targetPos != null ? targetPos : new Vector2(0, 0);
            agent.SetDestination(position);
        }

        public void Update(float deltaTime)
        {
            agent.MoveTo();
        }

        public void Stop()
        {
            agent.Stop();
        }

        public IActionStrategy Clone()
        {
            return new MoveStrategy(agent, location);
        }
    }
}