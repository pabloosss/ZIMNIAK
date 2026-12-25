using System;

namespace Potato
{
    // The fleet: up to five collectors, a rain drone, a guard and a cargo drone.
    // All of them share the landing station, which makes every flight shorter.
    public sealed partial class Farm
    {
        public const int Squad=54, Rain=55, Guard=56, Cargo=57, Station=58;
        public const int MaxCollectors=5;
        // Potatoes on board of each collector: how many, and the sum of their grades.
        public int[] droneBag=new int[MaxCollectors], droneGrades=new int[MaxCollectors];
        public float rainCycle, guardCycle, cargoCycle;

        public int Collectors => owns[Drone]?1+Rank(Squad):0;
        // The first level takes a whole small crop at once, every next one two potatoes more.
        public int DroneLoad => Math.Min(2+2*Rank(Drone),MaxLoad);
        internal const int MaxLoad=40;
        // Flights also get shorter with every field, like the work of other machines.
        public float DroneRate => FieldRate*(1+.1f*Rank(Station));
        public float RainBoost => .06f*Rank(Rain);
        public float GuardRate => DroneRate*(1+.25f*extra[Guard]);
        public int CargoLoad => 3*Rank(Cargo);
        // Metres per second.
        public float DroneSpeed => Math.Min(22,5*DroneRate);
        public int DroneCrop { get { int sum=0; foreach(int n in droneBag) sum+=n; return sum; } }
        // More collectors may leave more potatoes on the ground at once.
        public int LooseLimit => 2*Capacity+10*Collectors;
        public bool AnyDrone => owns[Drone] || owns[Rain] || owns[Guard] || owns[Cargo];

        bool DronesValid()
        {
            if(droneBag?.Length!=MaxCollectors || droneGrades?.Length!=MaxCollectors) return false;
            for(int i=0;i<MaxCollectors;i++)
                if(droneBag[i]<0 || droneBag[i]>MaxLoad || droneGrades[i]<droneBag[i] || droneGrades[i]>100*droneBag[i]) return false;
            return rainCycle>=0 && rainCycle<1 && guardCycle>=0 && guardCycle<1 && cargoCycle>=0 && cargoCycle<1;
        }
    }

    // Where the drones wait. The view builds its deck around the same points.
    public static class DroneDeck
    {
        public const float X=-8.5f, Z=-6.35f, StallX=8.4f, StallZ=1.7f;
        public static float PadX(int i) => X+(i%2==0?.53f:-.53f);
        public static float PadZ(int i) => Z-1.42f+i/2*.95f;
    }

    public sealed partial class Business
    {
        // A collector really flies: to the potatoes, down to pick them up, and then with the load
        // to the nearest basket or the store. Nothing moves before the drone is there.
        internal readonly float[] droneX=new float[Farm.MaxCollectors], droneZ=new float[Farm.MaxCollectors];
        readonly float[] droneWait=new float[Farm.MaxCollectors];
        internal readonly Loose[] droneTarget=new Loose[Farm.MaxCollectors];
        // Events of the last tick for the view: what was picked up, and where a load was dropped (-1 is the store, -2 the stall).
        internal struct Grab { public float x, y, z; public int drone; }
        internal readonly System.Collections.Generic.List<Grab> grabs=new System.Collections.Generic.List<Grab>();
        internal readonly int[] droneDrop=new int[Farm.MaxCollectors], droneDropped=new int[Farm.MaxCollectors];
        internal const int ToStore=-1, ToStall=-2;
        const float GrabReach=1.5f, NextStop=5, GrabTime=.4f, DropTime=.25f;
        internal int rainBed=-1, guardBed=-1, rainedBed=-1, guardedBed=-1;
        internal int cargoSlot=-1, cargoBin=-1;
        public int CargoFlights { get; private set; }

