using UnityEngine;

namespace Potato
{
    public enum Kind { Plot, Station, Shop, Sale, Stock, Bucket, Potato, Cellar, Gate, Land, Board, Peels }
    public sealed class Target : MonoBehaviour
    {
        public Kind kind;
        public int index;
    }
}
