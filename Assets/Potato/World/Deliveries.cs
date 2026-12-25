using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        readonly Batch[] freight=new Batch[ShownLots];
        readonly Cargo.View[] parcels=System.Array.ConvertAll(new int[ShownLots],_=>new Cargo.View());
        readonly float[] travelTime=new float[ShownLots];
        public void ShowShipment()
        {
            for(int i=0;i<Mathf.Min(ShownLots,f.DepotKinds);i++)
            {
                freight[i]=f.DepotLot(i);
                travelTime[i]=.001f;
            }
        }
        void DeliveryVisual(float dt)
        {
            for(int j=0;j<freight.Length;j++)
            {
                if(travelTime[j]<=0) continue;
                travelTime[j]+=dt;
                float t=travelTime[j];
                // Out of the chest one after another, past the corner of the garage and into the crate.
                Vector3 start=DepotMouth+Vector3.back*(.3f*j), corner=new Vector3(7.1f,1.7f,2.1f);
                float u=Mathf.Clamp01((t-.12f*j)/.42f);
                Vector3 p=Vector3.Lerp(start,corner,u)+Vector3.up*(Mathf.Sin(u*Mathf.PI)*.3f);
                t-=.42f+.12f*j;
                if(t>0) p=Vector3.Lerp(corner,StallTop,t/.3f)+Vector3.up*(.35f*Mathf.Sin(Mathf.Clamp01(t/.3f)*Mathf.PI));
                if(t>.3f)
                {
                    Bought(12);
                    travelTime[j]=0;
                    freight[j]=default;
                }
                cargo.Show(parcels[j],freight[j],root,p,.81f);
            }
        }
    }
}
