using System;

namespace AI.Strategies.Action
{
    public class AttackStrategy : IActionStrategy
    {
        private readonly AnimationController animations;

        private readonly CountdownTimer timer;

        public AttackStrategy(AnimationController animations)
        {
            this.animations = animations;
            timer = new CountdownTimer(animations.GetAnimationLength(animations.attackClip));
            timer.OnTimerStart += () => Complete = false;
            timer.OnTimerStop += () => Complete = true;
        }

        public bool CanPerform => true; // Agent can always attack
        public bool InProgress { get; set; }
        public bool Complete { get; private set; }

        public void Start()
        {
            InProgress = true;

            timer.Start();
            animations.Attack();
        }

        public void Update(float deltaTime)
        {
            timer.Tick(deltaTime);
        }

        public void Stop()
        {
        }

        public IActionStrategy Clone()
        {
            throw new NotImplementedException();
        }
    }
}