        public int FlyingDrones
        {
            get
            {
                int n=0;
                for(int i=0;i<f.Collectors;i++) if(droneTarget[i]!=null || f.droneBag[i]>0 || droneWait[i]>0) n++;
                return n;
            }
        }
        // Picking up or letting go.
        internal bool DroneHolds(int i) => droneWait[i]>0;
        void ParkDrones()
        {
            for(int i=0;i<Farm.MaxCollectors;i++) { droneX[i]=DroneDeck.PadX(i); droneZ[i]=DroneDeck.PadZ(i); }
        }
        bool Claimed(Loose p,int drone)
        {
            for(int i=0;i<f.Collectors;i++)
            {
                var q=droneTarget[i];
                if(i==drone || q==null) continue;
                float dx=p.x-q.x, dz=p.z-q.z;
                if(dx*dx+dz*dz<GrabReach*GrabReach) return true;
            }
            return false;
        }
        void Gather(float dt,int workingBed)
        {
            for(int i=0;i<f.Collectors;i++) Gather(i,dt,workingBed);
        }
        void Gather(int drone,float dt,int workingBed)
        {
            if(droneWait[drone]>0) { droneWait[drone]-=dt; return; }
            int bag=f.droneBag[drone];
            var goal=droneTarget[drone];
            if(!f.Active(Farm.Drone) || bag>=f.DroneLoad) goal=null;
            else if(goal==null || !f.loose.Contains(goal) || !Collectible(goal,workingBed) || Claimed(goal,drone)) goal=Nearest(drone,bag>0?NextStop:1000,workingBed);
            droneTarget[drone]=goal;
            if(goal!=null)
            {
                if(Fly(drone,goal.x,goal.z,dt)) PickUp(drone,goal,workingBed);
                return;
            }
            if(bag==0) { Fly(drone,DroneDeck.PadX(drone),DroneDeck.PadZ(drone),dt); return; }
            int basket=DropPoint(drone,bag);
            if(!(basket>=0?Fly(drone,LaneLayout.BasketX(basket),LaneLayout.BasketZ(basket),dt):
                basket==ToStall?Fly(drone,DroneDeck.StallX,DroneDeck.StallZ,dt):
                Fly(drone,Handling.CellarX,Handling.CellarZ(drone%2),dt))) return;
            int count=basket==ToStall?bag:Math.Min(bag,basket>=0?f.BasketRoom(basket):f.CellarLimit-f.CellarCount);
            int grades=count==bag?f.droneGrades[drone]:f.droneGrades[drone]*count/bag;
            if(basket>=0) Load(basket,count,grades);
            else if(basket==ToStall)
            {
                var crop=Numbered(count,grades);
                SellCrop(ref crop);
            }
            else
            {
                var crop=Numbered(count,grades);
                Move(ref crop,ref f.rawStock,false);
            }
            f.droneBag[drone]-=count;
            f.droneGrades[drone]-=grades;
            droneDrop[drone]=basket;
            droneDropped[drone]=count;
            droneWait[drone]=DropTime;
        }
        // True once the drone hangs above the point.
        bool Fly(int drone,float x,float z,float dt)
        {
            float dx=x-droneX[drone], dz=z-droneZ[drone], left=(float)Math.Sqrt(dx*dx+dz*dz), step=f.DroneSpeed*dt;
            if(left<=step) { droneX[drone]=x; droneZ[drone]=z; return true; }
            droneX[drone]+=dx/left*step;
            droneZ[drone]+=dz/left*step;
            return false;
        }
        Loose Nearest(int drone,float reach,int workingBed)
        {
            Loose best=null;
            float least=reach*reach;
            foreach(var p in f.loose)
            {
                float dx=p.x-droneX[drone], dz=p.z-droneZ[drone], d=dx*dx+dz*dz;
                if(d>=least || !Collectible(p,workingBed) || Claimed(p,drone)) continue;
                best=p;
                least=d;
            }
            return best;
        }
        void PickUp(int drone,Loose goal,int workingBed)
        {
            for(int i=f.loose.Count-1;i>=0 && f.droneBag[drone]<f.DroneLoad;i--)
            {
                var p=f.loose[i];
                float dx=p.x-goal.x, dz=p.z-goal.z;
                if(dx*dx+dz*dz>GrabReach*GrabReach || !Collectible(p,workingBed)) continue;
                f.loose.RemoveAt(i);
                f.droneBag[drone]++;
                f.droneGrades[drone]+=p.item.grade;
                grabs.Add(new Grab {x=p.x,y=p.y,z=p.z,drone=drone});
            }
            droneTarget[drone]=null;
            droneWait[drone]=GrabTime;
        }
        // The nearest basket that takes the whole load, or -1 for the store. With the store full the
        // drones do the same as the farmers and sell the crop, so nothing is left lying on the ground.
        int DropPoint(int drone,int bag)
        {
            float Far(float x,float z) => (x-droneX[drone])*(x-droneX[drone])+(z-droneZ[drone])*(z-droneZ[drone]);
            int best=f.CellarLimit-f.CellarCount>=Math.Min(bag,4)?ToStore:ToStall;
            if(!f.Active(Farm.Lane)) return best;
            float least=best==ToStore?Far(Handling.CellarX,Handling.CellarZ(drone%2)):float.MaxValue;
            for(int i=0;i<f.Linked;i++)
            {
                float d=Far(LaneLayout.BasketX(i),LaneLayout.BasketZ(i));
                if(d<least && f.BasketRoom(i)>=bag) { best=i; least=d; }
            }
            return best;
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
