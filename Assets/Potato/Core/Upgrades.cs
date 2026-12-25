using System;

namespace Potato
{
    public sealed partial class Farm
    {
        // IDs are append-only. The first nine belong to the original catalog.
        public const int Planter=9, Feeder=10, Silo=11, Rake=13,
            Triple=14, Intake=15, Courier=17, EquipmentCount=61;
        public const int FirstModule=18;
        // Purchases withdrawn in 0.1.9 and their last prices, refunded once on migration.
        // Fields are now sold bed by bed, so their entries only mark the ID as taken.
        static readonly int[,] retired={{OldField2,0},{OldSilo3,0},{16,310},{19,38},{20,175},{21,46},{22,225},{23,155},
            {26,42},{27,295},{28,85},{29,55},{30,65},{31,110},{32,85},{33,155},{34,120},{35,95},{OldField3,0},{OldField4,0},
            {38,165},{39,150},{40,235},{41,245},{43,255},{45,105},{49,52},{50,82},{51,60},{53,78}};
        static int RetiredRow(int id)
        {
            for(int i=0;i<retired.GetLength(0);i++) if(retired[i,0]==id) return i;
            return -1;
        }
        public static bool Retired(int id) => RetiredRow(id)>=0;

        // Levels bought on top of the first purchase. The first one always counts as level 1.
        public int[] extra=new int[EquipmentCount];
        public int Rank(int id) => owns[id]?1+extra[id]:0;
        public float LevelRate(int id) => 1+.2f*extra[id];
        bool ExtraValid()
        {
            if(extra?.Length!=EquipmentCount) return false;
            for(int i=0;i<EquipmentCount;i++)
                if(extra[i]<0 || extra[i]>100 || extra[i]>0 && !owns[i] || owns[i] && Retired(i)) return false;
            return true;
        }
        static int RefundFor(int id) => retired[RetiredRow(id),1];
        // A new game starts without purchases. Modules activate on purchase and can
        // be suspended without discarding timers, inventory or previous upgrades.
        public bool[] disabled=new bool[EquipmentCount];
        public bool Active(int id) => id>=0 && id<EquipmentCount && owns[id] && !disabled[id];
        public bool autoIntake, autoCourier, workerToCellar=true;
        public float intakeTimer, courierTimer;
        public int energyRemainder, powerBill;
        public int StrokeSize => 1+Rank(Triple);
        public float BeltTime => 1.15f/(1+.1f*levels[Tuning]);

        bool EquipmentValid() =>
            energyRemainder>=0 && MissionsValid() && GrowthValid() && WorkshopValid() && energyRemainder<UnitsPerZloty && powerBill>=0 &&
            ExtraValid() && (!autoIntake || owns[Intake]) &&
            (!autoCourier || owns[Courier]) && (!autoPack || owns[5]) &&
            intakeTimer>=0 && intakeTimer<3600 && courierTimer>=0 && courierTimer<3600 &&
            disabled?.Length==EquipmentCount && (!basketRaised || (!owns[3] && !slots[3].batch.Empty &&
                slots[3].batch.stage==Stage.Sliced && slots[3].elapsed==Perfect)) &&
            FieldMachinesValid() && AgricultureValid() && TradeValid() &&
            PestsValid() && ContractsValid() && PeelsValid();
    }

    public sealed partial class Business
    {
        public string MissingRequirement(int id)
        {
            if(id<0 || id>=Farm.EquipmentCount) return "Brak pozycji";
            if(Farm.Retired(id)) return "Wycofane";
            if(!f.workshop && Farm.NeedsWorkshop(id)) return "Chipsownia";
            switch(id)
            {
                case Farm.Intake: if(!f.owns[0] && !f.owns[1]) return "Myjka lub obieraczka"; break;
                case Farm.Squad: case Farm.Station: if(!f.owns[Farm.Drone]) return "Dron zbieracz"; break;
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
            if(id<0 || id>=Farm.EquipmentCount || !f.owns[id] || Maxed(id) || f.cash<PriceOf(id)) return false;
            Invest(PriceOf(id));
            f.extra[id]++;
            return true;
        }

        public bool CanLinkDocks => (f.owns[5] && !f.autoPack) ||
            (f.owns[Farm.Intake] && !f.autoIntake);

        // A single action for material flow. Do not start paid work or sales here.
        public bool LinkDocks()
        {
            if(!CanLinkDocks) return false;
            if(f.owns[5]) f.autoPack=true;
            if(f.owns[Farm.Intake]) f.autoIntake=true;
            return true;
        }

        public bool ToggleDevice(int id)
        {
            if(id<0 || id>=Farm.EquipmentCount || !f.owns[id]) return false;
            if(id>=Farm.FirstModule)
            {
                f.disabled[id]=!f.disabled[id];
                return true;
            }
            switch(id)
            {
                case Farm.Planter: f.autoPlant=!f.autoPlant; break;
                case Farm.Feeder: f.autoFeed=!f.autoFeed; break;
                case Farm.Intake: f.autoIntake=!f.autoIntake; break;
                case Farm.Courier: f.autoCourier=!f.autoCourier; break;
                case Farm.Worker: if(!f.owns[0]) return false; f.workerToCellar=!f.workerToCellar; break;
                case 5: return ToggleDock(0);
                default: return false;
            }
            return true;
        }

        // A belt entering the peeler has priority over loose washed stock.
        public int TickIntake(float dt)
        {
            if(!(dt>0) || !f.autoIntake || !f.owns[Farm.Intake]) return -1;
            f.intakeTimer=Math.Max(0,f.intakeTimer-dt);
            if(f.intakeTimer>0) return -1;
            for(int lane=0;lane<2;lane++)
            {
                if(FeedCellar(lane)<=0) continue;
                f.intakeTimer=rules.machines[Farm.Intake].seconds;
                return lane;
            }
            return -1;
        }

        // Start a collection window with the first package. Manual pickup cancels it.
        public int TickCourier(float dt,Action beforePickup=null)
        {
            if(!(dt>0) || !f.autoCourier || !f.owns[Farm.Courier]) return 0;
            if(DispatchQuote(out _)==0) { f.courierTimer=0; return 0; }
            f.courierTimer+=dt;
            if(f.courierTimer<CourierInterval) return 0;
            beforePickup?.Invoke();
            int money=Dispatch();
            unattended+=money;
            return money;
        }

        // Elapsed is work at base speed, so a saved partial cycle keeps its progress.
        public float CycleRate(int i)
        {
            int extra=Math.Max(0,(f.slots[i].batch.count-1)/5);
            return f.MachineRate(i)/(1+.20f*extra);
        }
        public float SecondsLeft(int i) => Math.Max(0,rules.machines[i].seconds-f.slots[i].elapsed)/CycleRate(i);
    }
}
