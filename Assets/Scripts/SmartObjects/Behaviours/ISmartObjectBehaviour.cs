using AI;

namespace SmartObjects.Behaviours
{
    /// <summary>
    /// Component interface for composable smart object behaviours.
    /// Add MonoBehaviour implementations of this to any GameObject alongside
    /// BaseSmartObject to define how it responds to GOAP action callbacks.
    /// </summary>
    public interface ISmartObjectBehaviour
    {
        /// <summary>Gates whether this behaviour handles the given action name.</summary>
        bool CanHandle(string actionName);

        /// <summary>
        /// Gates whether agents can reserve this object.
        /// Return false to block reservation (e.g. a tree that is not yet fully grown).
        /// BaseSmartObject.IsReservable() returns false if ANY behaviour returns false here.
        /// </summary>
        bool CanReserve();

        void OnActionStart(string actionName, GoapAgent agent, BaseSmartObject owner);
        void OnActionComplete(string actionName, GoapAgent agent, BaseSmartObject owner);
    }
}
