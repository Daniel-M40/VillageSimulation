using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AI;
using AI.Data;
using AI.Sensors;
using UnityEngine;

public class BeliefFactory
{
    public static bool AuditEnabled;

    private readonly GoapAgent agent;
    private readonly Dictionary<StringKey, AgentBelief> beliefs;

    public BeliefFactory(GoapAgent agent, Dictionary<StringKey, AgentBelief> beliefs)
    {
        this.agent = agent;
        this.beliefs = beliefs;
    }

    public void AddBelief(StringKey key, Func<bool> condition, [CallerMemberName] string caller = "")
    {
        if (beliefs.ContainsKey(key))
        {
            if (AuditEnabled)
                Debug.LogWarning($"[BeliefAudit] Duplicate key registration: {key.name} (from {caller}) on {agent.name}");
            return;
        }

        if (AuditEnabled)
            Debug.Log($"[BeliefAudit] Registered: {key.name} (from {caller}) on {agent.name}");

        beliefs.Add(key, new AgentBelief.Builder(key)
            .WithCondition(condition)
            .Build());
    }

    public void AddSensorBelief(StringKey key, Sensor sensor, [CallerMemberName] string caller = "")
    {
        if (beliefs.ContainsKey(key))
        {
            if (AuditEnabled)
                Debug.LogWarning($"[BeliefAudit] Duplicate key registration: {key.name} (from {caller}) on {agent.name}");
            return;
        }

        if (AuditEnabled)
            Debug.Log($"[BeliefAudit] Registered sensor belief: {key.name} (from {caller}) on {agent.name}");

        beliefs.Add(key, new AgentBelief.Builder(key)
            .WithCondition(() => sensor.IsTargetInRange)
            .WithLocation(() => sensor.TargetPosition)
            .Build());
    }

    public void AddLocationBelief(StringKey key, float distance, Transform locationCondition,
        [CallerMemberName] string caller = "")
    {
        AddLocationBelief(key, distance, locationCondition.position, caller);
    }

    public void AddLocationBelief(StringKey key, float distance, Vector3 locationCondition,
        [CallerMemberName] string caller = "")
    {
        if (beliefs.ContainsKey(key))
        {
            if (AuditEnabled)
                Debug.LogWarning($"[BeliefAudit] Duplicate key registration: {key.name} (from {caller}) on {agent.name}");
            return;
        }

        if (AuditEnabled)
            Debug.Log($"[BeliefAudit] Registered location belief: {key.name} (from {caller}) on {agent.name}");

        beliefs.Add(key, new AgentBelief.Builder(key)
            .WithCondition(() => InRangeOf(locationCondition, distance))
            .WithLocation(() => locationCondition)
            .Build());
    }

    /// <summary>
    /// Logs a summary of the agent's registered beliefs, actions, and goals.
    /// Call after all setup is complete.
    /// </summary>
    public void LogInitSummary(string agentName, int beliefCount, int actionCount, int goalCount)
    {
        if (!AuditEnabled) return;
        Debug.Log($"[BeliefAudit] Agent '{agentName}' initialised with {beliefCount} beliefs, {actionCount} actions, {goalCount} goals.");
    }

    private bool InRangeOf(Vector3 pos, float range)
    {
        return Vector3.Distance(agent.transform.position, pos) < range;
    }
}

public class AgentBelief
{
    private Func<bool> condition = () => false;
    private Func<Vector3> observedLocation = () => Vector3.zero;

    private AgentBelief(StringKey name)
    {
        Name = name;
    }

    public StringKey Name { get; }

    public Vector3 Location => observedLocation();

    public bool Evaluate()
    {
        return condition();
    }

    public class Builder
    {
        private readonly AgentBelief belief;

        public Builder(StringKey name)
        {
            belief = new AgentBelief(name);
        }

        public Builder WithCondition(Func<bool> condition)
        {
            belief.condition = condition;
            return this;
        }

        public Builder WithLocation(Func<Vector3> observedLocation)
        {
            belief.observedLocation = observedLocation;
            return this;
        }

        public AgentBelief Build()
        {
            return belief;
        }
    }
}