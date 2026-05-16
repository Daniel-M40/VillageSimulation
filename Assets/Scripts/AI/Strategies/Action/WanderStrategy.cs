using Assets.Scripts.Interfaces;
using Random = UnityEngine.Random;

namespace AI.Strategies.Action
{
    public class WanderStrategy : IActionStrategy
    {
        private readonly IMovementComponent agent;
        private readonly float wanderRadius;

        public WanderStrategy(IMovementComponent agent, float wanderRadius)
        {
            this.agent = agent;
            this.wanderRadius = wanderRadius;
        }

        public bool CanPerform => !Complete;
        public bool InProgress { get; set; }
        public bool Complete => agent.HasReachedDestination();

        public void Start()
        {
            var randomDirection = (Random.insideUnitSphere * wanderRadius).With(z: 0);

            agent.SetDestination(randomDirection);

            InProgress = true;
        }

        public void Update(float deltaTime)
        {
            agent.MoveTo();
        }

        public void Stop()
        {
        }

        public IActionStrategy Clone()
        {
            return new WanderStrategy(agent, wanderRadius);
        }
    }
}