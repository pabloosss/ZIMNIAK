using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The one big chest for goods at the end of the belt. The lid leans against the wall and says
    // what is inside, the goods lie sorted by kind, and every level makes the chest longer.
    public sealed partial class Yard
    {
        const float ChestTop=Handling.Lip, ChestFloor=.34f, ChestFront=.80f;
        const int HeapWide=3, HeapLong=9, HeapSize=2*HeapWide*HeapLong, ShownLots=5;
        Transform chest, chestBody, chestEnd, chestLid, lidFace, heapFloor, depotGauge;
        BoxCollider[] chestWalls;
        readonly RowView[] goods=new RowView[HeapSize];
        TextMesh depotText;
        MeshRenderer depotLamp;
        long depotKey=-1;
        int chestRank=-1;
        float ChestLength => Handling.DepotLength(chestRank);
        float ChestZ => Handling.DepotZ(chestRank);
        // Where thrown goods go in, and where they jump out when somebody takes them.
        public Vector3 DepotMouth => new Vector3(Handling.DepotX,ChestTop,Handling.DepotZ(f.Rank(Farm.Depot))-.25f);

        void BuildDepot()
        {
            const float wide=Handling.DepotW, half=wide*.5f;
            outbox=Hit(Kind.Outbox,0,new Vector3(Handling.DepotX,0,Handling.DepotNorth-1),Vector3.one,true);
            // Bottom, front, back and both ends leave the top open for thrown potatoes. The last one is the lid.
            chestWalls=new BoxCollider[6];
            for(int i=0;i<chestWalls.Length;i++) chestWalls[i]=outbox.gameObject.AddComponent<BoxCollider>();
            Ground(new Vector3(Handling.DepotX,.5f,Handling.DepotNorth-Handling.DepotLength(12)*.5f),new Vector3(wide,1,Handling.DepotLength(12)),1);

            chest=m.Group(root,"Skrzynia na towary",new Vector3(Handling.DepotX,0,Handling.DepotNorth));
            // Everything along the chest is one metre long and gets stretched. The ends keep their shape.
            chestBody=m.Group(chest,"Boki",Vector3.zero);
            m.Box(chestBody,0,.05f,-.5f,wide+.06f,.1f,1,Dark);
            m.Box(chestBody,0,.2f,-.5f,wide-.06f,.2f,1,"684430");
            for(int j=0;j<4;j++)
                m.Box(chestBody,-half+.03f,.19f+.18f*j,-.5f,.07f,.172f,1,j%2==0?Pine:"1E6A60");
            for(int j=0;j<5;j++)
                m.Box(chestBody,half-.03f,.19f+.172f*j,-.5f,.07f,.165f,1,"9A6338");
            m.Box(chestBody,-half+.03f,ChestFront+.02f,-.5f,.12f,.05f,1,Gold);
            m.Box(chestBody,half-.03f,ChestTop,-.5f,.11f,.05f,1,Gold);
            m.Weld(chestBody);
            for(int n=0;n<2;n++)
            {
                // The first end stays under the belt, the other one moves out with every level.
                var end=m.Group(chest,"Koniec",Vector3.zero);
                float side=n==0?-1:1;
                for(int j=0;j<5;j++)
                    m.Box(end,0,.19f+.172f*j,side*.04f,wide,.165f,.075f,j%2==0?Pine:"1E6A60");
                m.Box(end,0,ChestTop,side*.04f,wide+.03f,.05f,.11f,Gold);
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(end,s*(half-.02f),.47f,side*.07f,.13f,.94f,.17f,Tin);
                    for(int j=0;j<3;j++) m.Round(end,-half-.052f,.18f+.27f*j,side*.07f,.03f,.05f,.05f,Milk);
                }
                m.Limb(end,new Vector3(-.2f,.6f,-side*.03f),new Vector3(.2f,.6f,-side*.03f),.045f,Dark);
                m.Weld(end);
                if(n==1) chestEnd=end;
            }
            chestLid=m.Group(chest,"Wieko",new Vector3(half-.02f,ChestTop+.03f,0));
            chestLid.localRotation=Quaternion.Euler(0,0,-3);
            m.Box(chestLid,.02f,.6f,-.5f,.05f,1.2f,1,"7A4A2C");
            for(int j=0;j<6;j++) m.Box(chestLid,-.012f,.13f+.195f*j,-.5f,.03f,.185f,1,j%2==0?"D9B27A":"CBA068");
            for(int s=0;s<2;s++) m.Box(chestLid,-.03f,.04f+1.14f*s,-.5f,.1f,.08f,1,Pine);
            m.Weld(chestLid);
            lidFace=m.Group(chest,"Napis",new Vector3(half-.07f,ChestTop+.68f,0));
            lidFace.localRotation=Quaternion.Euler(0,90,0);
            for(int s=-1;s<=1;s+=2) m.Box(lidFace,s*.88f,0,.02f,.1f,1.18f,.05f,Gold);
            m.Box(lidFace,0,.02f,.02f,1.62f,.86f,.04f,Dark);
            m.Sign(lidFace,"TOWARY",0,.24f,-.01f,.3f,Gold);
            depotText=m.Sign(lidFace,"",0,-.07f,-.01f,.2f);
            m.Box(lidFace,0,-.28f,0,1.4f,.1f,.02f,"26313A");
            depotGauge=m.Group(lidFace,"Zapełnienie",new Vector3(-.69f,-.28f,-.012f));
            m.Box(depotGauge,.5f,0,0,1,.075f,.02f,Gold);
            depotLamp=m.Round(lidFace,.88f,.66f,0,.15f,.15f,.15f,Gold).GetComponent<MeshRenderer>();

            heapFloor=m.Box(root,0,0,0,1,1,1,"684430");
            for(int i=0;i<goods.Length;i++) goods[i]=NewRow();
            DepotView();
        }

        void SizeChest(int rank)
        {
            chestRank=rank;
            float length=ChestLength;
            const float wide=Handling.DepotW, half=wide*.5f;
            chestBody.localScale=new Vector3(1,1,length);
            chestLid.localScale=new Vector3(1,1,length);
            chestEnd.localPosition=Vector3.back*length;
            lidFace.localPosition=new Vector3(lidFace.localPosition.x,lidFace.localPosition.y,-length*.5f);
            outbox.transform.position=new Vector3(Handling.DepotX,0,ChestZ);
            void Shape(BoxCollider c,float x,float y,float z,float w,float h,float d)
            {
                c.center=new Vector3(x,y,z);
                c.size=new Vector3(w,h,d);
            }
            // The first collider is the trigger that the player aims at.
            Shape(outbox.GetComponent<BoxCollider>(),0,.52f,0,wide+.1f,1.04f,length+.1f);
            Shape(chestWalls[0],0,.31f,0,wide-.1f,.62f,length-.1f);
            Shape(chestWalls[1],-half+.03f,.41f,0,.07f,.82f,length);
            Shape(chestWalls[2],half-.03f,.47f,0,.07f,.94f,length);
            for(int s=0;s<2;s++) Shape(chestWalls[3+s],0,.47f,(s*2-1)*(length*.5f-.04f),wide,.94f,.08f);
            Shape(chestWalls[5],half,1.55f,0,.08f,1.2f,length);
        }

        // Goods that have dropped off the belt land on the heap.
        Vector3 DepotDrop => new Vector3(6.26f,.8f,BeltZ);
        void DepotView()
        {
            int count=f.DepotCount, limit=f.DepotLimit, rank=f.Rank(Farm.Depot);
            long key=limit*31L+f.outStage*7+f.outFlavor;
            for(int i=0;i<f.DepotKinds;i++) key=key*131071+f.DepotLot(i).count;
            if(key==depotKey) return;
            depotKey=key;
            if(rank!=chestRank) SizeChest(rank);
            float full=Mathf.Clamp01((float)count/limit);
            depotText.text=count>=limit?"PEŁNA   "+count:count+" / "+limit+" szt.";
            depotText.transform.localScale=Vector3.one*Mathf.Min(1,11.5f/depotText.text.Length);
            depotLamp.sharedMaterial=m.Paint(count>=limit?Red:full>.8f?Gold:"85E78F");
            depotGauge.localScale=new Vector3(Mathf.Max(.001f,1.38f*full),1,1);
            FillChest(count,full);
        }
        // The kinds lie side by side along the chest, each in a share of the places.
        void FillChest(int count,float full)
        {
            float length=ChestLength, floor=Mathf.Lerp(ChestFloor,.66f,Mathf.Sqrt(full));
            heapFloor.localPosition=new Vector3(Handling.DepotX,floor*.5f+.04f,ChestZ);
            heapFloor.localScale=new Vector3(Handling.DepotW-.12f,floor-.08f,length-.12f);
            int lines=count==0?0:Mathf.Clamp(Mathf.CeilToInt(HeapLong*Mathf.Sqrt(full)*1.6f),Mathf.Min(HeapLong,f.DepotKinds),HeapLong);
            int layers=full>.3f?2:1, kind=0, left=count==0?0:f.DepotLot(0).count;
            float perLine=lines==0?1:(float)count/lines, sum=0;
            for(int z=0;z<HeapLong;z++)
            {
                // The line shows the kind whose goods would lie at this place.
                float at=(z+.5f)*perLine;
                while(z<lines && at>sum+left && kind+1<f.DepotKinds) { sum+=left; left=f.DepotLot(++kind).count; }
                var lot=z<lines?f.DepotLot(kind):default;
                int pieces=z>=lines?0:Mathf.Min(lot.count,Farm.MaxRow*HeapWide*layers);
                for(int n=0;n<2*HeapWide;n++)
                {
                    var row=goods[z*2*HeapWide+n];
                    int size=Mathf.Clamp(pieces-n*Farm.MaxRow,0,Farm.MaxRow), x=n%HeapWide-1;
                    bool shown=size>0;
                    if(row.root.gameObject.activeSelf!=shown) row.root.gameObject.SetActive(shown);
                    if(!shown) continue;
                    Dress(row,new Row {stage=lot.stage,count=size,flavor=lot.flavor});
                    float step=(length-.44f)/(HeapLong-1), jog=Hash(z*7+n,3)-.5f;
                    // Rows next to a wall lie along it, so nothing sticks out.
                    bool top=n>=HeapWide, end=z==0 || z==HeapLong-1, side=x!=0;
                    row.root.localPosition=new Vector3(Handling.DepotX+x*(end?.2f:.36f)+(top && !side?.1f:0)+(side?0:.06f*jog),floor+(top?.13f:.03f)-.05f*x*x*(top?1:.3f),
                        Handling.DepotNorth-.22f-z*step+(top && !end?step*.45f:0)+(end?0:.05f*jog));
                    row.root.localRotation=Quaternion.Euler(9*jog,end?90+14*jog:side?16*jog:(z%2==0?90:0)+70*jog+(top?45:0),11*jog);
                    row.root.localScale=new Vector3(1.25f,1.3f,1.05f);
                }
            }
        }

        // Goods on their way between the pail and the chest.
        const float PassTime=.37f;
        readonly Cargo.View passing=new Cargo.View();
        Batch passed;
        float passTime, putTime;
        Vector3 packOrigin;
        Vector3 Arc(Vector3 from,Vector3 to,float left)
        {
            float p=Mathf.SmoothStep(0,1,1-left/PassTime);
            return Vector3.Lerp(from,to,p)+Vector3.up*(Mathf.Sin(Mathf.PI*p)*.34f);
        }
        public void TakeEffect(Batch held)
        {
            if(held.stage==Stage.Raw) { Toss(DepotMouth,PailMouth,held.count); return; }
            packOrigin=DepotMouth;
            passTime=PassTime;
        }
        public void PutEffect(Vector3 from,Batch moved)
        {
            if(moved.stage==Stage.Raw) { Toss(from,DepotMouth,moved.count); return; }
            passed=moved;
            packOrigin=from;
            putTime=PassTime;
        }
        void PassView(float dt)
        {
            passTime=Mathf.Max(0,passTime-dt);
            if(putTime<=0) return;
            putTime=Mathf.Max(0,putTime-dt);
            cargo.Show(passing,putTime>0?passed:default,root,Arc(packOrigin,DepotMouth+Vector3.down*.1f,putTime),1);
        }
        // A single potato moves by hand from one place to another.
        public void MoveOne(Tuber item)
        {
            if(!bodies.TryGetValue(item.id,out var v)) return;
            v.start=v.target.transform.position;
            v.flight=v.duration=.175f;
            v.arc=.12f;
        }
        bool CatchDepot(Loose p,Bulb v,ref Vector3 position)
        {
            if(!Handling.DepotCrossing(chestRank,p.x,p.y,p.z,position.x,position.y,position.z)) return false;
            if(game.CatchInDepot(p.item.id)) { sound.Store(); return true; }
            position.y=Handling.Lip+.05f;
            v.body.position=position;
            v.body.linearVelocity=new Vector3(-2.3f,1.7f,-.2f);
            sound.Impact(3);
            return false;
        }
    }
}
