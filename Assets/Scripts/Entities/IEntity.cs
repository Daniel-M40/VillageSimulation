using Enum;
using UnityEngine;

namespace Entities
{
    /// <summary>
    ///     Core interface for ANY autonomous entity in the game
    ///     Villagers, animals, enemies, hostile NPCs all implement this
    /// </summary>
    public interface IEntity
    {
        int EntityId { get; }
        EEntityType Type { get; }
        public GameObject GameObject { get; }
        Transform Transform { get; }
        bool IsAlive { get; }
    }
}