using System;
using System.Collections.Generic;
using System.Linq;
using AI;
using Level.World;
using SmartObjects;
using UnityEngine;

namespace Level
{
    public class Reservation
    {
        public Reservation(BaseSmartObject smartObject, GoapAgent agent)
        {
            Id = Guid.NewGuid();
            SmartObject = smartObject;
            ReservedBy = agent;
            ObjectType = smartObject.ObjectType.name;
        }

        public Guid Id { get; }
        public BaseSmartObject SmartObject { get; }
        public GoapAgent ReservedBy { get; }
        public string ObjectType { get; }
    }

    public class ReservationManager : MonoBehaviour
    {
        private readonly Dictionary<Guid, Reservation> activeReservations = new();
        private readonly HashSet<Guid> reservedObjectIds = new();
        public static ReservationManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        ///     Get all objects of a type that aren't currently reserved
        /// </summary>
        public List<BaseSmartObject> GetAvailableObjects(string objectType)
        {
            var allObjects = GoapWorldRegistry.Instance.GetObjectsByType(objectType);
            return allObjects.Where(obj => !reservedObjectIds.Contains(obj.InstanceId)).ToList();
        }

        /// <summary>
        ///     Reserve a specific smart object
        /// </summary>
        public Reservation Reserve(BaseSmartObject smartObject, GoapAgent agent)
        {
            if (reservedObjectIds.Contains(smartObject.InstanceId))
            {
                Debug.LogWarning(
                    $"[Reservation] {smartObject.ObjectName} already reserved by {activeReservations.Values.First(r => r.SmartObject.InstanceId == smartObject.InstanceId).ReservedBy.name}");
                return null;
            }

            var reservation = new Reservation(smartObject, agent);
            activeReservations[reservation.Id] = reservation;
            reservedObjectIds.Add(smartObject.InstanceId);

            smartObject.OnSmartObjectDestroyed += Release;

            return reservation;
        }

        /// <summary>
        ///     Smart object has been destroyed, release it
        /// </summary>
        /// <param name="smartObject"></param>
        private void Release(BaseSmartObject smartObject)
        {
            Release(smartObject.InstanceId);
            smartObject.OnSmartObjectDestroyed -= Release;
        }

        /// <summary>
        ///     Release a reservation by ID
        /// </summary>
        public void Release(Guid reservationId)
        {
            if (activeReservations.TryGetValue(reservationId, out var reservation))
            {
                reservedObjectIds.Remove(reservation.SmartObject.InstanceId);
                activeReservations.Remove(reservationId);
            }
        }

        /// <summary>
        ///     Check if a reservation is still valid
        /// </summary>
        public bool IsValid(Guid reservationId)
        {
            return activeReservations.ContainsKey(reservationId);
        }

        /// <summary>
        ///     Get the smart object for a reservation
        /// </summary>
        public BaseSmartObject GetReservedObject(Guid reservationId)
        {
            return activeReservations.TryGetValue(reservationId, out var reservation)
                ? reservation.SmartObject
                : null;
        }

        /// <summary>
        ///     Release all reservations for an agent (cleanup on agent destroy)
        /// </summary>
        public void ReleaseAllForAgent(GoapAgent agent)
        {
            var toRemove = activeReservations.Values
                .Where(r => r.ReservedBy == agent)
                .Select(r => r.Id)
                .ToList();

            foreach (var id in toRemove) Release(id);
        }

        public Reservation TryReserveClosest(string objectType, Vector3 position, GoapAgent agent)
        {
            var available = GetAvailableObjects(objectType);
            if (available.Count == 0) return null;

            var closest = available
                .Where(x => x.IsReservable())
                .OrderBy(obj => Vector3.Distance(obj.Transform.position, position))
                .First();

            return Reserve(closest, agent);
        }
    }
}