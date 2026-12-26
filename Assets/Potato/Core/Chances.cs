using System;

namespace Potato
{
    public enum Chance { None, Runner, Giant, Mole, Rush }

    // Something worth chasing turns up every minute or so for as long as the game lasts.
    // The prize follows the income of the farm, so it never stops being worth the walk.
    public sealed partial class Farm
    {
        public int chances;                     // How many of them the player has won.
        // The guard drone catches what the player is too late for and brings a part of the prize.
        public static int GuardShare(int rank) => rank<=0?0:Math.Min(100,40+10*rank);
        // How many potatoes such a thing leaves on the ground.
        internal int WildCrop => 6+2*levels[Compost]+Fields;
        bool ChancesValid() => chances>=0;
    }

    public sealed partial class Business
    {
        public const int MoleHits=3;
        public const float FirstChance=45, RushFactor=3;
        public Chance chance { get; private set; }
        public float ChanceLeft { get; private set; }
        public float ChanceTime { get; private set; }
        public float ChanceDone { get; private set; }       // From 0 to 1.
        public float ChanceX { get; private set; }
        public float ChanceZ { get; private set; }
        public float ChanceTurn { get; private set; }       // Where the runner is heading, in radians.
        public int ChancePrize { get; private set; }
        public int ChanceWon { get; private set; }          // Paid out by the last one that was won.
        // The place outside the farm where it has turned up, or -1. It is a longer walk, so it pays more.
        public int Spot { get; private set; }=-1;
        public const float FarPrize=1.5f;
        public bool MoleUp { get; private set; }
        public int Rescued { get; private set; }            // How many the guard drone has brought.
        // In the last seconds the guard sets off.
        public bool GuardComes => f.Active(Farm.Guard) && chance!=Chance.None && chance!=Chance.Rush && ChanceLeft<GuardTime;
        const float GuardTime=7;
        public bool Grabbed => grab>0;                      // The stream holds the runner or the giant right now.
        float nextChance=FirstChance, grab, moleClock, paceClock;
        double paceFrom=-1, pace;
        int burst;
        Chance lastChance;
        uint luck=2463534242;

        int Dice(int sides)
        {
            luck^=luck<<13; luck^=luck>>17; luck^=luck<<5;
            return (int)(luck%(uint)sides);
        }
        float Roll(float from,float to) => from+(to-from)*Dice(1000)/1000f;

        // Złoty a second over the last half minute, whoever has earned it.
        public double Pace => pace;
        void TickPace(float dt)
        {
            if(paceFrom<0) { paceFrom=f.earned; pace=f.autoRate; }
            paceClock+=dt;
            if(paceClock<10) return;
            double now=Math.Max(0,f.earned-paceFrom)/paceClock;
            pace+=(now-pace)*.35;
            paceFrom=f.earned;
            paceClock=0;
        }
        // Only what the player sells by hand gets the triple price of the rush.
        double SaleFactor => chance==Chance.Rush?RushFactor:1;

