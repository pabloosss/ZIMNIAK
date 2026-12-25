using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        public readonly Target[] bins=new Target[Farm.StockCount];
        readonly Cargo.View[] stockViews=System.Array.ConvertAll(new int[Farm.StockCount],_=>new Cargo.View());
        readonly TextMesh[] tags=new TextMesh[Farm.StockCount];
        readonly TextMesh[] limits=new TextMesh[Farm.StockCount];
        // One carton on top of the shelf for every level, open while there is nothing to put in.
        readonly Transform[] cartons=new Transform[12], cartonPacks=new Transform[12];
        int shownRack=-1;
        TextMesh dockLabel;
        readonly MeshRenderer[,] marks=new MeshRenderer[Farm.StockCount,5];
        readonly MeshRenderer[] strips=new MeshRenderer[Farm.StockCount];
        Transform dockRail;
        MeshRenderer dockLamp;
        readonly int[] binKeys=new int[Farm.StockCount];
        readonly Vector3[] mouths=new Vector3[Farm.StockCount];
        readonly string[] shortLabel={"Surowe","Umyte","Obrane","Plastry","Chipsy","Solone","Paczki"};
        float flash,passTime;
        int flashBin=-1;
        Vector3 packOrigin;
        Cargo.View passView;
        readonly Cargo.View incomingPacks=new Cargo.View();
        Batch packDelivery;
        int incomingIndex, countAfterDelivery;
        bool intoPail;
        public Vector3 Mouth(int i) => mouths[i];

        void Storage(GameObject prefab)
        {
            for(int i=0;i<bins.Length;i++)
            {
                Vector3 foot=new Vector3(Handling.X(i),0,Handling.Z(i));
                mouths[i]=foot+Vector3.up*Handling.Lip;
                var t=bins[i]=Hit(Kind.Stock,i,foot+Vector3.up*.535f,new Vector3(1.11f,1.1f,1.19f),true);
                // Inner floor and four walls leave an opening at the top for thrown potatoes.
                void Solid(float x,float y,float z,float w,float h,float d)
                {
                    var c=t.gameObject.AddComponent<BoxCollider>();
                    c.size=new Vector3(w,h,d);
                    c.center=new Vector3(x,y-.535f,z);
                }
                Solid(0,.35f,0,1,.7f,1.09f);
                for(int s=-1;s<=1;s+=2)
                {
                    Solid(s*.48f,.78f,0,.065f,.2f,1.09f);
                    Solid(0,.78f,s*.51f,1,.2f,.068f);
                }
                var facing=Quaternion.Euler(0,90,0);
                var frame=m.Group(set,"Skrzynia "+Handling.BinName(i),foot);
                frame.localRotation=facing;
                var bin=Object.Instantiate(prefab,frame).transform;
                bin.localPosition=Vector3.up*.105f;
                bin.localScale=new Vector3(1,.86f,1);
                m.Box(frame,0,.07f,0,1.13f,.12f,1.06f,"5A4135");
                m.Box(frame,0,.69f,0,1,.047f,.92f,"71472E");
                m.Box(frame,0,.49f,-.524f,1,.435f,.053f,Pine);
                m.Box(frame,0,.484f,-.56f,.92f,.33f,.027f,Dark);
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(frame,s*.505f,.467f,-.53f,.051f,.78f,.044f,Tin);
                    m.Box(frame,s*.526f,.88f,0,.057f,.055f,1.05f,Oak);
                    m.Box(frame,0,.88f,s*.48f,1.065f,.055f,.065f,Oak);
                    m.Round(frame,s*.505f,.75f,-.56f,.03f,.03f,.023f,Milk);
                }
                m.Sign(frame,Handling.BinName(i),-.296f,.5f,-.585f,.18f,Gold);
                limits[i]=m.Sign(frame,"",.14f,.5f,-.585f,.104f);
                // Rear labels stay visible above the rim when looking down from the aisle.
                m.Box(frame,0,1.43f,.50f,1.135f,.42f,.08f,Dark);
                m.Sign(frame,Handling.BinName(i),-.365f,1.43f,.453f,.166f,Gold);
                tags[i]=m.Sign(frame,"",.17f,1.43f,.452f,.112f);
                // Keep both the capacity marks and the rim out of the static mesh merge.
                var accent=m.Group(root,"Krawędź",foot);
                accent.localRotation=facing;
                for(int j=0;j<5;j++)
                    marks[i,j]=m.Box(accent,-.328f+j*.164f,.216f,-.533f,.137f,.043f,.025f,Dark).GetComponent<MeshRenderer>();
                strips[i]=m.Box(accent,0,.892f,-.49f,1.08f,.045f,.058f,Milk).GetComponent<MeshRenderer>();
                binKeys[i]=-1;
            }
            var shelf=m.Group(set,"Magazyn",new Vector3(Handling.X(1),0,Handling.Z(1)));
            shelf.localRotation=Quaternion.Euler(0,90,0);
            m.Box(shelf,0,.04f,0,3.83f,.077f,1.24f,"805236");
            for(int sign=-1;sign<=1;sign+=2)
                m.Box(shelf,1.83f*sign,1.13f,.51f,.12f,2.26f,.12f,Wood);
            m.Box(shelf,0,1.43f,.574f,3.68f,.12f,.09f,Wood);
            m.Box(shelf,0,2.05f,.51f,3.74f,.43f,.12f,Pine);
            m.Box(shelf,0,2.31f,.51f,3.87f,.095f,.2f,Gold);
            m.Sign(shelf,"MAGAZYN",-.68f,2.05f,.434f,.273f);
            m.Box(shelf,1.015f,2.05f,.433f,1.48f,.31f,.044f,Dark);
            dockLabel=m.Sign(shelf,"",1.015f,2.05f,.399f,.115f,Gold);
            // End cap faces the field, visible from spawn.
            var badge=m.Group(shelf,"Od strony pola",new Vector3(1.82f,1.22f,.24f));
            badge.localRotation=Quaternion.Euler(0,-90,0);
            m.Box(badge,0,0,0,.95f,.49f,.07f,Pine);
            m.Sign(badge,"MAGAZYN",0,0,-.045f,.148f);
            var top=m.Group(root,"Kartony",new Vector3(Handling.X(1),2.36f,Handling.Z(1)));
            top.localRotation=Quaternion.Euler(0,90,0);
            for(int i=0;i<cartons.Length;i++)
            {
                var box=cartons[i]=m.Group(top,"Karton",new Vector3(-1.55f+(i%6)*.62f,.2f+i/6*.5f,.42f));
                m.Box(box,0,0,0,.56f,.38f,.44f,Oak);
                m.Box(box,0,.02f,-.225f,.1f,.36f,.012f,Milk);
                m.Box(box,.16f,.02f,-.226f,.15f,.17f,.012f,Red);
                m.Weld(box);
                cartonPacks[i]=m.Group(box,"Paczki",Vector3.zero);
                for(int j=0;j<3;j++) m.Box(cartonPacks[i],(j-1)*.17f,.2f,0,.15f,.13f,.3f,j==1?Gold:Red);
                m.Weld(cartonPacks[i]);
            }
            dockRail=m.Group(root,"Odbiór paczek",mouths[0]+Vector3.up*.06f);
            dockRail.localRotation=Quaternion.Euler(8,0,0);
            m.Box(dockRail,0,-.13f,.92f,.51f,.058f,.95f,Dark);
            for(int j=0;j<6;j++) m.Box(dockRail,0,-.08f,.53f+j*.157f,.48f,.043f,.078f,Tin);
            for(int j=-1;j<=1;j+=2) m.Box(dockRail,j*.26f,-.06f,.92f,.04f,.134f,.97f,Gold);
            dockLamp=m.Box(dockRail,0,-.062f,.45f,.54f,.11f,.07f,Gold).GetComponent<MeshRenderer>();
        }

        public void ShowStock(int hover,int chosen)
        {
            for(int i=0;i<bins.Length;i++)
            {
                Batch stock=f.Stock(i);
                int limit=stock.Empty || stock.stage==Stage.Packed?f.RackLimit:Farm.Capacity;
                int key=stock.count*100000+stock.flavor*10000+(int)stock.stage*1000+stock.quality;
                if(key!=binKeys[i] || shownRack!=f.RackLimit)
                {
                    limits[i].text="do "+limit+" szt.";
                    binKeys[i]=key;
                    tags[i].text=stock.Empty?"Wolne":(stock.flavor>0?game.rules.flavors[stock.flavor].label:shortLabel[(int)stock.stage])+"\n"+stock.count+" / "+limit;
                    for(int j=0;j<5;j++) marks[i,j].sharedMaterial=m.Paint(j*limit<stock.count*5?Gold:Dark);
                }
                string color=flashBin==i && flash>0?"ADFF99":chosen==i?Gold:hover==i?Milk:Oak;
                strips[i].sharedMaterial=m.Paint(color);
            }
            shownRack=f.RackLimit;
            // The crates show the first 20 packets, cartons above them the rest.
            int rank=f.Rank(Farm.Rack), stored=f.PacksStored;
            for(int i=0;i<cartons.Length;i++)
            {
                SetVisible(cartons[i],i<rank);
                SetVisible(cartonPacks[i],i<rank && stored>150*(i+1));
            }
        }

        void StockVisuals(float dt)
        {
            flash-=dt;
            passTime=Mathf.Max(0,passTime-dt);
            bool bought=f.owns[5];
            if(dockRail.gameObject.activeSelf!=bought) dockRail.gameObject.SetActive(bought);
            dockLamp.sharedMaterial=m.Paint(f.autoPack?"85E78F":Red);
            string text=!bought?"RĘCZNIE":f.autoPack?"ODBIÓR WŁ.":"ODBIÓR WYŁ.";
            if(dockLabel.text!=text) dockLabel.text=text;
            // The packer can top up an existing lot. Only the added packets travel.
            // If a customer has already taken some, show the current stock immediately.
            bool receiving=passView==incomingPacks && passTime>0 &&
                f.Stock(incomingIndex).count==countAfterDelivery && f.Stock(incomingIndex).stage==Stage.Packed;
            cargo.Show(incomingPacks,receiving?packDelivery:default,root,
                receiving?Travel(mouths[incomingIndex]-Vector3.up*.184f):Vector3.zero,1.32f);
            for(int i=0;i<bins.Length;i++)
            {
                Batch lot=f.Stock(i);
                if(receiving && i==incomingIndex) lot.count-=packDelivery.count;
                lot.count=Mathf.Min(lot.count,Farm.Capacity);
                Vector3 end=mouths[i]-Vector3.up*.184f;
                if(passView==stockViews[i] && passTime>0) end=Travel(end);
                cargo.Show(stockViews[i],lot,root,end,1.32f);
            }
        }

        Vector3 Travel(Vector3 end)
        {
            float p=Mathf.SmoothStep(0,1,1-passTime/.37f);
            return Vector3.Lerp(packOrigin,end,p)+Vector3.up*(Mathf.Sin(Mathf.PI*p)*.34f);
        }
        // Ownership has already transferred. Animate the same objects into the new container.
        public void Handoff(int index,Batch moved,bool deposit)
        {
            flash=.52f;
            flashBin=index;
            TransferEffect(moved,false,deposit?pail.position:mouths[index],deposit?stockViews[index]:inHands);
        }
        public void ReceivePacks(int index,Batch moved)
        {
            flash=.52f;
            flashBin=incomingIndex=index;
            packDelivery=moved;
            countAfterDelivery=f.Stock(index).count;
            TransferEffect(moved,true,new Vector3(Handling.OutboxX,.7f,BeltZ),incomingPacks);
        }
        public void MoveOne(Tuber item)
        {
            if(!bodies.TryGetValue(item.id,out var v)) return;
            v.start=v.target.transform.position;
            v.flight=v.duration=.175f;
            v.arc=.12f;
        }
        void TransferEffect(Batch moved,bool automatic,Vector3 from,Cargo.View target)
        {
            if(moved.items!=null)
                for(int i=0;i<moved.items.Length;i++)
                    if(bodies.TryGetValue(moved.items[i].id,out var v))
                    {
                        v.start=v.target.transform.position;
                        v.flight=v.duration=(automatic?.48f:.25f)+i*.012f;
                        v.arc=automatic?.16f:.29f;
                    }
            if(moved.stage<=Stage.Peeled && moved.done==0) return;
            packOrigin=from;
            passTime=.37f;
            intoPail=target==inHands;
            passView=target;
        }

        void RestingStock()
        {
            for(int i=0;i<bins.Length;i++)
            {
                var b=f.Stock(i);
                if(b.Empty || b.stage>Stage.Peeled) continue;
                for(int j=0;j<b.count;j++)
                {
                    Tuber t=b.items[j];
                    if(j<b.done) t.stage++;
                    if(t.stage>Stage.Peeled) continue;
                    Vector3 pos=Cargo.TrayPoint(j,b.count)*1.32f-Vector3.up*.148f;
                    Place(t,mouths[i]+pos,Quaternion.Euler(3,t.id*61%360,2),.9f);
                }
            }
        }
        bool CatchStock(Loose p,Bulb v,ref Vector3 position)
        {
            int bin=Handling.Crossing(p.x,p.y,p.z,position.x,position.y,position.z);
            if(bin<0) return false;
            if(game.StoreLoose(bin,p.item.id))
            {
                Park(v);
                v.start=position; v.flight=v.duration=.156f; v.arc=.035f;
                flashBin=bin; flash=.52f;
                sound.Store();
                return true;
            }
            position.y=Handling.Lip+.02f;
            v.body.position=position;
            v.body.linearVelocity=new Vector3(-2.1f,1.67f,.14f);
            sound.Impact(3);
            return false;
        }
    }
}
