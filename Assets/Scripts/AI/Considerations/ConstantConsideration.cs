using UnityEngine;

namespace AI.Considerations
{
    [CreateAssetMenu(menuName = "UtilityAI/Considerations/Constant")]
    public class ConstantConsideration : Consideration
    {
        public float value;

        public ConstantConsideration()
        {
        }

        public ConstantConsideration(float value)
        {
            this.value = value;
        }

        public override float Evaluate(GoapContext context)
        {
            return value;
        }
    }
}