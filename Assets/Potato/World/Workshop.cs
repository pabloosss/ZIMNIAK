using UnityEngine;
using UnityEngine.AI;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        readonly Transform[] plants=new Transform[Farm.MaxBeds], sprinklers=new Transform[Farm.MaxBeds];
        readonly MeshRenderer[] soils=new MeshRenderer[Farm.MaxBeds];
        Barrow majaBarrow;
        Transform worker, unit;
        Figure maja;
        Walker majaWalk;
        int goal=-1;
        float task, stride;

        static readonly string[] rowColors={Pine,Blue,"974548","6F568F","B0702C","4E7A3A","2F6F8F","A04B6A","7A5B34","54608F",
            "3E8E7E","B5533C","8A7A2E","5B4F9E","C0703A","3B7D4F","9E5A86","4C6B7A"};
        readonly Transform[] fieldPosts=new Transform[RowCount];

        // A packet of seeds on a stick marks the end of every field, like in a garden.
        void BuildFieldSign(int row)
        {
            var post=fieldPosts[row]=m.Group(root,"Pole "+(row+1),new Vector3(FieldLayout.Middle(row)+4.47f,0,FieldLayout.Z(row*3)));
            m.Can(post,0,.3f,0,.05f,.6f,Oak);
            var packet=m.Group(post,"Nasiona",new Vector3(0,.74f,0));
            packet.localRotation=Quaternion.Euler(0,row%2*18-9,5-row%3*5);
            m.Piece(packet,m.Bag,m.Paint(rowColors[row]),Vector3.zero,0,.52f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Round(packet,0,0,s*.088f,.23f,.23f,.03f,Milk);
                m.Piece(packet,m.Tuber,m.Paint("C4803A"),new Vector3(0,0,s*.1f),0,.17f).localRotation=Quaternion.Euler(0,0,s*28);
            }
        }

        // Each coloured layer of six plants shares a single mesh across the entire farm.
        enum Cluster { Leaves, Tips, Flowers, Petals, GrainA, GrainB }
        readonly Mesh[] clusters=new Mesh[6];
        MeshRenderer PlantLayer(Transform parent,Cluster layer,float x,float y,float z,float w,float h,float d,string tint)
        {
            var tr=m.Round(parent,x,y,z,1,1,1,tint);
            var filter=tr.GetComponent<MeshFilter>();
            int key=(int)layer;
            if(!clusters[key])
            {
                var parts=new CombineInstance[6];
                for(int j=0;j<parts.Length;j++)
                {
                    parts[j].mesh=filter.sharedMesh;
                    var point=new Vector3((j%3-1)*.61f,0,j<3?-.32f:.32f);
                    parts[j].transform=Matrix4x4.TRS(point,Quaternion.identity,new Vector3(w,h,d));
                }
                clusters[key]=new Mesh {name="Grządka "+layer};
                clusters[key].CombineMeshes(parts);
            }
            filter.sharedMesh=clusters[key];
            return tr.GetComponent<MeshRenderer>();
        }

        // Broad lower leaves and lighter young ones, one shared mesh for each layer.
        void Bush(Transform parent,Cluster layer)
        {
            int key=(int)layer;
            if(!clusters[key]) clusters[key]=layer==Cluster.Leaves?
                m.Foliage(15,.33f,.27f,.105f,0,"35642C","7DA544"):m.Foliage(8,.2f,.42f,.08f,.7f,"4B7F33","A2C255");
            m.Piece(parent,clusters[key],m.LeafPaint,Vector3.zero);
        }
        // Five-petalled flowers. Their paint follows the variety.
        MeshRenderer Bloom(Transform parent,Cluster layer,float height,float size,string tint)
        {
            int key=(int)layer;
            if(!clusters[key]) clusters[key]=m.Flowers(height,size,3);
            return m.Piece(parent,clusters[key],m.Paint(tint),Vector3.zero).GetComponent<MeshRenderer>();
        }

        void Field()
        {
            for(int row=0;row<RowCount;row++) BuildFieldSign(row);
            var ridge=m.Ridge(.52f,.088f,1.37f);
            for(int i=0;i<beds.Length;i++)
            {
                float x=FieldLayout.X(i),z=FieldLayout.Z(i);
                beds[i]=Hit(Kind.Plot,i,new Vector3(x,.08f,z),new Vector3(2.06f,.19f,1.53f));
                var t=beds[i].transform;
                Ground(new Vector3(x,.18f,z),new Vector3(2,.42f,1.4f),1);
                soils[i]=m.Box(t,0,.01f,0,2,.14f,1.45f,Wood).GetComponent<MeshRenderer>();
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(t,0,.047f,s*.753f,2.1f,.155f,.068f,Oak);
                    m.Box(t,0,.067f,s*.79f,.59f,.085f,.014f,rowColors[i/3]);
                    m.Box(t,s*1.022f,.047f,0,.068f,.155f,1.45f,Wood);
                }
                plants[i]=m.Group(t,"Ziemniaki",Vector3.up*.085f);
                for(int j=-1;j<=1;j++)
                {
                    fieldRows[i,j+1]=m.Piece(t,ridge,m.Paint("845132"),new Vector3(j*.61f,.074f,0),(i+j)%2*180).GetComponent<MeshRenderer>();
                }
                Bush(plants[i],Cluster.Leaves);
                Bush(plants[i],Cluster.Tips);
                Bloom(plants[i],Cluster.Flowers,.47f,.05f,i/3%3==0?Milk:i/3%3==1?"EDD4FF":"CB9AFA");
                sprinklers[i]=m.Group(t,"Zraszacz",new Vector3(.9f,.12f,.6f));
                m.Can(sprinklers[i],0,.23f,0,.049f,.46f,Blue);
                m.Box(sprinklers[i],0,.47f,0,.23f,.053f,.06f,Gold);
            }
        }
        void MakeWorker()
        {
            worker=m.Group(root,"Maja",new Vector3(f.workerX,0,f.workerZ));
            unit=m.Group(worker,"Rolniczka",Vector3.zero);
            maja=MakeFigure(unit,new Look {skin="E8A175",hair="7B4527",shirt="D8584A",cloth="2F7F9C",hat="F0BE55",woman=true});
            majaBarrow=MakeBarrow(worker);
            majaWalk=new Walker(worker,instance.valid);
            worker.gameObject.SetActive(f.owns[Farm.Worker]);
        }
        public void Work(float delta)
        {
            CrewView(delta);
            if(!f.owns[Farm.Worker] || delta<=0) return;
            if(!worker.gameObject.activeSelf) worker.gameObject.SetActive(true);
            int next=game.WorkerTarget();
            Vector3 dest=next>=0?FarmSpot(next).stand:f.workerPaused?worker.position:BySide(Round(Farm.Hires));
            float speed=(1+Mathf.Min(.6f,f.xp*.1f))*f.WorkerPace;
            if(next!=goal) { goal=next; task=0; }
            bool walking=majaWalk.Go(dest,.35f,2.35f*speed,delta);
            if(walking) stride+=delta*10;
            else if(next>=0)
            {
                var point=FarmSpot(next).look;
                point.y=worker.position.y;
                worker.LookAt(point);
                task+=delta*speed;
                if(task>=game.rules.machines[Farm.Worker].seconds)
                {
                    int load=f.workerLoad.count;
                    if(game.WorkerAction(next) && next>=Farm.MaxBeds) PourOut(BarrowTop(majaBarrow),next,load-f.workerLoad.count);
                    task=0;
                }
            }
            unit.localEulerAngles=Vector3.right*(task>0?18+Mathf.Sin(task*9)*13:0);
            Step(maja,walking,task>0,true,stride,task*9,delta);
            BarrowView(majaBarrow,true,f.workerLoad.count,f.BarrowSize(0),walking,next>=0 && next<Farm.MaxBeds,delta);
            f.workerX=worker.position.x; f.workerZ=worker.position.z;
        }
        public void Refresh(Camera cam,float delta)
        {
            AnimateDirt(delta);
            if(f.workshop || !lineShown) { lineShown=true; MachinesView(delta); LineView(delta); }
            LaneMotion(delta);
            StallView(delta);
            BoostsView(delta);
            HeirloomView(delta);
            MoundsView(delta);
            ChancesView(delta);
            DayCycle(cam);
            AmbienceView();
            blades.Rotate(0,0,delta*16);
            for(int row=0;row<RowCount;row++) SetVisible(fieldPosts[row],row*3<f.Area);
            for(int i=0;i<beds.Length;i++)
            {
                SetVisible(beds[i].transform,i<f.Area);
                SetVisible(overgrown[i],i>=f.Area);
                if(i>=f.Area) continue;
                Plot p=f.plots[i];
                var soil=m.Paint(p.soil==Soil.Grass?"7F8F42":p.soil==Soil.Dug?"A16843":p.soil==Soil.Planted?"965434":"5F3927");
                if(soils[i].sharedMaterial!=soil) soils[i].sharedMaterial=soil;
                SetVisible(plants[i],p.soil>=Soil.Planted);
                if(p.soil>=Soil.Planted)
                {
                    plants[i].localScale=Vector3.one*(.15f+.92f*p.growth);
                }
                SetVisible(sprinklers[i],f.owns[Farm.Sprinkler]);
            }
            ExtrasView(delta);
            GateView(delta);
            LandSignView();
        }
    }
}
