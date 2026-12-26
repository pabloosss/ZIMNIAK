using System;
using System.Collections.Generic;

namespace Potato
{
    // A few pieces riding side by side. Everything between the hopper and the crate
    // of packets is a row, so nothing has to be carried from one machine to the next.
    [Serializable] public struct Row
    {
        public Stage stage;
        public int count, quality, flavor;
        public float at;      // Metres from the mouth of the hopper.
        public bool prize;    // Carries a record potato that the player can catch.
    }

    public sealed partial class Farm
    {
        public const int Machines=6, MaxRow=6;
        public const float Gap=.32f, Length=11.5f, FirstGate=1.2f, Pitch=1.84f;
        // Rows that wait for the next machine pile up, so a whole hopper fits between two machines.
        public const float Tight=.076f;
        public const int Pile=20;
        // Motors on both sides keep pace with each other and need no pile.
        public bool Piles(int machine) => machine>0 && (!owns[machine] || !owns[machine-1]);
        // One row in this many brings a record potato.
        public const int PrizeEvery=45;
        public static float Gate(int machine) => FirstGate+Pitch*machine;

        public int hopper, hopperGrades;                  // Raw potatoes waiting in the hopper and their summed grades.
        public List<Row> line=new List<Row>();            // The row nearest the packets comes first.
        public float[] work=new float[Machines];          // Part of the next row already done by each machine.
        public int outCount, outGrades, outFlavor;        // The goods in front of the store, see Depot.
        public float momentum, flow;                      // Speed gained by an unbroken stream of packets.
        public int groszy, sincePrize;                    // Hundredths of a złoty not yet paid for materials.

        // The hall holds up to five belts. The first one is built machine by machine, the others are bought
        // whole. All of them take from one hopper, move together and fill one chest, so a row in this list
        // stands for the same row on every belt and its count is the sum of them.
        public const int Belts=79, MaxBelts=5;
        public int BeltCount => 1+Rank(Belts);
        // The Line upgrade serves every belt and does one thing: more potatoes in each row.
        // How fast the rows go is up to the machines. A row looks fuller until it holds six pieces.
        public static int RowAt(int level) => (int)Math.Ceiling(2*Math.Pow(1.18,level)+.45*level-1e-6);
        // Every machine has levels of its own. The slowest one sets the pace of the hall, so that is the one worth buying.
        public const int MachineLevels=10;
        public static float MotorAt(int rank) => FirstMotor*(float)Math.Pow(1.2,rank-1);
        // All six machines at one of these levels make a set, and every set speeds the whole hall up for good.
        // Levels bought for a machine that is not the slowest one are therefore never lost.
        public static readonly int[] SetLevels={4,7,10};
        public const float SetBonus=.15f;
        public bool AllMotors => FullLine && LowestMachine>0;
        public int LowestMachine
        {
            get
            {
                int low=int.MaxValue;
                for(int i=0;i<Machines;i++) low=Math.Min(low,Rank(i));
                return low;
            }
        }
        public int Sets => FullLine?Array.FindAll(SetLevels,n => LowestMachine>=n).Length:0;
        // People, the van and the town handle larger loads as the line grows, so none of them is ever left behind.
        float Swing
        {
            get
            {
                int sum=0;
                for(int i=0;i<Machines;i++) sum+=Math.Max(0,Rank(i)-1);
                return 1+.15f*sum/Machines;
            }
        }
        public float Scale => Math.Max(1,RowSize/8f)*Swing;
        public int Scaled(int load) => (int)Math.Round(load*Scale);
        public int RowSize => RowAt(levels[Tuning])*BeltCount;
        // How many pieces stand for a row of this many.
        public int Pieces(int count) => Math.Max(1,Math.Min(MaxRow,(int)Math.Ceiling(count*(double)Math.Min(MaxRow,2+levels[Tuning])/RowSize)));
        public int RowsPerTurn => 1+Rank(Triple);
        public int HopperLimit => (int)(20*RowSize*Swing);
        public int HopperFree => HopperLimit-hopper;
        public Batch Outbox => outCount==0?default:new Batch(outCount,outGrades/outCount,(Stage)outStage) {flavor=outFlavor};
        // Up to 30% faster while packets keep coming off the belt.
        public float Boost => 1+.3f*momentum;
        public float LineRate => 1+SetBonus*Sets;
        public float MachineRate(int i) => LevelRate(i)*LineRate*Boost;
        public float BeltSpeed => 1.3f*LineRate*Boost;

