using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The big stand in the corner of the garage that takes everything coming off the belt.
    // It bridges the end of the belt, a small lift carries the goods up, and slanted trays
    // face the player on two sides. Every level adds a tray.
    public sealed partial class Yard
    {
        const float DepotLeft=5.30f, DepotRight=7.19f, DepotFront=5.21f, DepotBack=7.37f, DepotTall=3.12f;
        const float DepotX=(DepotLeft+DepotRight)*.5f, DepotZ=(DepotFront+DepotBack)*.5f;
        const float DepotWide=DepotRight-DepotLeft, DepotDeep=DepotBack-DepotFront;
        const int Trays=21, FirstTrays=11, TrayRows=3, TrayFill=TrayRows*Farm.MaxRow;
        const float CageX=5.985f, CageFloor=.62f, CageTime=.95f;
        readonly Transform[] trays=new Transform[Trays];
        readonly RowView[] trayRows=new RowView[Trays*TrayRows];
        Transform lift;
        RowView liftRow;
        TextMesh depotWest, depotSouth;
        MeshRenderer depotLamp;
        long depotKey=-1;
        float liftClock;
        bool liftAgain;
        static int TraysAt(int rank) => Mathf.Min(Trays,FirstTrays+Mathf.CeilToInt(rank*10/9f));
        // The tier at eye level fills first, then the space under the belt, then the two top tiers.
        static (Vector3 at,float turn) TrayAt(int i)
        {
            if(i>=5 && i<FirstTrays) return (new Vector3(6.62f,.24f+.5f*((i-5)/3),DepotZ+.69f*((i-5)%3-1)),90);
            int tier=i<5?0:1+(i-FirstTrays)/5, place=i<5?i:(i-FirstTrays)%5;
            float y=1.42f+.55f*tier;
            return place<3?(new Vector3(DepotLeft+.27f,y,DepotZ+.69f*(place-1)),90):(new Vector3(6.21f+.66f*(place-3),y,DepotFront+.27f),0);
        }

        void BuildDepot()
        {
            var at=new Vector3(DepotX,0,DepotZ);
            const float wide=DepotWide*.5f, deep=DepotDeep*.5f, low=5.83f;
            Wall((low+DepotRight)*.5f,.7f,at.z,DepotRight-low,1.4f,DepotDeep);
            Wall(at.x,(1.25f+DepotTall)*.5f,at.z,DepotWide,DepotTall-1.25f,DepotDeep);
            outbox=Hit(Kind.Outbox,0,at+Vector3.up*(DepotTall*.5f),new Vector3(DepotWide+.06f,DepotTall+.1f,DepotDeep+.08f),true);
            var t=m.Group(set,"Magazyn towarów",at);
            m.Box(t,(low+DepotRight)*.5f-at.x,.06f,0,DepotRight-low,.12f,DepotDeep,Dark);
            // Light planks behind the goods, so they stand out from the red wall.
            for(int j=0;j<9;j++)
            {
                m.Box(t,wide-.02f,.28f+.33f*j,0,.03f,.32f,DepotDeep-.08f,j%2==0?"EBD9B4":"E2CDA3");
                if(j>2) m.Box(t,0,.28f+.33f*j,deep-.02f,DepotWide-.1f,.32f,.03f,j%2==0?"E2CDA3":"EBD9B4");
            }
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,wide-.05f,DepotTall*.5f,s*(deep-.05f),.1f,DepotTall,.1f,Blue);
                m.Box(t,-wide+.05f,DepotTall*.5f,s*(deep-.05f),.1f,DepotTall,.1f,Blue);
                m.Box(t,-wide+.05f,.05f,s*(deep-.05f),.2f,.1f,.2f,Dark);
                // Rails of the lift.
                m.Box(t,CageX-at.x,1.6f,BeltZ-at.z+s*.39f,.05f,2.9f,.05f,Tin);
            }
            // The floor of the upper part lies above the belt.
            m.Box(t,0,1.27f,0,DepotWide,.07f,DepotDeep,Oak);
            m.Box(t,-wide,1.27f,0,.05f,.12f,DepotDeep+.04f,Gold);
            m.Box(t,0,1.27f,-deep,DepotWide+.04f,.12f,.05f,Gold);
            for(int j=1;j<3;j++)
            {
                m.Box(t,-wide+.03f,1.27f+.55f*j,0,.04f,.045f,DepotDeep-.1f,Tin);
                m.Box(t,0,1.27f+.55f*j,-deep+.03f,DepotWide-.1f,.045f,.04f,Tin);
            }
            m.Box(t,0,DepotTall-.02f,0,DepotWide+.04f,.08f,DepotDeep+.04f,Blue);
            m.Box(t,0,DepotTall+.25f,0,DepotWide+.16f,.06f,DepotDeep+.16f,Gold);
            // Goods slide down from the belt onto the lift.
            m.Box(t,5.83f-at.x,.83f,BeltZ-at.z,.2f,.035f,.68f,Tin,-26);

            for(int i=0;i<Trays;i++)
            {
                var place=TrayAt(i);
                var tray=trays[i]=m.Group(root,"Skrzynka",place.at);
                tray.localRotation=Quaternion.Euler(0,place.turn,0)*Quaternion.Euler(i>=5 && i<FirstTrays?0:-24,0,0);
                string color=i%3==1?"D9A35E":i%3==2?"2E8577":Pine;
                var box=m.Group(tray,"Drewno",Vector3.zero);
                m.Box(box,0,0,0,.63f,.035f,.48f,"5A4135");
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(box,s*.315f,.065f,0,.025f,.15f,.5f,color);
                    m.Box(box,0,s<0?.045f:.09f,s*.24f,.64f,s<0?.11f:.2f,.025f,color);
                }
                m.Box(box,0,.045f,-.256f,.2f,.07f,.01f,Milk);
                m.Weld(box);
                for(int j=0;j<TrayRows;j++)
                {
                    var row=trayRows[i*TrayRows+j]=NewRow();
                    row.root.SetParent(tray,false);
                    // Two rows lie on the bottom and the third one on top of them.
                    row.root.localPosition=j<2?new Vector3(0,.06f,-.12f+.22f*j):new Vector3(0,.15f,.01f);
                    row.root.localRotation=Quaternion.Euler(0,90+180*j,0);
                    row.root.localScale=new Vector3(1.05f,1.2f,.8f);
                }
            }
            lift=m.Group(root,"Winda",new Vector3(CageX,CageFloor,BeltZ));
            m.Box(lift,0,0,0,.3f,.04f,.72f,Gold);
            for(int s=-1;s<=1;s+=2) m.Box(lift,0,.05f,s*.36f,.3f,.12f,.03f,Dark);
            m.Weld(lift);
            liftRow=NewRow();
            liftRow.root.SetParent(lift,false);
            liftRow.root.localPosition=Vector3.up*.05f;

            // Boards on the two sides that can be seen from the garage.
            Transform Board(Vector3 position,float turn,float width)
            {
                var board=m.Group(root,"Szyld towarów",position);
                board.localRotation=Quaternion.Euler(0,turn,0);
                m.Box(board,0,0,.02f,width+.08f,.42f,.05f,Dark);
                m.Box(board,0,-.22f,.015f,width+.12f,.035f,.08f,Gold);
                m.Sign(board,"TOWARY",-.5f,0,-.015f,.205f);
                return board;
            }
            var west=Board(new Vector3(DepotLeft-.05f,DepotTall+.02f,DepotZ),90,DepotDeep);
            depotWest=m.Sign(west,"",.53f,0,-.015f,.155f,Gold);
            var south=Board(new Vector3(DepotX,DepotTall+.02f,DepotFront-.05f),0,DepotWide);
            depotSouth=m.Sign(south,"",.45f,0,-.015f,.145f,Gold);
            depotLamp=m.Round(root,DepotLeft-.02f,DepotTall+.35f,DepotFront-.02f,.17f,.17f,.17f,Gold).GetComponent<MeshRenderer>();
        }

        // A row that has dropped off the belt waits on the lift.
        Vector3 DepotDrop => new Vector3(CageX,CageFloor+.05f,BeltZ);
        void DepotLanded()
        {
            if(liftClock>0) { liftAgain=true; return; }
            liftClock=CageTime;
        }
        void DepotView(float dt)
        {
            int count=f.DepotCount, limit=f.DepotLimit, shown=TraysAt(f.Rank(Farm.Depot));
            long key=limit*31L+f.outStage*7+f.outFlavor;
            for(int i=0;i<f.DepotKinds;i++) key=key*131071+f.DepotLot(i).count;
            if(key!=depotKey)
            {
                depotKey=key;
                FillTrays(shown,(float)limit/shown);
                depotWest.text=depotSouth.text=count>=limit?"PEŁNO  "+count:count+" / "+limit;
                depotLamp.sharedMaterial=m.Paint(count>=limit?Red:count*5>=limit*4?Gold:"85E78F");
            }
            if(liftClock<=0) return;
            liftClock-=dt;
            if(liftClock<=0 && liftAgain) { liftAgain=false; liftClock=CageTime; }
            // Up with the goods, a short stop, down without them.
            float t=1-Mathf.Clamp01(liftClock/CageTime), up=Mathf.SmoothStep(0,1,t/.45f)*(1-Mathf.SmoothStep(0,1,(t-.6f)/.4f));
            lift.localPosition=new Vector3(CageX,Mathf.Lerp(CageFloor,1.5f,up),BeltZ);
            bool loaded=liftClock>0 && t<.5f;
            if(loaded) Dress(liftRow,game.LastOut);
            if(liftRow.root.gameObject.activeSelf!=loaded) liftRow.root.gameObject.SetActive(loaded);
        }
        void FillTrays(int shown,float perTray)
        {
            int next=0, kinds=f.DepotKinds;
            for(int kind=0;kind<kinds && next<shown;kind++)
            {
                var lot=f.DepotLot(kind);
                // Leave at least one tray for every kind that follows.
                int take=Mathf.Clamp(Mathf.CeilToInt(lot.count/perTray),1,Mathf.Max(1,shown-next-(kinds-kind-1)));
                float left=lot.count;
                for(int j=0;j<take && next<shown;j++,left-=perTray)
                    FillTray(next++,lot,Mathf.Clamp(Mathf.CeilToInt(TrayFill*left/perTray),1,TrayFill));
            }
            for(int i=0;i<Trays;i++)
            {
                SetVisible(trays[i],i<shown);
                if(i>=next) FillTray(i,default,0);
            }
        }
        void FillTray(int i,Batch lot,int pieces)
        {
            for(int j=0;j<TrayRows;j++)
            {
                var row=trayRows[i*TrayRows+j];
                int size=Mathf.Clamp(pieces-j*Farm.MaxRow,0,Farm.MaxRow);
                bool shown=size>0;
                if(shown) Dress(row,new Row {stage=lot.stage,count=size,flavor=lot.flavor});
                if(row.root.gameObject.activeSelf!=shown) row.root.gameObject.SetActive(shown);
            }
        }
    }
}
