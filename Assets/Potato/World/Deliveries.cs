using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        readonly Batch[] freight=new Batch[ShownLots+1];
        readonly Cargo.View[] parcels=System.Array.ConvertAll(new int[ShownLots+1],_=>new Cargo.View());
        readonly float[] travelTime=new float[ShownLots+1];
        Vector3 counterOrigin;
        Transform scaleNeedle;
        TextMesh receipt;
        int previousAmount=-1,previousCount=-1;
        float stamp;

        void MarketDetails()
        {
            // A short roller ramp up to the scale.
            m.Box(set,7.69f,.958f,1.58f,.91f,.074f,.35f,Dark);
            for(int j=0;j<6;j++) m.Box(set,7.32f+j*.15f,1.005f,1.58f,.088f,.031f,.33f,Tin);
            Wall(7.69f,.5f,1.58f,.91f,1,.35f);
            var board=m.Group(set,"Wydanie",new Vector3(8.13f,.408f,1.75f));
            board.localEulerAngles=Vector3.up*90;
            m.Box(board,0,-.224f,-.025f,1.97f,.26f,.052f,Pine);
            receipt=m.Sign(board,"",0,-.224f,-.06f,.132f);
            var gauge=m.Group(root,"Waga",new Vector3(8.35f,1.118f,2.16f));
            gauge.localEulerAngles=Vector3.up*90;
            m.Round(gauge,0,0,0,.24f,.24f,.05f,Milk);
            scaleNeedle=m.Group(gauge,"Wskazówka",new Vector3(0,0,-.033f));
            m.Box(scaleNeedle,0,.048f,0,.013f,.097f,.015f,Red);
        }
        public void ShowShipment()
        {
            for(int i=0;i<Mathf.Min(ShownLots,f.DepotKinds);i++)
            {
                freight[i]=f.DepotLot(i);
                travelTime[i]=.001f;
            }
        }
        public void ShowSale(Batch batch)
        {
            freight[ShownLots]=batch;
            counterOrigin=pail.position;
            travelTime[ShownLots]=.001f;
        }
        void DeliveryVisual(float dt)
        {
            var end=new Vector3(8.63f,1.24f,2.16f);
            stamp=Mathf.Max(0,stamp-dt);
            int amount=game.DispatchQuote(out int count);
            if(amount!=previousAmount || count!=previousCount)
            {
                previousAmount=amount; previousCount=count;
                receipt.text=count==0?"BRAK TOWARU":"WYSYŁKA   "+count+" szt.    +"+amount.ToString("#,0",System.Globalization.CultureInfo.InvariantCulture).Replace(',',' ')+" zł";
            }
            for(int j=0;j<freight.Length;j++)
            {
                if(travelTime[j]<=0) continue;
                travelTime[j]+=dt;
                float t=travelTime[j];
                Vector3 p;
                if(j==ShownLots)
                {
                    float u=Mathf.Clamp01(t/.34f);
                    p=Vector3.Lerp(counterOrigin,end,u)+Vector3.up*(Mathf.Sin(Mathf.PI*u)*.27f);
                    t-=.34f;
                }
                else
                {
                    // Out of the chest one after another, onto the ramp and up to the scale.
                    Vector3 start=DepotMouth+Vector3.back*(.3f*j), edge=new Vector3(7.36f,1.035f,1.58f);
                    float u=Mathf.Clamp01((t-.12f*j)/.5f);
                    p=Vector3.Lerp(start,edge,u)+Vector3.up*(Mathf.Sin(u*Mathf.PI)*.55f);
                    t-=.5f+.12f*j;
                    if(t>0) p=Vector3.Lerp(edge,end,t/.38f);
                    t-=.38f;
                }
                if(t>=0 && t<dt) stamp=.35f;
                if(t>.34f)
                {
                    travelTime[j]=0;
                    freight[j]=default;
                }
                cargo.Show(parcels[j],freight[j],root,p,.81f);
                if(j==ShownLots && !freight[j].Empty && freight[j].stage==Stage.Raw)
                    DisplayBatch(freight[j],root,p+Vector3.up*.067f);
            }
            scaleNeedle.localEulerAngles=Vector3.forward*(50-100*Mathf.Sin(stamp*8.98f));
        }
    }
}
