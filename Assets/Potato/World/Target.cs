using UnityEngine;

namespace Potato
{
    public enum Kind { Plot, Station, Sale, Potato, Cellar, Gate, Land, Board, Hopper, Outbox, Prize, Truck, Basket, Keepsake, Vault, Bell, Hall }
    public sealed class Target : MonoBehaviour
    {
        public Kind kind;
        public int index;
    }
}