        public int Queue(int machine)
        {
            int n=0;
            foreach(var row in line) if((int)row.stage==machine && !Rides(row)) n++;
            return n;
        }
        // A row is close enough to be worked on.
        public bool Waiting(int machine)
        {
            foreach(var row in line)
                if((int)row.stage==machine && !Rides(row)) return row.at>=Gate(machine)-1.6f*Gap;
            return false;
        }
        // No room is left behind this machine, so turning it further changes nothing.
        public bool Full(int machine)
        {
            if(machine<steps-1) return Queue(machine+1)>=Pile;
            int k=line.FindIndex(row => (int)row.stage==machine && !Rides(row));
            return OutBlocked && k>0 && line[k-1].at<Gate(machine)+Gap-.01f;
        }
        // Goods stand at the very end, because the store is full.
        public bool OutBlocked => line.Count>0 && line[0].at>=Length-.01f;
        public int Prize => line.FindIndex(row => row.prize);
        // Everything on the belt and at both of its ends.
        public int OnLine
        {
            get
            {
                int sum=hopper+DepotCount;
                foreach(var row in line) sum+=row.count;
                return sum;
            }
        }

        bool LineValid()
        {
            if(line==null || line.Count>200 || work?.Length!=Machines || Array.Exists(work,w => !(w>=0 && w<=64)) ||
                hopper<0 || hopper>HopperLimit || hopperGrades<hopper || hopperGrades>100*hopper ||
                !DepotValid() ||
                !(momentum>=0 && momentum<=1) || !(flow>=0 && flow<=60) || groszy<0 || groszy>=100 || sincePrize<0 || sincePrize>PrizeEvery) return false;
            float ahead=Length+Tight;
            foreach(var row in line)
            {
                int s=(int)row.stage;
                if(s<0 || s>steps || row.count<1 || row.count>RowSize || row.quality<0 || row.quality>100 ||
                    row.flavor<0 || row.flavor>=FlavorCount || row.flavor>0 && row.stage<Stage.Salted ||
                    !(row.at>=0 && row.at<=ahead-Tight+.01f)) return false;
                if(s==0 && row.at>Gate(0)+.01f || s>0 && row.at<Gate(s-1)-.01f) return false;
                ahead=row.at;
            }
            return true;
        }
    }

    public sealed partial class Business
    {
        const float LongestStep=.05f, FlowMemory=4;
        Row lastOut;
        public Row LastOut => lastOut;
        // Counters for effects. They only ever grow while the farm is loaded.
        public readonly int[] processed=new int[Farm.Machines];
        public int Delivered { get; private set; }
        // Rows leave in the order they came, so this gives each one a lasting number.
        public int Fed { get; private set; }

        float MotorRate(int i) => f.MachineRate(i)/rules.machines[i].seconds;
        // Rows per second from the motor and from the people who help at this machine.
        public float RowRate(int i) => ((f.owns[i]?f.LevelRate(i):0)+help[i])*f.LineRate*f.Boost/rules.machines[i].seconds;
        // Potatoes per second that a machine or the belt can pass.
        public float Throughput(int i) => RowRate(i)*f.RowSize;
        public float LineThroughput
        {
            get
            {
                float slowest=f.BeltSpeed/Farm.Gap;
                for(int i=0;i<f.steps;i++) slowest=Math.Min(slowest,RowRate(i));
                return slowest*f.RowSize;
            }
        }
        // The machine that holds the hall back when everything runs, or -1 while one of them still waits for a motor.
        public int Slowest
        {
            get
            {
                if(f.steps==0) return -1;
                int slow=0;
                for(int i=0;i<f.steps;i++)
                {
                    if(!f.owns[i]) return -1;
                    if(Steady(i)<Steady(slow)) slow=i;
                }
                return slow;
            }
        }
        // Potatoes a minute through one machine or through the whole hall, without the passing gain of momentum.
        public float Steady(int machine) => Throughput(machine)/f.Boost*60;
        public float SteadyLine => LineThroughput/f.Boost*60;
        // What the hall would do a minute after the next level of a machine, a belt or the line.
        public float SteadyAfter(int id,bool level=false)
        {
            if(level) f.levels[id]++;
            else if(f.owns[id]) f.extra[id]++;
            else f.owns[id]=true;
            float after=SteadyLine;
            if(level) f.levels[id]--;
            else if(f.extra[id]>0) f.extra[id]--;
            else f.owns[id]=false;
            return after;
        }
        // The machine with a full stretch of belt in front of it, or -1. The last one wins,
        // because a jam grows backwards. A blocked crate is nobody's fault. In front of a crank
        // the pile may grow for longer, because the player works through one machine at a time.
        public int Bottleneck()
        {
            if(f.OutBlocked) return -1;
            for(int i=f.steps-1;i>=0;i--) if(f.Queue(i)>=(i==0?3:f.owns[i]?5:15)) return i;
            return -1;
        }

