namespace Enum
{
    public enum ECurvePreset
    {
        Linear,
        InverseLinear,
        Hunger,
        Health,
        Mood,
        Fatigue,
        Exponential,
        Logarithmic,
        
        // ───────── Time of Day ─────────
        TimeAny,         // Works any time, weak preference
        TimeDayActive,   // Strong daytime preference
        TimeNightActive, // Strong night-time preference
        TimeDayBias,     // Day preferred, but flexible
        TimeNightBias,   // Night preferred, but flexible
        
        Custom
    }
}