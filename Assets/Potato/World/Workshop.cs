using UnityEngine;
using UnityEngine.AI;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        readonly Transform[] plants=new Transform[Farm.MaxBeds], sprinklers=new Transform[Farm.MaxBeds],
            tools=new Transform[6], motors=new Transform[6], belts=new Transform[5], rotors=new Transform[6];
        readonly MeshRenderer[] soils=new MeshRenderer[Farm.MaxBeds], indicators=new MeshRenderer[6];
        readonly Cargo.View[] goods=System.Array.ConvertAll(new int[6],i=>new Cargo.View());
        readonly Cargo.View inHands=new Cargo.View(), inTransit=new Cargo.View();
        readonly Transform[] steam=new Transform[6];
        Transform arms, pail, right, left, spade, knife, can, shaker, worker, workerPail, legL, legR, unit;
        NavMeshAgent agent;
        int goal=-1;
        float task, stride;

        static readonly string[] rowColors={Pine,Blue,"974548","6F568F","B0702C","4E7A3A","2F6F8F","A04B6A","7A5B34","54608F"};
        readonly TextMesh[,] varietySigns=new TextMesh[RowCount,2], yieldSigns=new TextMesh[RowCount,2];
        readonly MeshRenderer[] fieldLights=new MeshRenderer[Farm.MaxBeds];
        readonly int[] extraYield=new int[RowCount];
        readonly MeshRenderer[] blossoms=new MeshRenderer[Farm.MaxBeds];
        readonly Transform[] manualBadges=new Transform[RowCount];
        readonly Transform[] fieldPosts=new Transform[RowCount];
        readonly string[] displayedVariety=new string[RowCount];

        void BuildFieldSign(int row)
        {
            var post=fieldPosts[row]=m.Group(root,"Pole "+(row+1),new Vector3(FieldLayout.Middle(row)+4.47f,0,FieldLayout.Z(row*3)));
            m.Box(post,0,.27f,0,.103f,.54f,.103f,Wood);
            m.Box(post,0,.84f,0,1.14f,.67f,.086f,Dark);
            m.Box(post,0,1.054f,0,1.16f,.246f,.099f,rowColors[row]);
            m.Box(post,0,1.185f,0,1.22f,.054f,.137f,Oak);
            for(int face=0;face<2;face++)
            {
                var panel=m.Group(post,"Oznaczenie",Vector3.zero);
                panel.localRotation=Quaternion.Euler(0,face*180,0);
                m.Sign(panel,post.name,0,1.053f,-.054f,.171f);
                varietySigns[row,face]=m.Sign(panel,"",0,.806f,-.05f,.117f);
                yieldSigns[row,face]=m.Sign(panel,"",0,.616f,-.05f,.089f,Gold);
            }
            var badge=manualBadges[row]=m.Group(root,"Praca ręczna",post.TransformPoint(0,.387f,0));
            m.Box(badge,0,0,0,.85f,.198f,.119f,Gold);
            m.Sign(badge,"RĘCZNIE",0,0,-.064f,.122f,Dark);
            m.Sign(badge,"RĘCZNIE",0,0,.064f,.122f,Dark).transform.localRotation=Quaternion.Euler(0,180,0);
            // The three lamps follow the beds from west to east.
            for(int j=0;j<3;j++)
            {
                float side=(FieldLayout.X(row*3+j)-FieldLayout.Middle(row))/2.4f;
                fieldLights[row*3+j]=m.Round(post,side*.31f,1.246f,0,.127f,.104f,.127f,Tin).GetComponent<MeshRenderer>();
            }
        }

        void UpdateFieldSigns()
        {
            for(int row=0;row<RowCount;row++)
            {
                int i=row*3;
                bool active=i<f.Area;
                SetVisible(fieldPosts[row],active);
                SetVisible(manualBadges[row],active && !f.Automated(i));
                // The board previews the next planting. Existing plants retain their own variety.
                if(!active) continue;
                string variety=Farm.Cultivar(f.plantingPlan[row]);
                int bonus=f.levels[Farm.Compost];
                if(displayedVariety[row]!=variety || extraYield[row]!=bonus)
                {
                    displayedVariety[row]=variety;
                    extraYield[row]=bonus;
                    int count=Farm.BaseYield(f.plantingPlan[row])+bonus;
                    string hint="Plon "+count+"   •   Nawóz "+(count+1);
                    for(int face=0;face<2;face++)
                    {
                        varietySigns[row,face].text="Siew   "+variety;
                        yieldSigns[row,face].text=hint;
                    }
                }
                for(int j=i;j<i+3;j++)
                {
                    Soil stage=f.plots[j].soil;
                    var lamp=m.Paint(j>=f.Area?Dark:stage==Soil.Ripe?Gold:stage==Soil.Wet?"9BEC6C":
                        stage==Soil.Planted?"6FDBF8":Tin);
                    if(fieldLights[j].sharedMaterial!=lamp) fieldLights[j].sharedMaterial=lamp;
                }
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
                blossoms[i]=Bloom(plants[i],Cluster.Flowers,.47f,.05f,Milk);
                sprinklers[i]=m.Group(t,"Zraszacz",new Vector3(.9f,.12f,.6f));
                m.Can(sprinklers[i],0,.23f,0,.049f,.46f,Blue);
                m.Box(sprinklers[i],0,.47f,0,.23f,.053f,.06f,Gold);
            }
        }
        void Worktops()
        {
            for(int i=0;i<6;i++)
            {
                float x=-5+i*2;
                stations[i]=Hit(Kind.Station,i,new Vector3(x,.79f,5.96f),new Vector3(1.82f,1.58f,1.38f));
                // Keep the entire station easy to target, but let a thrown potato land on its top.
                var solid=stations[i].GetComponent<BoxCollider>();
                solid.isTrigger=true;
                solid.size=new Vector3(1.82f,1.8f,1.38f);
                solid.center=Vector3.up*.11f;
                var surface=stations[i].gameObject.AddComponent<BoxCollider>();
                surface.size=new Vector3(1.76f,1.03f,1.29f);
                surface.center=new Vector3(0,-.275f,0);
                var t=m.Group(set,"Stół",new Vector3(x,0,5.96f));
                m.Box(t,0,.5f,0,1.64f,.9f,1.17f,i%2==0?Pine:"236458");
                m.Box(t,0,.98f,0,1.76f,.096f,1.32f,Oak);
                m.Box(t,0,.69f,-.591f,1.54f,.042f,.04f,Milk);
                m.Sign(t,"0"+(i+1),0,.41f,-.61f,.3f);
                m.Box(t,0,1.76f,.53f,1.78f,.36f,.11f,Dark);
                m.Sign(t,game.rules.recipes[i].station.ToUpperInvariant(),0,1.76f,.46f,.196f);
                var basePos=new Vector3(x,1.03f,5.96f);
                var a=tools[i]=m.Group(root,"Ręcznie",basePos);
                switch(i)
                {
                    case 0:
                        m.Box(a,0,.04f,0,1.19f,.1f,.76f,Tin);
                        m.Box(a,0,.094f,0,1.04f,.02f,.62f,"71CAD0");
                        m.Can(a,-.42f,.31f,.39f,.08f,.62f,Tin);
                        m.Box(a,-.42f,.61f,.19f,.08f,.08f,.4f,Tin);
                        break;
                    case 1: case 2:
                        m.Box(a,0,.04f,0,1.18f,.08f,.77f,"F5CF81");
                        m.Box(a,.33f,.12f,-.25f,.31f,.062f,.068f,Dark);
                        m.Box(a,.032f,.12f,-.25f,.31f,.035f,.138f,Tin);
                        break;
                    case 3:
                        BuildFryer(a);
                        break;
                    case 4:
                        m.Can(a,0,.094f,0,.65f,.19f,Tin);
                        m.Can(a,0,.19f,0,.57f,.017f,Gold);
                        m.Can(a,-.54f,.195f,0,.22f,.39f,Milk);
                        m.Can(a,-.54f,.4f,0,.23f,.065f,Blue);
                        break;
                    case 5:
                        for(int j=0;j<5;j++) m.Box(a,-.51f,.025f+j*.044f,0,.4f,.04f,.51f,j%2==0?Red:Gold);
                        m.Box(a,.28f,.135f,0,.68f,.27f,.53f,Wood);
                        m.Box(a,.28f,.273f,0,.655f,.015f,.51f,Dark);
                        break;
                }
                var machine=motors[i]=m.Group(root,"Automat",basePos);
                var casing=machine.gameObject.AddComponent<BoxCollider>();
                casing.size=new Vector3(1.59f,.62f,1.065f);
                casing.center=Vector3.up*.31f;
                m.Box(machine,0,.31f,0,1.59f,.62f,1.06f,Tin);
                m.Box(machine,0,.59f,0,1.63f,.065f,1.1f,Gold);
                m.Box(machine,0,.33f,-.55f,1.46f,.44f,.055f,Dark);
                rotors[i]=m.Group(machine,"Napęd",new Vector3(-.26f,.33f,-.603f));
                for(int n=0;n<3;n++) m.Box(rotors[i],0,0,0,.36f,.046f,.06f,Milk,n*60);
                indicators[i]=m.Box(machine,.48f,.33f,-.597f,.18f,.18f,.028f,Leaf).GetComponent<MeshRenderer>();
                if(i==5) continue;
                belts[i]=m.Group(root,"Przenośnik",basePos+new Vector3(1,.57f,0));
                m.Box(belts[i],0,0,0,.52f,.105f,.76f,Dark);
                for(int j=-2;j<=2;j++) m.Box(belts[i],j*.098f,.055f,0,.049f,.034f,.72f,Tin);
            }
        }
        Transform Pail(Transform parent,Vector3 position)
        {
            var tr=m.Group(parent,"Wiadro",position);
            m.Can(tr,0,-.326f,0,.471f,.026f,Blue);
            m.Can(tr,0,-.313f,0,.435f,.008f,"16465C");
            for(int i=0;i<14;i++)
            {
                var wall=m.Group(tr,"Ścianka",Vector3.zero);
                wall.localRotation=Quaternion.Euler(0,i*360f/14,0);
                m.Box(wall,0,-.17f,.232f,.11f,.34f,.018f,i%2==0?Blue:"2F8194");
                m.Box(wall,0,0,.232f,.114f,.029f,.031f,Milk);
            }
            for(int s=-1;s<=1;s+=2) m.Box(tr,s*.233f,.082f,0,.026f,.26f,.03f,Tin);
            m.Box(tr,0,.217f,0,.5f,.03f,.032f,Wood);
            return tr;
        }
        // A half-closed hand around a handle that runs along the local Z axis.
        void Hand(Transform tr,float inner)
        {
            const string skin="EBAB76", light="F0B27F";
            m.Limb(tr,new Vector3(0,-.026f,-.09f),new Vector3(-inner*.05f,-.21f,-.36f),.104f,Pine);
            m.Limb(tr,new Vector3(0,-.014f,-.062f),new Vector3(-inner*.012f,-.05f,-.112f),.114f,Milk);
            m.Soft(tr,0,-.004f,-.045f,.076f,.066f,.09f,skin);
            m.Soft(tr,0,.004f,.004f,.104f,.068f,.112f,skin);
            for(int j=0;j<4;j++)
            {
                float x=(j-1.5f)*.0262f, reach=.006f-.0055f*Mathf.Abs(j-1.3f);
                m.Soft(tr,x,.014f,.056f+reach,.0285f,.034f,.062f,light);
                m.Soft(tr,x,-.004f,.085f+reach,.0265f,.05f,.031f,light);
                m.Soft(tr,x,-.027f,.071f+reach,.025f,.027f,.04f,skin);
            }
            m.Soft(tr,inner*.047f,.013f,-.004f,.042f,.04f,.066f,skin).localRotation=Quaternion.Euler(0,inner*24,0);
            m.Soft(tr,inner*.055f,.014f,.044f,.03f,.031f,.058f,light).localRotation=Quaternion.Euler(0,-inner*16,0);
        }
        public void Hands(Transform camera)
        {
            arms=m.Group(camera,"Ręce",Vector3.zero);
            for(int i=0;i<steam.Length;i++) steam[i]=m.Round(root,0,0,0,.06f,.06f,.06f,Milk);
            left=m.Group(arms,"Lewa",new Vector3(-.29f,-.17f,.64f));
            right=m.Group(arms,"Prawa",new Vector3(.32f,-.24f,.5f));
            foreach(var tr in new[]{left,right})
            {
                Hand(tr,tr==left?1:-1);
            }
            pail=Pail(left,Vector3.zero);
            pail.localRotation=Quaternion.Euler(-28,0,0);
            pail.localPosition=pail.localRotation*new Vector3(0,-.218f,.01f);
            bucket=Hit(Kind.Bucket,0,Vector3.zero,new Vector3(.54f,.58f,.54f),true);
            spade=m.Group(right,"Łopatka",Vector3.zero);
            m.Limb(spade,new Vector3(0,.02f,-.1f),new Vector3(0,.028f,.34f),.034f,Wood);
            m.Box(spade,0,.028f,.42f,.15f,.018f,.2f,Tin);
            m.Box(spade,0,.03f,.335f,.06f,.03f,.06f,Dark);
            knife=m.Group(right,"Nóż",Vector3.zero);
            m.Box(knife,0,0,.06f,.03f,.036f,.2f,Wood);
            m.Box(knife,0,.016f,.28f,.01f,.062f,.26f,Milk);
            can=m.Group(right,"Konewka",Vector3.zero);
            m.Can(can,0,-.02f,.2f,.27f,.24f,Pine);
            m.Box(can,-.07f,.032f,.42f,.069f,.066f,.32f,Pine).localEulerAngles=Vector3.left*28;
            shaker=m.Group(right,"Sól",Vector3.up*.05f);
            m.Can(shaker,0,0,0,.077f,.21f,Milk);
            m.Can(shaker,0,.117f,0,.081f,.04f,Blue);
        }
        public void Animate(Target aim,float progress,bool moving)
        {
            float wave=Mathf.Sin(progress*Mathf.PI);
            float chop=wave*Mathf.Sin(6*progress*Mathf.PI);
            arms.localPosition=Vector3.up*(moving?.012f*Mathf.Sin(Time.time*11):0);
            right.localPosition=new Vector3(.31f-wave*.18f,-.24f+wave*.09f+chop*.06f,.48f+wave*.18f);
            right.localRotation=Quaternion.Euler(13+chop*33,-23,wave*48);
            left.localPosition=new Vector3(-.3f+wave*.09f,-.167f+wave*.07f,.64f+wave*.13f);
            left.localRotation=Quaternion.Euler(wave*28,0,-wave*23);
            bool field=aim && aim.kind==Kind.Plot && !f.grip.Present;
            if(f.grip.Present)
            {
                right.localPosition=new Vector3(.226f,-.163f,.425f);
                right.localRotation=Quaternion.Euler(-13,-12,28);
            }
            bool water=field && f.plots[aim.index].soil==Soil.Planted;
            can.gameObject.SetActive(water);
            spade.gameObject.SetActive(field&&!water);
            knife.gameObject.SetActive(!f.grip.Present && aim && aim.kind==Kind.Station && (aim.index==1||aim.index==2) && !f.owns[aim.index]);
            shaker.gameObject.SetActive(!f.grip.Present && aim && aim.kind==Kind.Station && aim.index==4&&!f.owns[4]);
            bucket.gameObject.SetActive(!f.carrying);
            bucket.transform.position=new Vector3(f.bucketX,.29f,f.bucketZ);
            Transform carrier=f.carrying?left:bucket.transform;
            if(pail.parent!=carrier)
            {
                pail.SetParent(carrier,false);
                pail.localRotation=f.carrying?Quaternion.Euler(-28,0,0):Quaternion.identity;
                pail.localPosition=f.carrying?pail.localRotation*new Vector3(0,-.218f,.01f):Vector3.up*.065f;
            }
            Vector3 inPail=Vector3.up*.063f;
            if(intoPail && passTime>0) inPail=pail.InverseTransformPoint(Travel(pail.TransformPoint(inPail)));
            cargo.Show(inHands,f.hand,pail,inPail,.87f);
        }
        void Steam()
        {
            for(int i=0;i<steam.Length;i++)
            {
                Slot pan=f.slots[3];
                bool hot=!f.basketRaised && !pan.batch.Empty && !pan.Ready(3);
                steam[i].gameObject.SetActive(hot);
                if(!hot) continue;
                float t=Mathf.Repeat(pan.elapsed*1.35f+i*.167f,1);
                steam[i].position=new Vector3(1+.22f*Mathf.Cos(i), (f.owns[3]?1.8f:1.45f)+.53f*t,5.92f+Mathf.Sin(i)*.24f);
                steam[i].localScale=Vector3.one*(.07f*(1-t));
            }
        }
        void MakeWorker()
        {
            worker=m.Group(root,"Maja",new Vector3(f.workerX,0,f.workerZ));
            unit=m.Group(worker,"Rolniczka",Vector3.zero);
            legL=m.Group(unit,"L",new Vector3(-.115f,.73f,0));
            legR=m.Group(unit,"P",new Vector3(.115f,.73f,0));
            const string skin="E8A175", hair="643723", shirt="974548";
            foreach(var leg in new[]{legL,legR})
            {
                m.Can(leg,0,-.24f,0,.185f,.56f,Blue);
                m.Can(leg,0,-.5f,0,.2f,.09f,"2B6E85");
                m.Can(leg,0,-.58f,0,.165f,.24f,Dark);
                m.Soft(leg,0,-.665f,.05f,.18f,.13f,.32f,Dark);
            }
            m.Soft(unit,0,1.03f,0,.47f,.66f,.33f,shirt);
            m.Soft(unit,0,.83f,0,.455f,.36f,.34f,Blue);
            m.Box(unit,0,1.05f,.135f,.27f,.27f,.06f,Blue);
            m.Box(unit,0,1.0f,.168f,.14f,.1f,.02f,"2B6E85");
            m.Can(unit,0,1.3f,0,.13f,.14f,skin);
            m.Soft(unit,0,1.485f,.005f,.31f,.36f,.32f,skin);
            m.Soft(unit,0,1.535f,-.045f,.355f,.35f,.33f,hair);
            for(int s=-1;s<=1;s+=2)
            {
                m.Limb(unit,new Vector3(s*.115f,1.16f,.155f),new Vector3(s*.13f,1.29f,-.02f),.05f,Blue);
                m.Round(unit,s*.105f,1.15f,.168f,.035f,.035f,.02f,Gold);
                m.Round(unit,s*.063f,1.5f,.155f,.032f,.046f,.022f,Dark);
                m.Round(unit,s*.063f+.006f,1.51f,.165f,.009f,.012f,.008f,Milk);
                m.Soft(unit,s*.1f,1.445f,.135f,.06f,.035f,.03f,"E58C6C");
                // Two plaits over the shoulders.
                for(int j=0;j<4;j++) m.Soft(unit,s*(.165f+.008f*j),1.4f-.075f*j,.03f+.02f*j,.085f-.008f*j,.095f,.085f-.008f*j,hair);
                m.Can(unit,s*.19f,1.115f,.095f,.06f,.03f,Red);
                m.Limb(unit,new Vector3(s*.225f,1.22f,0),new Vector3(s*.285f,.99f,.06f),.125f,shirt);
                m.Soft(unit,s*.225f,1.225f,0,.17f,.16f,.17f,shirt);
                m.Limb(unit,new Vector3(s*.285f,1.0f,.055f),new Vector3(s*.3f,.83f,.2f),.085f,skin);
                m.Can(unit,s*.287f,.985f,.068f,.135f,.05f,Milk);
                m.Soft(unit,s*.302f,.805f,.225f,.095f,.1f,.11f,skin);
            }
            m.Soft(unit,0,1.46f,.172f,.04f,.045f,.045f,"E58C6C");
            // A smile: the corners of the mouth sit higher than its middle.
            for(int j=-2;j<=2;j++) m.Round(unit,j*.017f,1.392f+.0045f*j*j,.158f-.002f*j*j,.021f,.013f,.014f,Red);
            var hat=m.Group(unit,"Kapelusz",new Vector3(0,1.655f,-.02f));
            hat.localRotation=Quaternion.Euler(-7,0,0);
            m.Soft(hat,0,0,0,.72f,.06f,.7f,"DAA03A");
            m.Soft(hat,0,.06f,0,.37f,.3f,.36f,"DAA03A");
            m.Can(hat,0,.045f,0,.385f,.055f,Red);
            workerPail=Pail(unit,new Vector3(.31f,.59f,.33f));
            if(instance.valid && NavMesh.SamplePosition(worker.position,out var pt,3,NavMesh.AllAreas))
            {
                worker.position=pt.position;
                agent=worker.gameObject.AddComponent<NavMeshAgent>();
                agent.radius=.28f; agent.height=1.84f; agent.acceleration=12; agent.angularSpeed=420;
            }
            worker.gameObject.SetActive(f.owns[Farm.Worker]);
        }
        public void Work(float delta)
        {
            if(!f.owns[Farm.Worker]) return;
            if(!worker.gameObject.activeSelf) worker.gameObject.SetActive(true);
            int next=game.WorkerTarget();
            Vector3 dest=next==Farm.StoreJob?new Vector3(-6.55f,0,Handling.CellarZ(0)):next==Farm.WashJob?new Vector3(-5.6f,0,3.54f):next<0?worker.position:
                beds[next].transform.position+Vector3.back*1.44f;
            dest.y=0;
            float speed=(1+Mathf.Min(.6f,f.xp*.045f))*f.WorkerPace;
            bool nav=agent && agent.isOnNavMesh;
            if(next!=goal)
            {
                goal=next; task=0;
                if(nav)
                {
                    if(next<0) agent.ResetPath();
                    else agent.SetDestination(dest);
                }
            }
            bool walking=next>=0 && Vector3.Distance(worker.position,dest)>.39f;
            if(nav) agent.speed=2.35f*speed;
            if(walking)
            {
                if(!nav || (!agent.pathPending && agent.pathStatus!=NavMeshPathStatus.PathComplete))
                {
                    var p=Vector3.MoveTowards(worker.position,dest,delta*speed*2.35f);
                    worker.LookAt(dest);
                    if(nav) agent.Warp(p); else worker.position=p;
                }
                stride+=delta*10;
            }
            else if(next>=0)
            {
                var point=next==Farm.StoreJob?CellarMouth(0):next==Farm.WashJob?stations[0].transform.position:beds[next].transform.position;
                point.y=worker.position.y;
                worker.LookAt(point);
                task+=delta*speed;
                if(task>=game.rules.machines[Farm.Worker].seconds)
                {
                    var load=f.workerLoad;
                    if(game.WorkerAction(next) && next>=Farm.MaxBeds)
                    {
                        if(next==Farm.StoreJob) PourEffect(load,load.count);
                        else TransferEffect(load,true,workerPail.position,goods[0]);
                    }
                    task=0;
                }
            }
            unit.localEulerAngles=Vector3.right*(task>0?18+Mathf.Sin(task*9)*13:0);
            legL.localEulerAngles=Vector3.right*(walking?Mathf.Sin(stride)*28:0);
            legR.localEulerAngles=-legL.localEulerAngles;
            workerPail.gameObject.SetActive(!f.workerLoad.Empty);
            cargo.Show(inTransit,f.workerLoad,workerPail,Vector3.up*.06f);
            f.workerX=worker.position.x; f.workerZ=worker.position.z;
        }
        public void Refresh(Camera cam,float delta)
        {
            AnimateDirt(delta);
            FactoryView(delta);
            DayCycle(cam);
            AmbienceView();
            blades.Rotate(0,0,delta*16);
            UpdateFieldSigns();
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
                    int variety=p.variety;
                    var paint=m.Paint(variety==1?"EDD4FF":variety==2?"CB9AFA":Milk);
                    if(blossoms[i].sharedMaterial!=paint) blossoms[i].sharedMaterial=paint;
                    float h=variety==1?.88f:variety==2?1.14f:1;
                    plants[i].localScale=new Vector3(1,h,1)*(.15f+.92f*p.growth);
                }
                SetVisible(sprinklers[i],f.Automated(i) && f.owns[Farm.Sprinkler]);
            }
            for(int i=0;i<stations.Length;i++)
            {
                tools[i].gameObject.SetActive(!f.owns[i]);
                motors[i].gameObject.SetActive(f.owns[i]);
                if(i<5) belts[i].gameObject.SetActive(f.owns[i]&&f.owns[i+1]);
                var slot=f.slots[i];
                bool busy=!slot.batch.Empty && !slot.Ready(i);
                if(busy) rotors[i].Rotate(0,0,220*f.MachineRate(i)*delta);
                indicators[i].sharedMaterial=m.Paint(busy?Gold:slot.batch.Empty?Pine:"9BEC6C");
                float h=f.owns[i]?1.7f:1.425f;
                float bob=busy?.028f*Mathf.Sin(Time.time*12):0;
                var at=new Vector3(-5+2*i+slot.belt*2,h+bob,5.92f);
                if(passView==goods[i] && passTime>0) at=Travel(at);
                cargo.Show(goods[i],slot.batch,root,at);
                if(i==3 && busy)
                    cargo.Tint(goods[i],slot.elapsed<Farm.Perfect?"FFE39D":
                        slot.elapsed<=Farm.Burn || f.owns[i]?Gold:"934326");
            }
            ExtrasView(delta);
            GateView(delta);
            LandSignView();
            StockVisuals(delta);
            FryVisual(delta);
            Steam();
        }
    }
}
