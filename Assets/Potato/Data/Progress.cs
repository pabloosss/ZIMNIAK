using UnityEngine;

namespace Potato
{
    [CreateAssetMenu(menuName = "Potato Empire/Progress")]
    public sealed class Progress : ScriptableObject
    {
        public Level[] levels;
        public Flavor[] flavors;
    }
}
