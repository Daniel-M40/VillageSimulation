using System;
using System.Collections.Generic;

namespace UI_Toolkit.MainGame
{
    /// <summary>
    ///     Manages scheduled updates with individual timers
    /// </summary>
    public class UpdateScheduler : IDisposable
    {
        private readonly Dictionary<string, ScheduledUpdate> _updates = new();

        public void Dispose()
        {
            foreach (var update in _updates.Values) update.Dispose();
            _updates.Clear();
        }

        public void Schedule(string id, float interval, Action callback)
        {
            if (_updates.ContainsKey(id)) _updates[id].Dispose();

            var update = new ScheduledUpdate(interval, callback);
            _updates[id] = update;
            update.Start();
        }

        public void Tick(float deltaTime)
        {
            foreach (var update in _updates.Values) update.Tick(deltaTime);
        }

        private class ScheduledUpdate : IDisposable
        {
            private readonly Action _callback;
            private readonly float _interval;
            private CountdownTimer _timer;

            public ScheduledUpdate(float interval, Action callback)
            {
                _interval = interval;
                _callback = callback;
            }

            public void Dispose()
            {
                if (_timer != null) _timer.OnTimerStop -= OnTimerComplete;
            }

            public void Start()
            {
                _timer = new CountdownTimer(_interval);
                _timer.OnTimerStop += OnTimerComplete;
                _timer.Start();
            }

            public void Tick(float deltaTime)
            {
                _timer?.Tick(deltaTime);
            }

            private void OnTimerComplete()
            {
                _callback?.Invoke();
                _timer.Start();
            }
        }
    }
}