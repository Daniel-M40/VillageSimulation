using System;

namespace Enum
{
    [Serializable]
    [Flags]
    public enum EAgentRole
    {
        None = 0,
        Villager = 1 << 0,
        Animal = 1 << 1,
        Enemy = 1 << 2,
        Lumberjack = 1 << 3
    }
}