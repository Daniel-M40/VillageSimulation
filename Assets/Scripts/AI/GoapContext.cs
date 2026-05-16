using System.Collections.Generic;
using AI.Sensors;
using Assets.Scripts.Interfaces;

namespace AI
{
    public class GoapContext
    {
        private readonly Dictionary<string, object> contextData = new();

        public GoapContext(GoapAgent agent)
        {
            Agent = agent;
            Movement = agent.GetComponent<IMovementComponent>();
            smartObjectSensor = agent.transform.Find("Sensor").GetComponent<SmartObjectSensorAI>();
            agentSensor = agent.transform.Find("AgentSensor").GetComponent<AgentSensorAI>();

            //set instance id on the agent sensor
            agentSensor.InstanceID = Agent.GetInstanceID();
        }

        public GoapAgent Agent { get; }
        public IMovementComponent Movement { get; }
        public SmartObjectSensorAI smartObjectSensor { get; }
        public AgentSensorAI agentSensor { get; }

        public T GetData<T>(string key)
        {
            return contextData.TryGetValue(key, out var value) ? (T)value : default;
        }

        public void SetData(string key, object value)
        {
            contextData[key] = value;
        }

        public bool HasData(string key)
        {
            return contextData.ContainsKey(key);
        }
    }
}