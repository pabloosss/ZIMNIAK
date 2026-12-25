using System;

namespace Potato
{
    public sealed partial class Farm
    {
        // IDs are append-only. The first nine belong to the original catalog.
        public const int Planter=9, Feeder=10, SiloII=11, SiloIII=12, Rake=13,
            Triple=14, Intake=15, Drive=16, Courier=17, EquipmentCount=54;
        public const int FirstModule=18;
        // A new game starts without purchases. Modules activate on purchase and can
        // be suspended without discarding timers, inventory or previous upgrades.
        public bool[] disabled=new bool[EquipmentCount];
        public bool Active(int id) => id>=0 && id<EquipmentCount && owns[id] && !disabled[id];
        public bool autoIntake, autoCourier, workerToCellar=true;
        public float intakeTimer, courierTimer;
        public int energyRemainder, powerBill;
        public int StrokeSize => owns[Triple]?3:1;
        public float Power => owns[Drive]?1.25f:1;
        public float BeltTime => (owns[Drive]?.92f:1.15f)/(1+.1f*levels[Tuning]);

        bool EquipmentValid() =>
            energyRemainder>=0 && GrowthValid() && WorkshopValid() && energyRemainder<UnitsPerZloty && powerBill>=0 &&
            (!owns[SiloIII] || owns[SiloII]) && (!autoIntake || owns[Intake]) &&
            (!autoCourier || owns[Courier]) && (!autoPack || owns[5]) &&
            intakeTimer>=0 && intakeTimer<3600 && courierTimer>=0 && courierTimer<3600 &&
            disabled?.Length==EquipmentCount && (!basketRaised || (!owns[3] && !slots[3].batch.Empty &&
                slots[3].batch.stage==Stage.Sliced && slots[3].elapsed==Perfect)) &&
            FieldMachinesValid() && AgricultureValid() && FactoryValid() && TradeValid();
    }

    public sealed partial class Business
    {
        public string MissingRequirement(int id)
        {
            if(id<0 || id>=Farm.EquipmentCount) return "Brak pozycji";
            if(!f.workshop && Farm.NeedsWorkshop(id)) return "Chipsownia";
            int need=rules.machines[id].requires-1;
            if(need>=0 && !f.owns[need]) return rules.machines[need].label;
            switch(id)
            {
                case Farm.FlowSensor:
                    for(int i=0;i<5;i++) if(f.owns[i] && f.owns[i+1]) return "";
                    return "Dwa sąsiednie automaty";
                case Farm.Bypass:
                    if(f.owns[3]) return "";
                    for(int i=0;i<4;i++) if(f.owns[i] && !f.owns[i+1] && f.owns[i+2]) return "";
                    return "Frytkownica lub luka";
                case Farm.ShelfLoader: case Farm.AutoLoad: case Farm.AutoUnload:
                    if(Array.IndexOf(f.owns,true,0,6)<0) return "Kup automat";
                    break;
                case Farm.SiloIII: if(!f.owns[Farm.SiloII]) return "Magazyn II"; break;
                case Farm.Intake: if(!f.owns[0] && !f.owns[1]) return "Myjka lub obieraczka"; break;
                case Farm.Drive: if(Array.IndexOf(f.owns,true,0,6)<0) return "Kup automat"; break;
            }
            return "";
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
            if(id==Farm.LandIII || id==Farm.LandIV) return false;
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
