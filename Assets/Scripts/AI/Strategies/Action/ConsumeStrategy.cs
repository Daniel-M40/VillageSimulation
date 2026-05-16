using System;
using AI.Data;
using Components.Blackboard;
using UnityEngine;

namespace AI.Strategies.Action
{
    public class ConsumeStrategy : IActionStrategy
    {
        private readonly float decreaseAmount;
        private readonly float duration;
        private readonly Func<BlackboardInstance> getBlackboardInstance;
        private readonly float increaseAmount;
        private readonly float perSecond;
        private readonly CountdownTimer timer;
        private readonly AgentActionData actionData;
        private readonly CountdownTimer incrementTimer;

        public ConsumeStrategy(AgentActionData actionData, Func<BlackboardInstance> getBlackboardInstance)
        {
            this.actionData = actionData;
            duration = actionData.duration;
            perSecond = actionData.incrementTimer;
            increaseAmount = actionData.increase;
            decreaseAmount = actionData.decrease;
            this.getBlackboardInstance = getBlackboardInstance;

            timer = new CountdownTimer(duration);
            incrementTimer = new CountdownTimer(perSecond);

            timer.OnTimerStart += () => Complete = false;
            timer.OnTimerStop += () => Complete = true;
        }

        public bool CanPerform => true;
        public bool InProgress { get; set; }
        public bool Complete { get; private set; }

        public void Start()
        {
            SetupTimers();
            timer.Start();
            InProgress = true;
        }

        public void Update(float deltaTime)
        {
            InProgress = true;
            timer.Tick(deltaTime);
            incrementTimer.Tick(deltaTime);
        }

        public void Stop()
        {
            InProgress = false;
        }

        public IActionStrategy Clone()
        {
            return new ConsumeStrategy(actionData, getBlackboardInstance);
        }

        private void SetupTimers()
        {
            incrementTimer.OnTimerStop += () =>
            {
                UpdateStats();
                incrementTimer.Start();
            };
            incrementTimer.Start();
        }

        private void UpdateStats()
        {
            try
            {
                var instance = getBlackboardInstance();
                if (increaseAmount > 0) instance?.Increase(increaseAmount);
                if (decreaseAmount > 0) instance?.Decrease(decreaseAmount);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }
    }
}