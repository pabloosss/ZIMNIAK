namespace Potato
{
    public sealed partial class Farm
    {
        // Each level adds a fifth of the base speed. Tuning scales the whole line.
        public float MachineRate(int i) =>
            (LevelRate(i)+(i==3 && Active(Thermostat)?.2f:0))*(1+.1f*levels[Tuning]);
    }

    public sealed partial class Business
    {
        static int Portions(Batch b) => (b.count+4)/5;

        // Oil and seasoning go by the started five. Every packet needs its own film.
        int SupplyCost(Batch b)
        {
            int units=Portions(b);
            switch(b.stage)
            {
                case Stage.Sliced: return 2*units;
                case Stage.Fried: return units*(1+rules.flavors[f.flavor].spice);
                case Stage.Salted: return b.count;
                default: return 0;
            }
        }

        bool CanUnload(int i) => f.owns[i] && f.slots[i].Ready(i) &&
            f.slots[i].batch.done==0 && f.slots[i].belt==0;

        // A lot started by hand continues from the same point in the machine.
        void LoadStation(int i,ref Batch source)
        {
            Slot slot=f.slots[i];
            Transfer(ref source,ref slot.batch);
            slot.belt=0;
            slot.elapsed=slot.batch.done==0?0:rules.machines[i].seconds*slot.batch.done/slot.batch.count;
        }
    }
}