        // Materials for one step, in hundredths of a złoty: oil, seasoning or film.
        int Materials(int machine)
        {
            if(machine!=4) return machine==3?40:machine==5?100:0;
            int spice=1;
            for(int i=0;i<Farm.FlavorCount;i++) if(f.recipes[i]) spice+=rules.flavors[i].spice;
            return 20*spice;
        }
        // Everything one potato uses up on its way through the machines that stand today.
        public double PieceCost
        {
            get
            {
                int sum=0;
                for(int i=0;i<f.steps;i++) sum+=Materials(i);
                return sum/100.0;
            }
        }
        public double MaterialCost(int machine) => Materials(machine)/100.0;
        void PaySmall(int amount)
        {
            f.groszy+=amount;
            if(f.groszy<100) return;
            Pay(f.groszy/100);
            f.groszy%=100;
        }

        public int PreviewPour(bool one=false)
        {
            if(!f.workshop || f.HopperFree<=0) return 0;
            if(f.grip.Present) return f.grip.stage==Stage.Raw?1:0;
            if(!f.carrying || f.hand.Empty || f.hand.stage!=Stage.Raw) return 0;
            return one?1:Math.Min(f.hand.count,f.HopperFree);
        }
        public int PourIn(bool one=false)
        {
            int count=PreviewPour(one);
            if(count==0) return 0;
            if(f.grip.Present)
            {
                f.hopper++;
                f.hopperGrades+=f.grip.grade;
                f.grip=default;
            }
            else ToHopper(ref f.hand,count);
            return count;
        }
        void ToHopper(ref Batch source,int count)
        {
            var part=new Batch();
            Pour(ref source,ref part,count);
            foreach(var t in part.items) f.hopperGrades+=t.grade;
            f.hopper+=count;
        }
        public bool CatchInHopper(int id)
        {
            var loose=Find(id);
            if(loose==null || loose.item.stage!=Stage.Raw || !f.workshop || f.HopperFree<=0) return false;
            f.hopper++;
            f.hopperGrades+=loose.item.grade;
            f.loose.Remove(loose);
            return true;
        }

        // Average grade of a part. The remainder of the division stays with the rest of the pile,
        // but never lifts it above the best grade.
        internal static int Share(ref int grades,int total,int count)
        {
            int quality=grades/total;
            grades=Math.Min(100*(total-count),grades-quality*count);
            return quality;
        }
        // Goods of one kind share a crate whatever their quality. The average is kept.
        static void AddPacks(ref Batch target,Batch packs)
        {
            if(target.Empty) { target=packs; return; }
            int sum=target.quality*target.count+packs.quality*packs.count;
            target.count+=packs.count;
            target.quality=(2*sum+target.count)/(2*target.count);
        }

        // Turning the crank passes rows that are already waiting. Returns how many.
        public int Turn(int machine,int rows)
        {
            if(machine<0 || machine>=Farm.Machines || rows<=0 || !f.Waiting(machine)) return 0;
            float before=f.work[machine];
            f.work[machine]=Math.Max(before,Math.Min(before+rows,f.Queue(machine)));
            return (int)Math.Ceiling(f.work[machine]-before);
        }

