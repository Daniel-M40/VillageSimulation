using System;
using System.Collections.Generic;
using System.Linq;
using Event.Data;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Event
{
    public class WorldEventSpawner : MonoBehaviour
    {
        [SerializeField] private EventDatabase database;
        [SerializeField] private Vector2 spawnInterval = new(120f, 300f);
    
        private CountdownTimer _timer;
    
        private void Start()
        {
            database?.Initialise();
            ResetTimer();
        }
    
        private void Update()
        {
            _timer.Tick(Time.deltaTime);
        }
    
        private void ResetTimer()
        {
            float interval = Random.Range(spawnInterval.x, spawnInterval.y);
            _timer = new CountdownTimer(interval);
            _timer.OnTimerStop += FireWorldEvent;
            _timer.Start();
        }
    
        private void FireWorldEvent()
        {
            var template = database.GetRandomWeighted(EEventType.World);
        
            var builder = new EventBuilder()
                .Template(template.templateId)
                .With("season", "Summer");
        
            EventManager.Instance?.Fire(builder);
            ResetTimer();
        }
    }
}