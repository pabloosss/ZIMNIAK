using System;

namespace Potato
{
    // Small heaps of earth all over the farm with wild potatoes inside. There is always one near by,
    // so nobody has to stand and wait for a bed.
    public static class Mounds
    {
        static readonly float[,] home={{.35f,-2.1f},{-5.4f,-2.15f},{-8.9f,-5.2f},{-4.2f,-7.3f},{-.4f,-7.35f},{2.9f,-5.9f},{5.6f,-3.2f},{-7.4f,-8.4f},{9.4f,-4.6f},{12.6f,-3.3f}};
        public static int Home => home.GetLength(0);
        public const int Count=10+Farm.Rows-2;
        // The first ones lie around the yard. Every field farther south brings one more, on its path.
        public static float X(int i) => i<Home?home[i,0]:FieldLayout.Middle(i-Home+2)+(i%2==0?-3.4f:3.1f);
        public static float Z(int i) => i<Home?home[i,1]:FieldLayout.Z((i-Home+2)*3)-1.5f;
    }

    public sealed partial class Farm
    {
        public int MoundsHere => Mounds.Home+Math.Max(0,Fields-2);
        // Rich soil and a large farm help here too.
        public int MoundCrop => 3+levels[Compost]+Fields/3;
    }

    public sealed partial class Business
    {
        public const float MoundRest=45;
        readonly float[] mounds=new float[Mounds.Count];      // Seconds until the heap is full again.
        public bool MoundReady(int i) => i>=0 && i<f.MoundsHere && mounds[i]<=0;
        // From 0 right after it was emptied to 1 when it is full.
        public float MoundGrowth(int i) => 1-Math.Max(0,mounds[i])/MoundRest;
        public int Treasure { get; private set; }     // Złoty found under the last heap, usually nothing.
        public bool OpenMound(int i)
        {
            if(!MoundReady(i)) return false;
            // Every seventh heap or so hides grandpa's jar. It is worth a few seconds of the farm's work.
            Treasure=f.rawSold>=4 && Dice(7)==0?(int)Math.Min(Farm.MaxCash/100,3+f.land+Pace*5):0;
            if(Treasure>0) { Earn(Treasure); Cheer(.1f); }
            mounds[i]=MoundRest+i%5*2;
            Spill(f.MoundCrop,88,Mounds.X(i),Mounds.Z(i));
            Cheer(.03f);
            return true;
        }
        void TickMounds(float dt)
        {
            for(int i=0;i<mounds.Length;i++) if(mounds[i]>0) mounds[i]=Math.Max(0,mounds[i]-dt);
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
    }
}
