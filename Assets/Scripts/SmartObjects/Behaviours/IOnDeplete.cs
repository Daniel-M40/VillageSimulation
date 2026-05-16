namespace SmartObjects.Behaviours
{
    /// <summary>
    /// Allows a component to intercept resource exhaustion.
    /// If present on the owner's GameObject, DepletableResourceBehaviour calls
    /// OnDeplete() instead of Destroy(). The implementor is responsible for
    /// cleaning up the GameObject (e.g. via BaseEntity.Die()).
    /// </summary>
    public interface IOnDeplete
    {
        void OnDeplete(string cause);
    }
}
