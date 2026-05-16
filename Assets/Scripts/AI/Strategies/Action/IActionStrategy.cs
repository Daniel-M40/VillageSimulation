namespace AI.Strategies.Action
{
    public interface IActionStrategy
    {
        bool CanPerform { get; }
        bool InProgress { get; set; }
        bool Complete { get; }

        void Start();
        void Update(float deltaTime);
        void Stop();

        IActionStrategy Clone();
    }
}