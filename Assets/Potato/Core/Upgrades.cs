using System;

namespace Potato
{
    public sealed partial class Farm
    {
        // IDs are append-only. The first nine belong to the original catalog.
        public const int Silo=11, Rake=13,
            Triple=14, Intake=15, Courier=17, EquipmentCount=80;
        public const int FirstModule=18;
        // Purchases withdrawn in 0.1.9 and their last prices, refunded once on migration.
        // Fields are now sold bed by bed, so their entries only mark the ID as taken.
        static readonly int[,] retired={{OldField2,0},{OldSilo3,0},{OldFeeder,0},{OldDigger,0},{OldRain,0},{OldStation,0},{OldRack,0},{16,310},{19,38},{20,175},{21,46},{22,225},{23,155},
            {26,42},{27,295},{28,85},{29,55},{30,65},{31,110},{32,85},{33,155},{34,120},{35,95},{OldField3,0},{OldField4,0},
            {38,165},{39,150},{40,235},{41,245},{43,255},{45,105},{OldKiosk,16000},{49,52},{50,82},{51,60},{OldThermostat,400},{53,78},{OldStarch,6600},{OldWidth,380}};
        // Withdrawn in 0.12.0, because nobody could see what they gave.
        const int OldKiosk=47, OldThermostat=52, OldStarch=60, OldWidth=61;
        static int RetiredRow(int id)
        {
            for(int i=0;i<retired.GetLength(0);i++) if(retired[i,0]==id) return i;
            return -1;
        }
        public static bool Retired(int id) => RetiredRow(id)>=0;

        // Levels bought on top of the first purchase. The first one always counts as level 1.
        public int[] extra=new int[EquipmentCount];
        public int Rank(int id) => owns[id]?1+extra[id]:0;
        // The cheap first motor is slow. Every other device starts at its full base speed.
        public const float FirstMotor=.4f;
        public static float RateAt(int id,int rank) => id<Machines?MotorAt(rank):1+.2f*(rank-1);
        public float LevelRate(int id) => RateAt(id,1+extra[id]);
        bool ExtraValid()
        {
            if(extra?.Length!=EquipmentCount) return false;
            for(int i=0;i<EquipmentCount;i++)
                if(extra[i]<0 || extra[i]>100 || extra[i]>0 && !owns[i] || owns[i] && Retired(i)) return false;
            return true;
        }
        static int RefundFor(int id) => retired[RetiredRow(id),1];
        // A new game starts without purchases. People can be given a break, machines always work.
        public bool[] disabled=new bool[EquipmentCount];
        public bool Active(int id) => id>=0 && id<EquipmentCount && owns[id] && !disabled[id];
        public float intakeTimer, courierTimer;
        public int energyRemainder, powerBill;

        bool EquipmentValid() =>
            energyRemainder>=0 && MissionsValid() && GrowthValid() && StationsValid() && energyRemainder<UnitsPerZloty && powerBill>=0 &&
            ExtraValid() &&
            intakeTimer>=0 && intakeTimer<3600 && courierTimer>=0 && courierTimer<3600 &&
            disabled?.Length==EquipmentCount && !basketRaised && LineValid() &&
            DronesValid() && TradeValid() &&
            VacuumValid() && ZealValid() && ChancesValid() && BoostsValid() && LaneValid() && ChronicleValid() && ContractsValid() && PeelsValid() && DriverValid() && StaffValid();
    }

    public sealed partial class Business
    {
        public string MissingRequirement(int id)
        {
            if(id<0 || id>=Farm.EquipmentCount) return "Brak pozycji";
            if(Farm.Retired(id)) return "Wycofane";
            if(Farm.Bundled(id)) return "W zestawie";
            int need=Farm.StepNeeded(id);
            if(f.steps<need) return need==1?"Garaż":rules.recipes[need-1].station;
            switch(id)
            {
                case Farm.Tools: case Farm.Bell: if(!f.HasFarmers) return "Rolnik"; break;
                // A second belt comes with motors, so the first one has to run by itself too.
                case Farm.Belts: for(int i=0;i<Farm.Machines;i++) if(!f.owns[i]) return Words.L("Silnik: ")+Words.L(rules.recipes[i].station); break;
                // Another field on the belt makes sense only when there is one.
                case Farm.Lane: if(f.owns[id] && !Maxed(id) && f.Linked>=f.Fields) return Words.L("Pole ")+(f.Linked+1); break;
            }
            return "";
        }

        public bool Maxed(int id) => f.Rank(id)>=rules.machines[id].max;
        // The price of the first purchase or of the next level.
        public int PriceOf(int id) => PriceAt(id,f.Rank(id));
        internal int PriceAt(int id,int rank)
        {
            var d=rules.machines[id];
            return (int)Math.Min(Farm.MaxCash,Math.Round(d.cost*Math.Pow(d.growth,rank)));
        }
        public bool Improve(int id)
        {
            if(id<0 || id>=Farm.EquipmentCount || !f.owns[id] || Maxed(id) || MissingRequirement(id)!="" || f.cash<PriceOf(id)) return false;
            Invest(PriceOf(id));
            f.extra[id]++;
            f.Bundle();
            return true;
        }

        // Sends somebody on a break or back to work.
        public bool ToggleBreak(int id)
        {
            if(id!=Farm.Driver && !Farm.IsHire(id) || !f.owns[id]) return false;
            f.disabled[id]=!f.disabled[id];
            return true;
        }

        // Potatoes from the store by the field go up the elevator and into the hopper.
        // Returns how many have moved.
        public int TickIntake(float dt)
        {
            if(!(dt>0) || !f.Active(Farm.Intake)) return 0;
            f.intakeTimer=Math.Max(0,f.intakeTimer-dt);
            if(f.intakeTimer>0 || f.rawStock.Empty) return 0;
            int count=Math.Min(f.rawStock.count,Math.Min(f.HopperFree,f.HopperLimit/2));
            // Wait for a worthwhile load instead of sending one potato at a time.
            if(count<Math.Min(f.rawStock.count,f.RowSize)) return 0;
            ToHopper(ref f.rawStock,count);
            f.intakeTimer=IntakeSeconds(f.Rank(Farm.Intake));
            return count;
        }

        public float IntakeSeconds(int rank) => rules.machines[Farm.Intake].seconds/Farm.RateAt(Farm.Intake,rank);

        // Start a collection window with the first package. Manual pickup cancels it.
        public int TickCourier(float dt,Action beforePickup=null)
        {
            if(!(dt>0) || !f.Active(Farm.Courier)) return 0;
            if(DispatchQuote(out _)==0) { f.courierTimer=0; return 0; }
            f.courierTimer+=dt;
            if(f.courierTimer<CourierInterval) return 0;
            beforePickup?.Invoke();
            int money=Dispatch();
            unattended+=money;
            return money;
        }

    }
}