        // A bonus for keeping an eye on the belt: about a tenth of what the line earns meanwhile.
        public int PrizeValue => (int)Math.Round(4*f.RowSize*f.MadePrice(rules,100));
        public int CatchPrize()
        {
            int i=f.Prize;
            if(i<0) return 0;
            var row=f.line[i];
            row.prize=false;
            f.line[i]=row;
            int money=PrizeValue;
            f.records++;
            Earn(money);
            return money;
        }

        void TickLine(float dt)
        {
            if(!f.workshop) return;
            int steps=Math.Max(1,(int)Math.Ceiling(dt/LongestStep));
            for(int i=0;i<steps;i++) StepLine(dt/steps);
        }
        void StepLine(float dt)
        {
            f.flow=Math.Max(0,f.flow-dt);
            f.momentum=Math.Max(0,Math.Min(1,f.momentum+(f.flow>0?dt/45:-dt/12)));
            float move=f.BeltSpeed*dt, ahead=float.PositiveInfinity;
            int worked=-1, waits=-1;
            for(int k=0;k<f.line.Count;k++)
            {
                var row=f.line[k];
                int next=f.Rides(row)?-1:(int)row.stage;
                float to=Math.Max(row.at,Math.Min(row.at+move,ahead-(next>=0 && next==waits && f.Piles(next)?Farm.Tight:Farm.Gap)));
                waits=next;
                if(next>=0)
                {
                    int i=(int)row.stage;
                    float gate=Farm.Gate(i);
                    // Only the first row at a machine is worked on. The motor starts on it slightly
                    // early, so a fast machine does not lose time while the belt closes the gap.
                    if(worked!=i && row.at>=gate-1.6f*Farm.Gap)
                    {
                        worked=i;
                        float gain=RowRate(i)*dt;
                        if(f.work[i]<1) f.work[i]=Math.Min(1+gain,f.work[i]+gain);
                    }
                    if(to>=gate)
                    {
                        if(f.work[i]>=1) { f.work[i]-=1; Process(ref row,i); }
                        else to=gate;
                        waits=(int)row.stage;
                    }
                }
                else if(to>=Farm.Length)
                {
                    to=Farm.Length;
                    if(Deliver(ref row)) { f.line.RemoveAt(k--); continue; }
                }
                row.at=to;
                f.line[k]=row;
                ahead=to;
            }
            // Turns of the crank do not wait for the next delivery.
            for(int i=0;i<Farm.Machines;i++) if(f.work[i]>0 && f.Queue(i)==0) f.work[i]=0;
            if(f.hopper==0 || ahead<Farm.Gap) return;
            int count=Math.Min(f.RowSize,f.hopper), quality=Share(ref f.hopperGrades,f.hopper,count);
            f.hopper-=count;
            bool prize=++f.sincePrize>=Farm.PrizeEvery;
            if(prize) f.sincePrize=0;
            Fed++;
            f.line.Add(new Row {count=count,quality=quality,prize=prize,at=Math.Min(move,ahead-Farm.Gap)});
        }

        void Process(ref Row row,int machine)
        {
            row.stage++;
            processed[machine]++;
            if(machine==1) f.peels=Math.Min(Farm.PeelLimit,f.peels+row.count);
            // The flavours take turns, so the chest fills with bags of every colour.
            if(machine==4) row.flavor=NextFlavor();
            if((int)row.stage==f.steps) f.produced+=row.count;
            // Oil, seasoning and film are invoiced on use, even on credit.
            PaySmall(Materials(machine)*row.count);
            if(!f.owns[machine]) return;
            // Carry the rest of the last złoty across rows, midnight and reloads.
            int units=f.energyRemainder+row.count;
            f.energyRemainder=units%Farm.UnitsPerZloty;
            f.powerBill+=units/Farm.UnitsPerZloty;
            Pay(units/Farm.UnitsPerZloty);
        }

        // Goods drop into the store. True when the whole row has left the belt.
        bool Deliver(ref Row row)
        {
            int room=f.DepotLimit-f.DepotCount, count=Math.Min(row.count,room);
            if(count<=0) return false;
            int extra=ExtraSlices(row.stage,count,room-count);
            f.produced+=(int)row.stage==f.steps?extra:0;
            f.Store((int)row.stage,row.flavor,count+extra,(count+extra)*row.quality);
            lastOut=row;
            row.count-=count;
            f.flow=FlowMemory;
            Delivered+=count+extra;
            return row.count==0;
        }
    }
}
