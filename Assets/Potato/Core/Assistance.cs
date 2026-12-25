using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int Boots=48, Thermostat=52;
        public bool basketRaised; // Read only by the legacy save migration.
        public float WalkRate => 1+.1f*Rank(Boots);
        public float PickupReach => 3.35f+.45f*Rank(Rake);
    }
}
