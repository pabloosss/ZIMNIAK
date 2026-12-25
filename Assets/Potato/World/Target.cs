using UnityEngine;

namespace Potato
{
    public enum Kind { Plot, Station, Shop, Sale, Potato, Cellar, Gate, Land, Board, Peels, Hopper, Outbox, Prize, Truck, Basket, Keepsake, Vault, Bell }
    public sealed class Target : MonoBehaviour
    {
        public Kind kind;
        public int index;
    }
}
