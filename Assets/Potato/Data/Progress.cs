using UnityEngine;

namespace Potato
{
    [CreateAssetMenu(menuName = "Potato Empire/Progress")]
    public sealed class Progress : ScriptableObject
    {
        public int land = 10;
        public float landGrowth = 1.36f;
        public Level[] levels;
        public Flavor[] flavors;
    }
}
