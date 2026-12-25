using System;

namespace Potato
{
    // The fleet: up to five collectors, a rain drone, a guard and a cargo drone.
    // All of them share the landing station, which makes every flight shorter.
    public sealed partial class Farm
    {
        public const int Squad=54, Rain=55, Guard=56, Cargo=57, Station=58;
        public const int MaxCollectors=5;
        public float[] droneCycles=new float[MaxCollectors];
        public int[] droneTargets=new int[MaxCollectors];
        public float rainCycle, guardCycle, cargoCycle;

        public int Collectors => owns[Drone]?1+Rank(Squad):0;
        // Each collector carries one potato more with every level.
        public int DroneLoad => Math.Min(Rank(Drone),MaxLoad);
        internal const int MaxLoad=10;
        // Flights also get shorter with every field, like the work of other machines.
        public float DroneRate => FieldRate*(1+.1f*Rank(Station));
        public float RainBoost => .06f*Rank(Rain);
        public float GuardRate => DroneRate*(1+.25f*extra[Guard]);
        public int CargoLoad => 3*Rank(Cargo);
        // More collectors may leave more potatoes on the ground at once.
        public int LooseLimit => Capacity+8*Rank(Squad);
        public bool AnyDrone => owns[Drone] || owns[Rain] || owns[Guard] || owns[Cargo];

        bool DronesValid()
        {
            if(droneCycles?.Length!=MaxCollectors || droneTargets?.Length!=MaxCollectors) return false;
            for(int i=0;i<MaxCollectors;i++)
            {
                if(!(droneCycles[i]>=0 && droneCycles[i]<1) || droneTargets[i]<0 || droneTargets[i]>=nextId) return false;
                if(droneTargets[i]==0?droneCycles[i]!=0:i>=Collectors || Array.IndexOf(droneTargets,droneTargets[i])!=i) return false;
            }
            return rainCycle>=0 && rainCycle<1 && guardCycle>=0 && guardCycle<1 && cargoCycle>=0 && cargoCycle<1;
        }
    }

    public sealed partial class Business
    {
        // What each collector is flying to, and what it has just picked up.
        internal readonly Loose[] droneTarget=new Loose[Farm.MaxCollectors];
        internal readonly int[] gathered=new int[Farm.MaxLoad*Farm.MaxCollectors], gatheredBy=new int[Farm.MaxLoad*Farm.MaxCollectors],
            gatheredTo=new int[Farm.MaxLoad*Farm.MaxCollectors];
        internal int gatheredCount;
        const int RoomToResume=10;
        bool storeFull;
        internal int rainBed=-1, guardBed=-1, rainedBed=-1, guardedBed=-1;
        internal int cargoSlot=-1, cargoBin=-1;
        public int CargoFlights { get; private set; }

