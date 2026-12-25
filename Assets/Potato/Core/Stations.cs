using System;

namespace Potato
{
    // The line grows one machine at a time. Whatever comes off the last machine is already
    // worth selling, and every machine added behind it makes the same potato worth more.
    public sealed partial class Farm
    {
        public int steps;                              // Machines standing at the belt, counted from the washer.
        public int outStage=(int)Stage.Packed;         // What lies in front of the store at the end of the belt.
        public int goodsSold;                          // Processed potatoes sold before they became packets.
        public double played;                          // Seconds spent on this farm and on those before it.

        public bool FullLine => steps==Machines;
        // What the line gives today.
        public Stage Made => (Stage)steps;
        // A row that has passed the place of its next machine was made before that machine came.
        public bool Rides(Row row) => (int)row.stage>=steps || row.at>Gate((int)row.stage)+.01f;

        // How many machines must stand before a purchase has any use.
        public static int StepNeeded(int id)
        {
            if(id>=0 && id<Machines) return id+1;
            switch(id)
            {
                case Starch: return 2;
                case Slices: return (int)Stage.Sliced;
                case Thermostat: return 4;
                case Premium: case Pallet: case Kiosk: case Cargo: case Fame: return Machines;
                case Triple: case Intake: case Courier: case Width: case Depot: case Guard:
                case Bartek: case Kasia: return 1;   // The store keeper and the belt operator
                default: return 0;
            }
        }
        public static int LevelStep(int i) => i==Orders?Machines:i==Brand || i==Tuning || i==Grid?1:0;
        public const int SaltStep=5;

        bool StationsValid()
        {
            if(steps<0 || steps>Machines || workshop!=(steps>0) || goodsSold<0 || !(played>=0) || double.IsInfinity(played)) return false;
            for(int i=0;i<EquipmentCount;i++) if(owns[i] && steps<StepNeeded(i)) return false;
            for(int i=0;i<LevelCount;i++) if(levels[i]>0 && steps<LevelStep(i)) return false;
            if(steps<SaltStep && (flavor!=0 || Array.FindLastIndex(recipes,on => on)>0)) return false;
            return (FullLine || sold==0) && (workshop || OnLine==0 && goodsSold==0) &&
                outStage>=0 && outStage<=Machines && (outCount==0 || outStage<=steps);
        }

        // The buying station pays for every kind of goods. Packets have a price of their own,
        // because fashion, orders and contracts apply to them alone.
        public double GoodsPrice(Rules rules,Stage stage,int quality,int kind=0)
        {
            if(stage==Stage.Packed) return PackPrice(rules,quality,kind);
            if(stage==Stage.Raw) return RawPrice(rules,quality);
            double price=rules.products[(int)stage].price*(quality>=95?1.25:quality>=80?1.1:quality>=60?1:.7);
            return (price+rules.flavors[kind].price)*PriceFactor*(kind>0 && kind==Trend?1.5:1);
        }
        public double MadePrice(Rules rules,int quality) => GoodsPrice(rules,Made,quality,flavor);

        // Every lot that has been through a machine loses its separate potatoes.
        void SettleLots()
        {
            void Settle(ref Batch b)
            {
                if(b.stage==Stage.Raw) return;
                b.items=null;
                b.done=0;
            }
            Settle(ref hand); Settle(ref workerLoad);
            for(int i=0;i<(bins?.Length??0);i++) Settle(ref bins[i]);
            for(int i=0;i<(transferQueue?.Length??0);i++) Settle(ref transferQueue[i]);
            grip.stage=Stage.Raw;
            if(loose!=null) foreach(var p in loose) if(p!=null) p.item.stage=Stage.Raw;
        }
    }

    public sealed partial class Business
    {
        // The price of the next machine at the belt, or zero when all of them stand.
        public int StationCost => f.FullLine?0:rules.recipes[f.steps].cost;
        public bool BuildStation()
        {
            if(f.FullLine || f.cash<StationCost) return false;
            Invest(StationCost);
            f.steps++;
            // The first machine needs potatoes, so Maja starts to bring them straight to the hopper.
            if(!f.workshop) f.workerToCellar=f.autoIntake || f.owns[Farm.Lane];
            f.workshop=true;
            f.Bundle();
            return true;
        }
        // How much more one potato brings once the next machine stands, costs included.
        public double StationGain
        {
            get
            {
                if(f.FullLine) return 0;
                double before=f.steps==0?f.RawPrice(rules,95):f.MadePrice(rules,95);
                return f.GoodsPrice(rules,(Stage)(f.steps+1),95,f.flavor)-before-MaterialCost(f.steps);
            }
        }
    }
}
