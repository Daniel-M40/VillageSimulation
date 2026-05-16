using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AI.Strategies.Action
{
    public class SpawnStrategy : IActionStrategy
    {
        private readonly GameObject spawnItem;
        private readonly Func<Vector3> spawnPosition;
        private readonly float spawnTimerDuration;
        private readonly CountdownTimer timer;

        public SpawnStrategy(float spawnTimerDuration, GameObject spawnItem, Func<Vector3> position)
        {
            this.spawnTimerDuration = spawnTimerDuration;
            this.spawnItem = spawnItem;
            spawnPosition = position;

            timer = new CountdownTimer(spawnTimerDuration);
            timer.OnTimerStart += () => Complete = false;

            //spawn object once timer has finished
            timer.OnTimerStop += ActionComplete;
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
            return new SpawnStrategy(spawnTimerDuration, spawnItem, spawnPosition);
        }

        private void ActionComplete()
        {
            Complete = true;

            if (spawnItem == null)
            {
                Debug.LogError("Spawn Item is null");
                return;
            }

            if (spawnPosition() == null)
            {
                Debug.LogError("Spawn Position is null");
                return;
            }

            Object.Instantiate(spawnItem, spawnPosition(), Quaternion.identity);
        }
    }
}