        bool Claimed(Loose p,int drone)
        {
            for(int i=0;i<f.Collectors;i++) if(i!=drone && f.droneTargets[i]==p.item.id) return true;
            return false;
        }
        void Gather(float dt,int workingBed)
        {
            // A full store sends the drones to their deck until there is room for a proper load again.
            int room=f.CellarLimit-f.CellarCount;
            if(room<=0) storeFull=true;
            else if(room>=RoomToResume) storeFull=false;
            if(!f.Active(Farm.Drone) || storeFull) return;
            for(int i=0;i<f.Collectors;i++)
                if(f.CellarCount<f.CellarLimit) Gather(i,dt,workingBed);
        }
        void Gather(int drone,float dt,int workingBed)
        {
            // Prefer a target already in sight. A replacement needs its own approach
            // cycle if the player takes the original tuber or knocks it away.
            Loose goal=null;
            foreach(var p in f.loose)
            {
                if(!Collectible(p,workingBed) || Claimed(p,drone)) continue;
                if(goal==null) goal=p;
                if(p.item.id==f.droneTargets[drone]) { goal=p; break; }
            }
            droneTarget[drone]=goal;
            int target=goal?.item.id??0;
            if(target!=f.droneTargets[drone])
            {
                f.droneTargets[drone]=target;
                f.droneCycles[drone]=0;
            }
            if(target==0) return;
            // A basket by the field is much closer than the store.
            int basket=BasketNear(goal);
            if(!Cycle(ref f.droneCycles[drone],dt*f.DroneRate*(basket>=0?ShortFlight:1),Farm.Drone)) return;
            f.droneTargets[drone]=0;
            f.droneCycles[drone]=0;
            bool Drop(int id) => basket>=0?CatchInBasket(basket,id):CatchInCellar(id);
            if(!Drop(target)) return;
            Carry(target,drone,basket);

            // Revalidate each neighbour and available space. Drop removes the
            // current item from the loose list, so visit it in reverse.
            int load=1;
            for(int i=f.loose.Count-1;i>=0 && load<f.DroneLoad;i--)
            {
                var p=f.loose[i];
                float dx=p.x-goal.x, dz=p.z-goal.z;
                if(dx*dx+dz*dz>1.5f*1.5f || !Collectible(p,workingBed) || Claimed(p,drone)) continue;
                if(!Drop(p.item.id)) break;
                Carry(p.item.id,drone,basket);
                load++;
            }
        }
        void Carry(int id,int drone,int basket)
        {
            gathered[gatheredCount]=id;
            gatheredTo[gatheredCount]=basket;
            gatheredBy[gatheredCount++]=drone;
        }

        public void TickDrones(float dt)
        {
            rainedBed=guardedBed=-1;
            if(!(dt>0) || float.IsInfinity(dt)) return;
            WaterFromAbove(dt);
            ChaseBeetles(dt);
            CarryContracts(dt);
        }

        // Waters the youngest crop, because that is where the boost saves the most time.
        void WaterFromAbove(float dt)
        {
            if(!f.Active(Farm.Rain)) { rainBed=-1; return; }
            bool Growing(int i) => i>=0 && i<f.Area && f.plots[i].soil==Soil.Wet;
            if(!Growing(rainBed))
            {
                rainBed=-1;
                for(int i=0;i<f.Area;i++)
                    if(Growing(i) && (rainBed<0 || f.plots[i].growth<f.plots[rainBed].growth)) rainBed=i;
            }
            if(rainBed<0 || !Cycle(ref f.rainCycle,dt*f.DroneRate,Farm.Rain)) return;
            var p=f.plots[rainBed];
            p.growth=Math.Min(1,p.growth+f.RainBoost);
            rainedBed=rainBed;
            rainBed=-1;
        }

        void ChaseBeetles(float dt)
        {
            if(!f.Active(Farm.Guard)) { guardBed=-1; return; }
            if(guardBed<0 || !f.Infested(guardBed)) guardBed=Array.FindIndex(f.plots,p => p.pests>0 && p.soil==Soil.Wet);
            if(guardBed<0 || !Cycle(ref f.guardCycle,dt*f.GuardRate,Farm.Guard)) return;
            guardedBed=guardBed;
            Brush(guardBed);
            guardBed=-1;
        }

        // Takes packs from the shelf to a client who ordered exactly this flavour.
        void CarryContracts(float dt)
        {
            cargoSlot=cargoBin=-1;
            if(!f.Active(Farm.Cargo)) return;
            for(int i=0;i<Farm.ContractCount && cargoSlot<0;i++)
            {
                int bin=BinFor(i);
                if(bin<0) continue;
                cargoSlot=i;
                cargoBin=bin;
            }
            if(cargoSlot<0 || !Cycle(ref f.cargoCycle,dt*(1+.1f*f.Rank(Farm.Station)),Farm.Cargo)) return;
            int money=Deliver(cargoSlot,ref f.Bin(cargoBin),f.CargoLoad);
            if(DispatchQuote(out _)==0) f.courierTimer=0;
            unattended+=money;
            CargoFlights++;
        }
    }
}