        void TickChances(float dt)
        {
            TickPace(dt);
            grab=Math.Max(0,grab-dt);
            if(chance==Chance.None)
            {
                // First the player learns to sell.
                if(f.rawSold<4) return;
                nextChance-=dt;
                if(nextChance<=0) Begin((Chance)(1+Dice(4)));
                return;
            }
            ChanceLeft-=dt;
            if(ChanceLeft<=0)
            {
                if(GuardComes)
                {
                    ChanceWon=ChancePrize*Farm.GuardShare(f.Rank(Farm.Guard))/100;
                    Earn(ChanceWon);
                    Rescued++;
                }
                Finish();
                return;
            }
            if(chance==Chance.Runner) Run(dt);
            else if(chance==Chance.Giant && grab<=0) ChanceDone=Math.Max(0,ChanceDone-.08f*dt);
            else if(chance==Chance.Mole)
            {
                moleClock-=dt;
                if(moleClock>0) return;
                MoleUp=!MoleUp;
                moleClock=MoleUp?2.6f:.8f;
                if(MoleUp) Hide(3,8);
            }
        }
        public void Begin(Chance kind)
        {
            if(kind==lastChance) kind=(Chance)(1+(int)kind%4);
            lastChance=chance=kind;
            ChanceDone=0;
            burst=0;
            grab=0;
            ChanceTime=ChanceLeft=kind==Chance.Giant?60:kind==Chance.Rush?35:45;
            ChancePrize=kind==Chance.Rush?0:(int)Math.Min(Farm.MaxCash/100,Math.Round(4+6*f.Fields+pace*(kind==Chance.Giant?22:16)));
            Spot=kind==Chance.Giant || kind==Chance.Mole?f.Fields>=2 && Dice(2)==0?Dice(Map.Places.Length):-1:-1;
            if(Spot>=0) ChancePrize=(int)Math.Min(Farm.MaxCash/100,ChancePrize*FarPrize);
            Hide(6,14);
            MoleUp=false;
            moleClock=1;
        }
        // A place on the ground some way off the player: between the beds, in the yard or at the chosen spot.
        void Hide(float near,float far)
        {
            if(Spot>=0)
            {
                // The mole comes up a step or two away from the last hole.
                float wide=chance==Chance.Mole?1.2f:.4f;
                ChanceX=Map.Places[Spot].x+Roll(-wide,wide);
                ChanceZ=Map.Places[Spot].z+Roll(-wide,wide);
                return;
            }
            float best=float.MaxValue, bx=ChanceX, bz=ChanceZ;
            for(int n=0;n<40;n++)
            {
                float x=Roll(West+2,East-2), z=Roll(South+.8f,-1.7f);
                if(!Open(x,z)) continue;
                float d=(float)Math.Sqrt((x-f.playerX)*(x-f.playerX)+(z-f.playerZ)*(z-f.playerZ));
                float miss=d<near?near-d:d>far?d-far:0;
                if(miss>=best) continue;
                best=miss; bx=x; bz=z;
                if(miss==0) break;
            }
            ChanceX=bx; ChanceZ=bz;
        }
        // The southern edge of the land that the player already uses.
        float South => FieldLayout.South(f.Fields)-1.1f;
        // The sides of the fields that the player already has.
        float West => f.Fields>5?Map.FarmWest:-29.5f;
        float East => f.Fields>4?Map.FarmEast:36;
        const float Yard=-9.2f;
        bool Open(float x,float z)
        {
            // The stall and the town board stand north of the first field.
            if(z>Yard && x>5.4f) return false;
            // So does the crop chest, on the other side.
            if(z>-5.2f && x<-4.6f) return false;
            if(FieldLayout.At(x,z,.35f,f.Fields)>=0) return false;
            for(int i=0;i<f.Fields;i++)
                if(Math.Abs(x-LaneLayout.BasketX(i))<.8f && Math.Abs(z-LaneLayout.BasketZ(i))<.8f) return false;
            return true;
        }
        void Run(float dt)
        {
            float dx=ChanceX-f.playerX, dz=ChanceZ-f.playerZ, away=(float)Math.Sqrt(dx*dx+dz*dz);
            // Runs from the player, otherwise wanders about. A held one hardly moves.
            float wish=away<6.5f?(float)Math.Atan2(dx,dz)+.9f*(float)Math.Sin(ChanceLeft*2.1f):ChanceTurn+.8f*(float)Math.Sin(ChanceLeft*.9f)*dt;
            float speed=(away<6.5f?3.5f:1.5f)*(grab>0?.25f:1);
            float turn=(wish-ChanceTurn+9*(float)Math.PI)%(2*(float)Math.PI)-(float)Math.PI;
            ChanceTurn+=Math.Max(-5*dt,Math.Min(5*dt,turn));
            float x=ChanceX+(float)Math.Sin(ChanceTurn)*speed*dt, z=ChanceZ+(float)Math.Cos(ChanceTurn)*speed*dt;
            float east=z>Yard?5.6f:East-1.6f, west=z>Yard?-6.4f:West+1.6f;
            if(x<west || x>east || z<South || z>-1.5f)
            {
                // At the edge he turns back towards the middle.
                ChanceTurn=(float)Math.Atan2(-1.4f-x,(South-1.5f)/2-z);
                x=Math.Max(west,Math.Min(east,x));
                z=Math.Max(South,Math.Min(-1.5f,z));
            }
            ChanceX=x; ChanceZ=z;
        }
        // The stream holds the runner or pulls at the giant. True when he is out.
        public bool Pull(float dt)
        {
            if(chance!=Chance.Runner && chance!=Chance.Giant) return false;
            grab=.15f;
            float power=1+.1f*f.Rank(Farm.Rake);
            ChanceDone=Math.Min(1,ChanceDone+dt*power/(chance==Chance.Runner?1.1f:3.6f));
            if(chance==Chance.Giant && ChanceDone>=(burst+1)*.25f && burst<3)
            {
                burst++;
                Spill(4+f.WildCrop/2,95,ChanceX,ChanceZ);
            }
            if(ChanceDone<1) return false;
            if(chance==Chance.Giant) Spill(Math.Min(40,8+2*f.WildCrop),100,ChanceX,ChanceZ);
            Win();
            return true;
        }
        // Potatoes fly up out of one spot and fall around it.
        internal void Spill(int count,int grade,float x,float z)
        {
            Harvested(count);
            f.dug=(int)Math.Min(Farm.MaxCash,(long)f.dug+count);
            for(int i=0;i<count;i++)
            {
                double turn=i*2.39996, wide=.12+.05*Math.Sqrt(i);
                float dx=(float)(Math.Cos(turn)*wide), dz=(float)(Math.Sin(turn)*wide);
                f.loose.Add(new Loose {
                    item=new Tuber {id=f.nextId++,grade=grade,stage=Stage.Raw},
                    x=x+dx,z=z+dz,y=.3f+.03f*(i%9),
                    vx=dx*3.6f,vz=dz*3.6f,vy=2.7f+.35f*(i%4),wx=dz*20,wy=i%5,wz=-dx*20
                });
            }
        }
        // A potato shot at the mole. True when it was the last one he needed.
        public bool HitMole()
        {
            if(chance!=Chance.Mole || !MoleUp || !Spend()) return false;
            ChanceDone=Math.Min(1,ChanceDone+1f/MoleHits+.001f);
            MoleUp=false;
            moleClock=.9f;
            Cheer(.05f);
            if(ChanceDone<1) return false;
            Spill(6+f.WildCrop,95,ChanceX,ChanceZ);
            Win();
            return true;
        }
        bool Spend()
        {
            if(f.hand.Empty || f.hand.stage!=Stage.Raw) return false;
            TakePart(1);
            return true;
        }
        void Win()
        {
            ChanceWon=ChancePrize;
            f.chances++;
            Earn(ChancePrize);
            Cheer(.4f);
            Finish();
        }
        void Finish()
        {
            chance=Chance.None;
            MoleUp=false;
            nextChance=Roll(35,60);
        }
    }
}
