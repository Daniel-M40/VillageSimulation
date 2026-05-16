namespace AI.Strategies.Action
{
    public class IdleStrategy : IActionStrategy
    {
        private readonly CountdownTimer timer;

        public IdleStrategy(float duration)
        {
            timer = new CountdownTimer(duration);
            timer.OnTimerStart += () => Complete = false;
            timer.OnTimerStop += () => Complete = true;
        }

        public bool CanPerform => true; // Agent can always Idle
        public bool InProgress { get; set; }
        public bool Complete { get; private set; }

        public void Start()
        {
            InProgress = true;

            timer.Start();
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
            return new IdleStrategy(5);
        }
    }
}