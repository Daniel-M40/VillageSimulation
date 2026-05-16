using System.Collections.Generic;
using UnityEngine;

namespace Utilities
{
    public static class MathUtil
    {
        public static void Shuffle<T>(List<T> list)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}