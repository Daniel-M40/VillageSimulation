namespace SmartObjects.Behaviours
{
    /// <summary>
    /// Optional gate for DepletableResourceBehaviour.
    /// Any component on the same GameObject that implements this interface
    /// can block depletion (e.g. GrowthCycleBehaviour blocks chopping until fully grown).
    /// </summary>
    public interface IDepletionCondition
    {
        bool CanDeplete();
    }
}
