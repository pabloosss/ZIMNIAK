using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Six machines standing over one belt. Each has a crank for the player,
    // and a motor takes its place once it is bought.
    public sealed partial class Yard
    {
        static readonly string[] bodyColors={Blue,Gold,Red,"B9733C",Milk,"2E8577"};
        sealed class Machine
        {
            public Transform moving, still, crank, motor, pulley, handle, crown;
            public MeshRenderer lamp;
            public float run, phase, pulse, spin, turn;
            public int seen;
            public float drop;   // Metres above its place while a new machine comes down.
            public string light;
        }
        readonly Machine[] machines=new Machine[Farm.Machines];
        readonly Transform[] brushes=new Transform[2], jets=new Transform[6], drips=new Transform[8], peelBits=new Transform[7],
            bubbles=new Transform[20], flames=new Transform[6], steam=new Transform[6], grains=new Transform[18];
        readonly MeshRenderer[] grainPaint=new MeshRenderer[18];
        Transform cage, blade, rod, flywheel, bigShaker, filmRoll, press;
        MeshRenderer film, filmCore;
        // A machine grows an extra mechanism once it has been improved twice.
        const int ShownRank=3;
        int shownFlavor=-1;
        float nextFlavor;
        int handAt;
        float handTime;
        static float MachineX(int i) => BeltStart+Farm.Gate(i);

        void BuildMachines()
        {
            for(int i=0;i<Farm.Machines;i++)
            {
                float x=MachineX(i);
                var target=stations[i]=Hit(Kind.Station,i,new Vector3(x,.98f,BeltZ-.06f),new Vector3(1.56f,1.9f,1.42f),true);
                var machine=machines[i]=new Machine {seen=game.processed[i]};
                var t=machine.still=m.Group(root,"Maszyna "+(i+1),new Vector3(x,0,BeltZ));
                var g=machine.moving=m.Group(root,"Mechanizm "+(i+1),new Vector3(x,0,BeltZ));
                string body=bodyColors[i];
                // Skirt below the belt with the number of the machine.
                float wide=i==3?1.42f:1.16f;
                m.Box(t,0,.41f,-.52f,wide,.62f,.13f,body);
                m.Box(t,0,.74f,-.53f,wide+.05f,.05f,.17f,Milk);
                m.Box(t,0,.09f,-.52f,wide+.05f,.07f,.17f,Dark);
                m.Box(t,0,.41f,.52f,wide,.62f,.1f,body);
                m.Round(t,wide*.5f-.21f,.44f,-.585f,.3f,.3f,.06f,Milk);
                m.Sign(t,(i+1).ToString(),wide*.5f-.21f,.44f,-.625f,.24f,Dark);
                for(int s=-1;s<=1;s+=2) for(int j=0;j<2;j++) m.Round(t,s*(wide*.5f-.05f),.18f+.48f*j,-.59f,.035f,.035f,.025f,Tin);
                BuildSignboard(t,g,machine,i);
                BuildDrive(g,machine,i,wide);
                switch(i)
                {
                    case 0: BuildWasher(t,g); break;
                    case 1: BuildPeeler(t,g); break;
                    case 2: BuildSlicer(t,g); break;
                    case 3: BuildFryer(t,g); break;
                    case 4: BuildSalter(t,g); break;
                    default: BuildPacker(t,g); break;
                }
                m.Weld(t);
            }
            BuildPlaces();
            MachinesView(0);
        }

        void BuildSignboard(Transform t,Transform g,Machine machine,int i)
        {
            // Hangs over the machine on two arms and leans towards the player.
            for(int s=-1;s<=1;s+=2) m.Box(t,s*.45f,2.14f,.18f,.05f,.05f,.56f,Dark);
            var board=m.Group(t,"Tabliczka",new Vector3(0,2.2f,-.14f));
            board.localRotation=Quaternion.Euler(-13,0,0);
            m.Box(board,0,0,0,1.3f,.32f,.06f,Dark);
            for(int s=-1;s<=1;s+=2) m.Box(board,0,s*.18f,0,1.36f,.06f,.09f,bodyColors[i]);
            m.Sign(board,game.rules.recipes[i].station.ToUpperInvariant(),0,0,-.045f,.17f);
            machine.lamp=m.Round(g,.55f,2.5f,-.14f,.15f,.17f,.15f,Tin).GetComponent<MeshRenderer>();
            m.Can(t,.55f,2.42f,-.14f,.17f,.05f,Dark);
        }

        // A round rim, three spokes and a thick red handle that sticks out towards the player.
        const float WheelSize=.205f;
        static Mesh CrankWheel()
        {
            Color rim=Tone(Dark), spoke=Tone(Gold), grip=Tone("E2452F"), cap=Tone(Milk);
            var s=new Sculpt();
            var ring=new (float at,float radius,Color color)[13];
            for(int i=0;i<ring.Length;i++)
            {
                float a=(i*30-90)*Mathf.Deg2Rad;
                ring[i]=(.033f*Mathf.Sin(a),WheelSize+.033f*Mathf.Cos(a),rim);
            }
            s.Lathe(Vector3.zero,Vector3.back,28,ring);
            for(int j=0;j<3;j++)
            {
                float a=j*60*Mathf.Deg2Rad;
                var end=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*WheelSize;
                s.Tube(-end,end,.018f,.018f,8,spoke,spoke);
            }
            s.Lathe(Vector3.zero,Vector3.back,18,(-.06f,.046f,rim),(.026f,.052f,rim),(.026f,.052f,grip),(.042f,.047f,grip),(.053f,.03f,grip),(.056f,0,grip));
            s.Lathe(new Vector3(WheelSize,0,0),Vector3.back,16,(.02f,.02f,cap),(.05f,.02f,cap),(.05f,.034f,grip),(.062f,.043f,grip),(.12f,.046f,grip),(.15f,.04f,grip),(.164f,.026f,grip),(.168f,0,grip));
            return s.Build("Korba");
        }
        Mesh crankWheel;
        // The wheel with a handle, and the motor with a belt pulley in the same spot.
        // It is on the left, because the left hand turns it.
        void BuildDrive(Transform g,Machine machine,int i,float wide)
        {
            var at=new Vector3(-wide*.5f+.29f,.46f,-.62f);
            if(!crankWheel) crankWheel=m.Own(CrankWheel());
            var crank=machine.crank=m.Group(g,"Korba",at+Vector3.back*.05f);
            m.Piece(crank,crankWheel,m.ClayPaint,Vector3.zero);
            machine.handle=m.Group(crank,"Chwyt",new Vector3(WheelSize,0,-.11f));
            var motor=machine.motor=m.Group(g,"Silnik",at);
            m.Box(motor,0,-.03f,-.04f,.42f,.34f,.2f,"2F6E63");
            for(int j=-3;j<=3;j++) m.Box(motor,j*.055f,.0f,-.15f,.02f,.29f,.03f,Pine);
            m.Box(motor,0,-.23f,-.04f,.48f,.06f,.24f,Dark);
            m.Box(motor,0,.17f,-.04f,.2f,.09f,.14f,Gold);
            m.Weld(motor);
            var pulley=machine.pulley=m.Group(motor,"Koło pasowe",new Vector3(0,0,-.19f));
            m.Can(pulley,0,0,0,.24f,.045f,Dark).localEulerAngles=Vector3.right*90;
            for(int j=0;j<3;j++) m.Box(pulley,0,0,-.028f,.2f,.035f,.02f,Gold,j*60);
            m.Can(pulley,0,0,-.03f,.07f,.05f,Milk).localEulerAngles=Vector3.right*90;
            m.Weld(pulley);
            // Gear that appears with the third level of the line.
            var crown=machine.crown=m.Group(g,"Turbina",new Vector3(-wide*.5f+.13f,2.5f,.1f));
            for(int j=0;j<6;j++) m.Box(crown,0,0,0,.3f,.05f,.07f,j%2==0?Gold:Oak).localEulerAngles=Vector3.up*j*30;
            m.Can(crown,0,.05f,0,.12f,.12f,Red);
            m.Weld(crown);
        }

        void BuildWasher(Transform t,Transform g)
        {
            // A blue tunnel open to the front, with a glass tank of water on the roof.
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,s*.5f,1.27f,.44f,.12f,.86f,.16f,Blue);
                m.Box(t,s*.5f,1.27f,-.46f,.09f,.86f,.09f,Blue);
                m.Box(t,s*.5f,1.62f,0,.11f,.2f,1.0f,Milk);
            }
            m.Box(t,0,1.35f,.52f,1.0f,.8f,.05f,"71CAD0");
            m.Box(t,0,1.74f,0,1.16f,.1f,1.08f,Blue);
            m.Can(t,-.1f,1.93f,.18f,.5f,.3f,"71CAD0");
            m.Can(t,-.1f,2.09f,.18f,.54f,.05f,Milk);
            m.Can(t,-.1f,1.8f,.18f,.54f,.05f,Milk);
            m.Limb(t,new Vector3(.12f,1.95f,.2f),new Vector3(.4f,1.95f,.2f),.07f,Tin);
            m.Limb(t,new Vector3(.4f,1.97f,.2f),new Vector3(.4f,1.72f,.2f),.07f,Tin);
            // Overhead pipe with six nozzles.
            for(int s=-1;s<=1;s+=2)
            {
                var pipe=m.Can(t,s*.11f,1.62f,0,.06f,.92f,Tin);
                pipe.localEulerAngles=Vector3.right*90;
                for(int j=-1;j<=1;j++) m.Can(t,s*.11f,1.58f,j*.24f,.07f,.07f,Milk);
            }
            for(int j=0;j<jets.Length;j++) jets[j]=m.Can(g,(j<3?-1:1)*.11f,1.27f,(j%3-1)*.24f,.03f,.62f,"B6EDF4");
            for(int j=0;j<drips.Length;j++) drips[j]=m.Round(g,0,0,0,.035f,.035f,.035f,"B6EDF4");
            for(int s=0;s<2;s++)
            {
                var brush=brushes[s]=m.Group(g,"Szczotka",new Vector3(s==0?-.33f:.33f,1.17f,0));
                m.Can(brush,0,0,0,.1f,.84f,Dark).localEulerAngles=Vector3.right*90;
                for(int j=0;j<10;j++)
                    m.Box(brush,.095f*Mathf.Cos(j*Mathf.PI/5),.095f*Mathf.Sin(j*Mathf.PI/5),0,.13f,.035f,.76f,j%2==0?Milk:Gold,j*36);
                m.Weld(brush);
            }
        }

        void BuildPeeler(Transform t,Transform g)
        {
            // Rows travel through a turning cage of blades.
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,s*.5f,1.34f,.5f,.12f,.98f,.12f,Gold);
                m.Box(t,s*.5f,1.84f,.22f,.12f,.1f,.68f,Gold);
                m.Box(t,s*.5f,.99f,-.45f,.12f,.22f,.12f,Gold);
                m.Round(t,s*.5f,1.10f,-.36f,.09f,.14f,.14f,Dark);
                m.Round(t,s*.5f,1.10f,.36f,.09f,.14f,.14f,Dark);
            }
            m.Box(t,0,1.86f,.2f,1.12f,.07f,.3f,Oak);
            // Chute for the peels.
            m.Box(t,0,.80f,-.58f,.3f,.03f,.24f,Tin).localRotation=Quaternion.Euler(-28,0,0);
            cage=m.Group(g,"Bęben",new Vector3(0,1.3f,0));
            for(int s=-1;s<=1;s++) for(int j=0;j<18;j++)
            {
                float a=j*20*Mathf.Deg2Rad;
                var arc=m.Box(cage,s*.40f,.43f*Mathf.Sin(a),.43f*Mathf.Cos(a),s==0?.035f:.075f,.155f,.045f,s==0?Tin:"DF8343");
                arc.localRotation=Quaternion.Euler(-j*20,0,0);
            }
            for(int j=0;j<9;j++)
            {
                float a=j*40*Mathf.Deg2Rad;
                var bar=m.Box(cage,0,.41f*Mathf.Sin(a),.41f*Mathf.Cos(a),.82f,.022f,.05f,j%3==0?Gold:"CAE4EA");
                bar.localRotation=Quaternion.Euler(-j*40+24,0,0);
            }
            m.Weld(cage);
            for(int j=0;j<peelBits.Length;j++) peelBits[j]=m.Box(g,0,0,0,.09f,.012f,.03f,j%2==0?"B77A3C":"D9A15A");
        }

        void BuildSlicer(Transform t,Transform g)
        {
            // The front stays open, so the blade can be seen at work.
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,s*.3f-.05f,1.38f,.47f,.12f,1.06f,.12f,Red);
                m.Can(t,s*.13f-.05f,1.42f,-.45f,.035f,.94f,Tin);
            }
            m.Box(t,-.05f,1.5f,.47f,.5f,.5f,.04f,Dark);
            m.Box(t,-.05f,1.93f,0,.24f,.13f,1.06f,Red);
            m.Box(t,.27f,1.62f,.42f,.6f,.1f,.12f,Dark);
            m.Box(t,.0f,.915f,0,.05f,.03f,.8f,Oak);
            // The flywheel turns a rod that pushes the blade down once for every row.
            flywheel=m.Group(g,"Koło zamachowe",new Vector3(.33f,1.62f,-.42f));
            for(int j=0;j<16;j++)
            {
                float a=j*Mathf.PI/8;
                m.Box(flywheel,.27f*Mathf.Cos(a),.27f*Mathf.Sin(a),0,.06f,.112f,.07f,j%4==0?Gold:Dark,j*22.5f);
            }
            for(int j=0;j<3;j++) m.Box(flywheel,0,0,0,.5f,.045f,.04f,Milk,j*60);
            m.Can(flywheel,0,0,-.02f,.12f,.14f,Red).localEulerAngles=Vector3.right*90;
            m.Can(flywheel,0,-.17f,-.06f,.06f,.1f,Tin).localEulerAngles=Vector3.right*90;
            m.Weld(flywheel);
            rod=m.Box(g,0,0,-.47f,1,.045f,.035f,Tin);
            blade=m.Group(g,"Ostrze",new Vector3(-.05f,1.4f,0));
            m.Box(blade,0,.17f,0,.12f,.1f,.84f,Dark);
            m.Box(blade,0,0,0,.03f,.28f,.8f,"CAE4EA");
            m.Box(blade,0,-.145f,0,.014f,.03f,.8f,Milk);
            for(int j=-2;j<=2;j++) m.Box(blade,.045f,-.02f,j*.15f,.075f,.22f,.012f,"A5CBD3");
            m.Weld(blade);
        }

        static float FlameX(int j) => -.1f+.08f*j;
        void BuildFryer(Transform t,Transform g)
        {
            const string copper="B9733C", bright="D98E4E";
            // A copper trough around the belt, filled with oil.
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,0,.93f,s*.475f,1.42f,.2f,.06f,bright);
                m.Box(t,0,1.04f,s*.48f,1.48f,.04f,.1f,Milk);
                m.Box(t,s*.70f,1.52f,.45f,.08f,1.0f,.08f,Dark);
            }
            m.Box(t,0,.915f,0,1.36f,.03f,.9f,"E39727");
            m.Box(t,0,1.35f,.5f,1.3f,.66f,.04f,"5B6670");
            // Burner behind a grate.
            m.Box(t,.1f,.36f,-.595f,.48f,.32f,.03f,Dark);
            for(int j=0;j<5;j++) m.Box(t,-.1f+.1f*j,.36f,-.665f,.022f,.34f,.022f,Tin);
            m.Box(t,.1f,.54f,-.65f,.54f,.035f,.07f,bright);
            for(int j=0;j<flames.Length;j++) flames[j]=m.Round(g,FlameX(j),.3f,-.625f,.07f,.2f,.03f,j%2==0?"FFE9A8":"F28C28");
            // Hood with a chimney.
            for(int j=0;j<5;j++) m.Box(t,0,1.72f+.075f*j,.13f,1.4f-.2f*j,.08f,.98f-.13f*j,j%2==0?copper:bright);
            m.Can(t,0,2.95f,.13f,.34f,1.9f,bright);
            for(int j=0;j<4;j++) m.Can(t,0,2.2f+.45f*j,.13f,.38f,.05f,Dark);
            for(int j=0;j<bubbles.Length;j++) bubbles[j]=m.Round(g,0,0,0,.03f,.03f,.03f,j%3==0?"FFF2AB":"FFCC58");
            var cloud=new Sculpt();
            var white=new Color(1,1,1,0);
            for(int j=0;j<6;j++)
                cloud.Lump(new Vector3(.42f*Mathf.Cos(j*2.4f)*(j>0?1:0),.12f*(j%3),.36f*Mathf.Sin(j*2.4f)),Vector3.one*(.34f-.03f*j),6,9,Fade(white,.86f),white);
            var puff=m.Own(cloud.Build("Para"));
            for(int j=0;j<steam.Length;j++) steam[j]=m.Piece(g,puff,m.Paint("F7F3EA"),Vector3.zero,j*70,.1f,false);
        }

        void BuildSalter(Transform t,Transform g)
        {
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,s*.48f,1.44f,.4f,.09f,1.1f,.12f,Blue);
                m.Box(t,s*.48f,1.99f,.1f,.09f,.09f,.72f,Blue);
            }
            m.Box(t,0,1.99f,-.2f,1.05f,.1f,.1f,Blue);
            m.Box(t,0,1.35f,.48f,.9f,.05f,.05f,Tin);
            // A shaker as large as a bucket, upside down, swinging over the belt.
            bigShaker=m.Group(g,"Solniczka",new Vector3(0,1.95f,-.06f));
            m.Can(bigShaker,0,-.12f,0,.07f,.2f,Tin);
            m.Can(bigShaker,0,-.32f,0,.44f,.36f,Milk);
            m.Can(bigShaker,0,-.16f,0,.46f,.05f,Blue);
            m.Can(bigShaker,0,-.52f,0,.48f,.1f,Blue);
            m.Can(bigShaker,0,-.575f,0,.38f,.05f,Tin);
            m.Box(bigShaker,0,-.32f,-.215f,.27f,.18f,.03f,Dark);
            m.Weld(bigShaker);
            m.Sign(bigShaker,"SÓL",0,-.32f,-.24f,.13f);
            for(int j=0;j<grains.Length;j++)
            {
                grains[j]=m.Box(g,0,0,0,.02f,.02f,.02f,Milk);
                grainPaint[j]=grains[j].GetComponent<MeshRenderer>();
            }
            // Jars with spices for the flavoured packets.
            m.Box(t,0,1.62f,.5f,.88f,.04f,.2f,Oak);
            for(int j=0;j<4;j++)
            {
                m.Can(t,-.3f+.2f*j,1.72f,.5f,.13f,.16f,game.rules.flavors[j+1].color);
                m.Can(t,-.3f+.2f*j,1.82f,.5f,.14f,.04f,Milk);
            }
        }

        void BuildPacker(Transform t,Transform g)
        {
            const string teal="2E8577";
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,-.42f,1.5f,s*.47f,.07f,.9f,.06f,Tin);
                m.Box(t,s*.36f+.1f,1.4f,.49f,.12f,1.1f,.12f,teal);
            }
            m.Box(t,.1f,1.45f,.5f,.62f,.7f,.05f,"71CAD0");
            m.Can(t,.46f,1.44f,-.45f,.05f,1.04f,Tin);
            m.Box(t,.12f,1.97f,0,.66f,.09f,1.06f,Gold);
            m.Box(t,-.2f,1.93f,0,.5f,.05f,.96f,teal);
            // A roll of foil in the colour of the flavour, and the sheet that runs from it.
            filmRoll=m.Group(g,"Rolka folii",new Vector3(-.42f,1.74f,0));
            film=m.Can(filmRoll,0,0,0,.34f,.78f,Red).GetComponent<MeshRenderer>();
            film.transform.localEulerAngles=Vector3.right*90;
            m.Can(filmRoll,0,0,0,.1f,1.0f,Tin).localEulerAngles=Vector3.right*90;
            for(int j=0;j<2;j++) m.Box(filmRoll,0,0,-.41f,.24f,.035f,.02f,Milk,j*90);
            var sheet=m.Box(g,-.24f,1.42f,0,.018f,.56f,.7f,Red);
            sheet.localRotation=Quaternion.Euler(0,0,28);
            filmCore=sheet.GetComponent<MeshRenderer>();
            press=m.Group(g,"Prasa",new Vector3(.12f,1.5f,0));
            m.Box(press,0,0,0,.42f,.13f,.8f,Dark);
            m.Box(press,0,-.085f,0,.38f,.05f,.76f,"DF8343");
            for(int s=-1;s<=1;s+=2) m.Can(press,0,.3f,s*.24f,.07f,.5f,Tin);
            m.Weld(press);
        }

        // The crank follows the hand of the player.
        public void CrankPose(int i,float angle)
        {
            var machine=machines[i];
            machine.spin=Mathf.MoveTowardsAngle(machine.spin,angle,1400*Time.deltaTime);
            machine.turn=.25f;
            handAt=i;
            handTime=.3f;
        }
        public float Frying => machines[3].run;
        public Vector3 CrankHandle(int i) => machines[i].handle.position;

        // How a machine moves the pieces that pass through it.
        float RowLift(Row row)
        {
            float near=row.at-Farm.Gate(0);
            if(f.steps>0 && row.stage<=Stage.Washed && Mathf.Abs(near)<.45f)
                return .022f*machines[0].run*Mathf.Abs(Mathf.Sin(Time.time*17+row.at*9));
            near=Mathf.Abs(row.at-Farm.Gate(3));
            if(f.steps>3 && near<.66f) return .035f+.012f*Mathf.Sin(Time.time*7+row.at*8);
            return 0;
        }

        void MachinesView(float dt)
        {
            int jam=f.workshop?game.Bottleneck():-1;
            for(int i=0;i<Farm.Machines;i++)
            {
                var k=machines[i];
                bool owned=f.owns[i], stands=i<f.steps;
                SetVisible(k.still,stands);
                SetVisible(k.moving,stands);
                if(!stands) continue;
                if(k.drop>0) Land(k,dt);
                if(game.processed[i]!=k.seen) { k.seen=game.processed[i]; k.pulse=1; }
                float rate=owned?game.RowRate(i):1.6f;
                k.pulse=Mathf.Max(0,k.pulse-dt*Mathf.Max(2.6f,rate*2.2f));
                k.turn=Mathf.Max(0,k.turn-dt);
                bool busy=f.workshop && (owned && f.Waiting(i) || k.turn>0 || k.pulse>0);
                k.run=Mathf.MoveTowards(k.run,busy?1:0,dt*3.5f);
                k.phase+=dt*k.run*Mathf.Clamp(rate,.8f,4);
                SetVisible(k.crank,!owned);
                SetVisible(k.motor,owned);
                if(owned) k.pulley.localRotation=Quaternion.Euler(0,0,-k.phase*420);
                else k.crank.localRotation=Quaternion.Euler(0,0,-k.spin);
                int rank=owned?f.levels[Farm.Tuning]:0;
                SetVisible(k.crown,rank>=ShownRank);
                if(rank>=ShownRank) k.crown.localRotation=Quaternion.Euler(0,k.phase*300,0);
                string light=!f.workshop?Tin:i==jam?owned && f.Queue(i)<8?Gold:"F2553D":busy?"94F869":owned?Gold:Tin;
                if(light!=k.light) { k.light=light; k.lamp.sharedMaterial=m.Paint(light); }
            }
            PlacesView();
            if(f.steps>0) WasherView(machines[0]);
            if(f.steps>1) PeelerView(machines[1]);
            if(f.steps>2) SlicerView(machines[2]);
            if(f.steps>3) FryerView(machines[3]);
            if(f.steps>4) SalterView(machines[4]);
            if(f.steps>5) PackerView(machines[5]);
        }
        void WasherView(Machine k)
        {
            brushes[0].localRotation=Quaternion.Euler(0,0,-k.phase*400);
            brushes[1].localRotation=Quaternion.Euler(0,0,k.phase*400);
            bool wet=k.run>.05f;
            for(int j=0;j<jets.Length;j++)
            {
                SetVisible(jets[j],wet);
                if(!wet) continue;
                float w=.022f+.012f*Mathf.Sin(Time.time*31+j*2);
                jets[j].localScale=new Vector3(w,.31f*k.run,w);
                jets[j].localPosition=new Vector3((j<3?-1:1)*.11f,1.57f-.31f*k.run,(j%3-1)*.24f);
            }
            for(int j=0;j<drips.Length;j++)
            {
                SetVisible(drips[j],wet);
                if(!wet) continue;
                float t=Mathf.Repeat(Time.time*2.1f+j*.37f,1), a=j*2.4f;
                drips[j].localPosition=new Vector3(.12f*Mathf.Cos(a)+t*.24f*Mathf.Cos(a),.95f+.5f*t-.72f*t*t,(j%3-1)*.22f+t*.2f*Mathf.Sin(a));
                drips[j].localScale=Vector3.one*(.034f*(1-t)*k.run);
            }
        }
        void PeelerView(Machine k)
        {
            cage.localRotation=Quaternion.Euler(k.phase*190,0,0);
            bool on=k.run>.05f;
            for(int j=0;j<peelBits.Length;j++)
            {
                SetVisible(peelBits[j],on);
                if(!on) continue;
                float t=Mathf.Repeat(Time.time*1.5f+j*.143f,1);
                peelBits[j].localPosition=new Vector3(-.12f+.04f*j,1.0f+.16f*Mathf.Sin(t*2.6f)-.62f*t*t,-.34f-.42f*t);
                peelBits[j].localRotation=Quaternion.Euler(t*500,j*50,t*300);
                peelBits[j].localScale=new Vector3(.09f,.012f,.03f)*k.run;
            }
        }
        void SlicerView(Machine k)
        {
            // Bottom of the stroke at the moment a row is cut, then up and slowly down again.
            float ready=f.owns[2]?Mathf.Clamp01(f.work[2]):0;
            float want=k.pulse>0?180*(1-k.pulse):180+150*Mathf.SmoothStep(0,1,ready);
            k.spin=f.owns[2]?want:k.spin;
            float angle=want*Mathf.Deg2Rad;
            flywheel.localRotation=Quaternion.Euler(0,0,-want);
            var pin=new Vector3(.33f-.17f*Mathf.Sin(angle),1.62f-.17f*Mathf.Cos(angle),-.5f);
            float height=1.27f-.18f*Mathf.Cos(angle);
            blade.localPosition=new Vector3(-.05f,height,0);
            var end=new Vector3(-.05f,height+.17f,-.5f);
            var way=pin-end;
            rod.localPosition=(pin+end)*.5f;
            rod.localScale=new Vector3(way.magnitude,.045f,.035f);
            rod.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(way.y,way.x)*Mathf.Rad2Deg);
        }
        void FryerView(Machine k)
        {
            bool cooking=k.run>.03f || f.Queue(3)>0 && f.Waiting(3);
            for(int j=0;j<bubbles.Length;j++)
            {
                SetVisible(bubbles[j],cooking);
                if(!cooking) continue;
                float p=Mathf.Repeat(Time.time*(1.6f+j%3*.5f)+j*.17f,1), a=j*2.39f;
                bubbles[j].localPosition=new Vector3(.62f*Mathf.Cos(a)*Mathf.Sqrt((j+1f)/bubbles.Length),.93f+.03f*p,.38f*Mathf.Sin(a)*Mathf.Sqrt((j+1f)/bubbles.Length));
                bubbles[j].localScale=Vector3.one*(Mathf.Sin(Mathf.PI*p)*(.03f+.035f*k.run));
            }
            for(int j=0;j<flames.Length;j++)
            {
                float h=.07f+.17f*k.run*(.75f+.25f*Mathf.Sin(Time.time*(13+j)+j*2));
                SetVisible(flames[j],h>.01f);
                flames[j].localScale=new Vector3(.07f,h,.03f);
                flames[j].localPosition=new Vector3(FlameX(j),.23f+h*.5f,-.625f);
            }
            for(int j=0;j<steam.Length;j++)
            {
                SetVisible(steam[j],k.run>.1f);
                if(k.run<=.1f) continue;
                float t=Mathf.Repeat(Time.time*.55f+j/(float)steam.Length,1);
                steam[j].localPosition=new Vector3(.45f*Mathf.Sin(j*2.1f)*(1-t),1.08f+.62f*t,-.28f+.3f*t*Mathf.Cos(j*1.7f));
                steam[j].localScale=Vector3.one*((.09f+.12f*t)*Mathf.Sin(t*Mathf.PI)*k.run);
            }
        }
        void SalterView(Machine k)
        {
            // The line changes the flavour with every row. The colours follow at a calmer pace.
            if(shownFlavor!=f.flavor && Time.time>=nextFlavor)
            {
                nextFlavor=Time.time+1.6f;
                shownFlavor=f.flavor;
                string color=game.rules.flavors[f.flavor].color;
                foreach(var paint in grainPaint) paint.sharedMaterial=m.Paint(f.flavor==0?Milk:color);
                film.sharedMaterial=filmCore.sharedMaterial=m.Paint(color);
            }
            bigShaker.localRotation=Quaternion.Euler(6*k.run*Mathf.Sin(k.phase*9),0,17*k.run*Mathf.Sin(k.phase*13));
            bool on=k.run>.05f;
            for(int j=0;j<grains.Length;j++)
            {
                SetVisible(grains[j],on);
                if(!on) continue;
                float t=Mathf.Repeat(Time.time*2.4f+j*.231f,1), a=j*2.4f;
                grains[j].localPosition=new Vector3(Mathf.Cos(a)*(.05f+.16f*t)+.1f*Mathf.Sin(k.phase*13),1.36f-.42f*t*(.6f+.4f*t),-.06f+Mathf.Sin(a)*(.06f+.24f*t));
                grains[j].localScale=Vector3.one*(.02f*k.run);
                grains[j].localRotation=Quaternion.Euler(t*400,j*30,0);
            }
        }
        void PackerView(Machine k)
        {
            float ready=f.owns[5]?Mathf.Clamp01(f.work[5]):0;
            float down=k.pulse>0?k.pulse:.55f*ready*ready;
            press.localPosition=new Vector3(.12f,1.5f-.36f*Mathf.SmoothStep(0,1,down),0);
            filmRoll.localRotation=Quaternion.Euler(0,0,k.phase*150);
        }
    }
}
