using UnityEngine;

namespace Potato
{
    [CreateAssetMenu(menuName = "Potato Empire/Progress")]
    public sealed class Progress : ScriptableObject
    {
        public int workshop = 150;
        public Level[] levels;
        public Flavor[] flavors;
    }
}
