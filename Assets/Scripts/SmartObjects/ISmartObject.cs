using System;
using AI;
using AI.Data;
using UnityEngine;

namespace SmartObjects
{
    public interface ISmartObject
    {
        Guid InstanceId { get; }
        string ObjectName { get; }
        StringKey ObjectType { get; }
        Transform Transform { get; }

        void OnActionStart(string actionName, GoapAgent agent);
        void OnActionComplete(string actionName, GoapAgent agent);
    }
}