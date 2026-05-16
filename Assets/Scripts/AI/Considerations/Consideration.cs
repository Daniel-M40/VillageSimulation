using UnityEngine;

namespace AI.Considerations
{
    public abstract class Consideration : ScriptableObject
    {
        public abstract float Evaluate(GoapContext context);
    }
}