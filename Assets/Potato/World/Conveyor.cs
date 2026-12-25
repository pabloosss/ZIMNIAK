using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The belt from the hopper to the crate of packets, and everything that rides on it.
    public sealed partial class Yard
    {
        const float BeltZ=5.9f, BeltTop=.9f, SlatStep=.115f;
        const float BeltStart=Handling.BeltStart, BeltEnd=BeltStart+Farm.Length;
        static Vector3 OnBelt(float at) => new Vector3(BeltStart+at,BeltTop,BeltZ);

        sealed class RowView
        {
            public Transform root;
            public MeshFilter body, trim;
            public MeshRenderer bodyPaint, trimPaint;
            public int key=-1;
            public string color;
        }
        public Target hopper, outbox, prize;
        readonly List<RowView> rows=new List<RowView>();
        readonly RowView[] falling=new RowView[4];
        readonly Row[] fallen=new Row[4];
        readonly float[] fallTime=new float[4];
        readonly Mesh[,] portions=new Mesh[(int)Stage.Packed+1,Farm.MaxRow+1], trims=new Mesh[(int)Stage.Packed+1,Farm.MaxRow+1];
        readonly Transform[] drums=new Transform[2], lifted=new Transform[9], sparks=new Transform[14];
        readonly Cargo.View outView=new Cargo.View();
        Transform slats, heap, elevator, gaugeNeedle, prizeModel;
        MeshRenderer elevatorLamp;
        TextMesh hopperText, outboxText, gaugeText;
        int shownHopper=-1, shownOutbox=-1, shownBoost=-1, seenDelivered, nextFall;
        bool lineShown;
        float beltShift, beltPace, heapHeight, hopperKnock, outboxKnock, sparkTime;
        Vector3 sparkFrom;

        void BuildConveyor()
        {
            Wall(0,.45f,BeltZ,13.1f,.9f,1.02f);
            // Frame of the belt. The slats are one mesh that slides by a single step and starts again.
            float middle=(BeltStart+BeltEnd)*.5f, length=Farm.Length;
            m.Box(set,middle,.76f,BeltZ,length+.16f,.1f,.66f,Dark);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(set,middle,.85f,BeltZ+s*.425f,length+.34f,.17f,.07f,Gold);
                m.Box(set,middle,.945f,BeltZ+s*.425f,length+.36f,.035f,.09f,Milk);
                for(int i=0;i<=6;i++)
                    m.Box(set,BeltStart+.12f+i*(length-.24f)/6,.39f,BeltZ+s*.4f,.09f,.78f,.09f,Dark);
                m.Box(set,middle,.2f,BeltZ+s*.4f,length-.2f,.05f,.05f,Tin);
            }
            slats=m.Group(root,"Taśma",new Vector3(BeltStart,.872f,BeltZ));
            int count=Mathf.RoundToInt(length/SlatStep);
            for(int i=0;i<count;i++) m.Box(slats,(i+.5f)*SlatStep,0,0,SlatStep-.018f,.045f,.76f,i%8==0?"4B5F69":"3E4C55");
            m.Weld(slats);
            for(int i=0;i<2;i++)
            {
                var drum=drums[i]=m.Group(root,"Walec",new Vector3(i==0?BeltStart:BeltEnd,.80f,BeltZ));
                m.Can(drum,0,0,0,.18f,.76f,Tin).localEulerAngles=Vector3.right*90;
                for(int j=0;j<3;j++) m.Box(drum,0,0,0,.19f,.03f,.74f,Dark,j*60);
                m.Weld(drum);
            }
            BuildFloor();
            BuildHopper();
            BuildOutbox();
            BuildElevator();
            BuildGauge();
            // Every row the belt can carry, ready before the game starts.
            for(int stage=0;stage<=(int)Stage.Packed;stage++) for(int size=1;size<=Farm.MaxRow;size++)
            {
                Portion(stage,size,false);
                if(stage>=(int)Stage.Salted) Portion(stage,size,true);
            }
            for(int i=0;i<falling.Length;i++) falling[i]=NewRow();
            for(int i=0;i<sparks.Length;i++)
            {
                sparks[i]=m.Round(root,0,0,0,.05f,.05f,.05f,i%3==0?"FFE9A8":Gold);
                sparks[i].gameObject.SetActive(false);
            }
            prize=Hit(Kind.Prize,0,Vector3.zero,new Vector3(.5f,.5f,.6f),true);
            prizeModel=m.Group(prize.transform,"Rekordowa bulwa",Vector3.zero);
            m.Soft(prizeModel,0,0,0,.36f,.27f,.29f,"FFCF5C");
            m.Soft(prizeModel,.1f,.04f,.02f,.19f,.21f,.23f,"FFCF5C");
            for(int i=0;i<5;i++)
            {
                float a=i*2.39f;
                m.Round(prizeModel,.15f*Mathf.Cos(a),.05f+.02f*i,.12f*Mathf.Sin(a),.03f,.02f,.03f,"B66B32");
            }
            m.Weld(prizeModel);
            SetVisible(prize.transform,false);
            seenDelivered=game.Delivered;
        }

        void BuildFloor()
        {
            for(int i=0;i<24;i++) for(int j=0;j<8;j++)
                m.Box(set,-6.95f+i*.605f,.042f,3.16f+j*.6f,.595f,.02f,.59f,(i+j)%2==0?"C9BFA8":"8FA39B");
            // A striped line marks how close to the machines one may stand.
            for(int i=0;i<44;i++)
                m.Box(set,-6.62f+i*.3f,.058f,4.86f,.14f,.012f,.1f,i%2==0?Gold:Dark);
            // Supplies along the back wall.
            for(int i=0;i<3;i++)
            {
                m.Soft(set,-3.65f+.03f*i,.24f+.36f*i,7.06f,.62f-.05f*i,.42f,.5f,i%2==0?"EFE2C6":"D9C49A");
                m.Can(set,2.15f+.42f*i,.36f,7.1f,.38f,.68f,i==1?Gold:"5B6670");
                m.Can(set,2.15f+.42f*i,.71f,7.1f,.4f,.04f,Dark);
                m.Can(set,5.35f+.3f*i,.36f,7.1f,.27f,.66f,i==0?Red:i==1?Gold:Blue);
                m.Can(set,5.35f+.3f*i,.36f,7.1f,.09f,.72f,Milk);
            }
            for(int i=0;i<2;i++)
            {
                var pipe=m.Can(set,0,1.27f+.13f*i,7.36f,.07f,13.8f,i==0?Tin:Blue);
                pipe.localEulerAngles=Vector3.forward*90;
                for(int j=-3;j<=3;j++) m.Box(set,j*2.05f,1.335f,7.4f,.06f,.3f,.1f,Dark);
            }
        }

        void BuildHopper()
        {
            var at=new Vector3(Handling.HopperX,0,BeltZ);
            hopper=Hit(Kind.Hopper,0,at+Vector3.up*.75f,new Vector3(1.24f,1.5f,1.36f),true);
            var t=m.Group(set,"Lej",at);
            for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2) m.Box(t,x*.46f,.5f,z*.52f,.09f,1,.09f,Dark);
            m.Box(t,0,.83f,0,.8f,.12f,.86f,Blue);
            // Four sloping walls, each made of three planks.
            for(int side=0;side<4;side++)
            {
                var wall=m.Group(t,"Ścianka",Vector3.zero);
                wall.localRotation=Quaternion.Euler(0,side*90,0);
                float reach=side%2==0?.6f:.53f, wide=side%2==0?1.06f:1.2f;
                for(int j=0;j<3;j++)
                {
                    var plank=m.Box(wall,0,.93f+.14f*j,-reach+.13f-.055f*j,wide-.2f+.09f*j,.165f,.05f,j==1?"E9B95C":Gold);
                    plank.localRotation=Quaternion.Euler(-21,0,0);
                }
                m.Box(wall,0,Handling.HopperLip,-reach-.02f,wide+.12f,.07f,.09f,Milk);
            }
            m.Box(t,0,1.02f,-.655f,.86f,.3f,.05f,Dark).localRotation=Quaternion.Euler(-14,0,0);
            var label=m.Group(root,"Napis leja",at+new Vector3(0,1.02f,-.70f));
            label.localRotation=Quaternion.Euler(-14,0,0);
            m.Sign(label,"LEJ",0,.065f,0,.15f);
            hopperText=m.Sign(label,"",0,-.07f,0,.115f,Gold);
            // The spout meets the first slats of the belt.
            m.Box(t,.52f,.99f,0,.34f,.05f,.62f,Tin,-18);
            var pile=new Sculpt();
            for(int i=0;i<46;i++)
            {
                float a=i*2.39996f, r=.074f*Mathf.Sqrt(i), dome=.17f-.33f*r*r/.25f*.5f;
                float light=.86f+.24f*Hash(i,3);
                var tone=new Color(light,light,light,0);
                pile.Lump(new Vector3(Mathf.Cos(a)*r,dome+.02f*Hash(i,8),Mathf.Sin(a)*r*1.04f),
                    new Vector3(.082f+.02f*Hash(i,1),.066f,.07f+.018f*Hash(i,2)),6,8,Fade(tone,.8f),tone,.05f,i);
            }
            heap=m.Piece(root,m.Own(pile.Build("Zasyp")),m.Paint("C4803A"),at);
        }

        void BuildOutbox()
        {
            var at=new Vector3(Handling.OutboxX,0,BeltZ);
            outbox=Hit(Kind.Outbox,0,at+Vector3.up*.55f,new Vector3(1.12f,1.1f,1.3f),true);
            var t=m.Group(set,"Skrzynia paczek",at);
            m.Box(t,0,.06f,0,1,.12f,1.14f,"5A4135");
            m.Box(t,0,.16f,0,.94f,.05f,1.08f,Wood);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<3;j++)
                {
                    m.Box(t,0,.25f+.14f*j,s*.54f,.98f,.13f,.045f,j%2==0?Pine:"2E8577");
                    m.Box(t,s*.47f,.25f+.14f*j,0,.045f,.13f,1.1f,j%2==0?Pine:"2E8577");
                }
                m.Box(t,0,.625f,s*.54f,1.04f,.045f,.08f,Gold);
                m.Box(t,s*.47f,.625f,0,.08f,.045f,1.12f,Gold);
            }
            // Packets slide down from the belt.
            m.Box(t,-.5f,.78f,0,.34f,.035f,.7f,Tin,-32);
            var label=m.Group(root,"Napis skrzyni",at+new Vector3(-.12f,.39f,-.585f));
            m.Box(label,0,0,.012f,.66f,.3f,.03f,Dark);
            m.Sign(label,"PACZKI",0,.065f,-.01f,.12f);
            outboxText=m.Sign(label,"",0,-.065f,-.01f,.12f,Gold);
        }

        // Carries potatoes from the store by the field straight into the hopper.
        Vector3 Lift(float t)
        {
            Vector3 from=CellarMouth(0)+Vector3.up*.1f, to=new Vector3(Handling.HopperX,1.72f,BeltZ-.42f);
            return Vector3.Lerp(from,to,t)+Vector3.up*(.86f*Mathf.Sin(Mathf.PI*t));
        }
        void BuildElevator()
        {
            elevator=m.Group(root,"Podajnik do leja",Vector3.zero);
            const int parts=14;
            for(int j=0;j<parts;j++)
            {
                Vector3 a=Lift(j/(float)parts), b=Lift((j+1f)/parts);
                float length=(b-a).magnitude;
                var rail=m.Group(elevator,"Odcinek",(a+b)*.5f);
                rail.rotation=Quaternion.LookRotation(b-a);
                m.Box(rail,0,-.05f,0,.36f,.04f,length+.03f,"3E4C55");
                for(int s=-1;s<=1;s+=2) m.Box(rail,.19f*s,0,0,.035f,.13f,length+.04f,j%2==0?Gold:Milk);
            }
            m.Weld(elevator);
            for(int i=0;i<lifted.Length;i++)
                lifted[i]=m.Soft(elevator,0,0,0,.19f,.145f,.155f,i%2==0?"B66B32":"C4803A");
            elevatorLamp=m.Round(elevator,Handling.HopperX,1.95f,BeltZ-.42f,.12f,.12f,.12f,Gold).GetComponent<MeshRenderer>();
        }

        // Momentum of the whole line, large enough to read from the entrance.
        void BuildGauge()
        {
            var t=m.Group(root,"Rozpęd",new Vector3(-2,3.72f,7.3f));
            m.Can(t,0,0,.02f,1.24f,.08f,Dark).localEulerAngles=Vector3.right*90;
            m.Can(t,0,0,-.03f,1.1f,.06f,Milk).localEulerAngles=Vector3.right*90;
            for(int i=0;i<=10;i++)
            {
                float a=(200-22*i)*Mathf.Deg2Rad;
                m.Box(t,.44f*Mathf.Cos(a),.44f*Mathf.Sin(a),-.07f,.12f,.06f,.02f,i<4?Tin:i<8?Gold:Leaf,200-22*i);
            }
            m.Weld(t);
            m.Sign(t,"ROZPĘD",0,-.3f,-.08f,.15f,Dark);
            gaugeText=m.Sign(t,"",0,-.15f,-.08f,.17f,Red);
            gaugeNeedle=m.Group(t,"Wskazówka",new Vector3(0,0,-.09f));
            m.Box(gaugeNeedle,.17f,0,0,.4f,.035f,.02f,Red);
            m.Round(gaugeNeedle,0,0,0,.12f,.12f,.04f,Dark);
        }

        // One mesh for a whole row of the same product, wide enough for the belt.
        Mesh Portion(int stage,int count,bool trim)
        {
            var store=trim?trims:portions;
            if(store[stage,count]) return store[stage,count];
            var s=new Sculpt();
            float gap=Mathf.Min(.25f,.68f/count), size=Mathf.Min(1,.4f+gap*2.7f);
            Color white=new Color(1,1,1,0), shaded=new Color(.8f,.78f,.76f,0);
            for(int i=0;i<count;i++)
            {
                float z=(i-(count-1)*.5f)*gap, x=.022f*((i*7)%3-1);
                float light=.92f+.14f*Hash(i,count);
                var top=Fade(white,light);
                if(stage<=(int)Stage.Peeled)
                    s.Lump(new Vector3(0,0,z),new Vector3(.082f,.068f,.074f)*size,8,12,Fade(shaded,light),top,.045f,i*1.7f);
                else if(stage<(int)Stage.Packed)
                    for(int j=0;j<5;j++)
                    {
                        // A loose fan of chips. Extra pieces lie on top as grains of salt.
                        float a=j*2.4f+i;
                        var at=new Vector3(x+.03f*Mathf.Cos(a),.012f+.017f*j,z+.022f*Mathf.Sin(a))*1;
                        if(trim) s.Lump(at+new Vector3(.02f*Mathf.Sin(a*3),.02f,.02f*Mathf.Cos(a*5)),Vector3.one*.0085f,3,5,white,white);
                        else s.Lump(at,new Vector3(.082f,.0105f,.07f)*size,5,12,shaded,Fade(white,.94f+.04f*j),.06f,a);
                    }
                else if(trim)
                {
                    s.Lump(new Vector3(-.004f,.091f*size,z),new Vector3(.052f,.012f,.05f)*size,5,12,white,white);
                    for(int e=-1;e<=1;e+=2)
                        s.Append(new Sculpt(m.Block(.022f,.02f,.17f)),Matrix4x4.TRS(new Vector3(e*.112f*size,.036f*size,z),Quaternion.identity,new Vector3(.022f,.02f,.17f)*size),1,Vector2.zero,false);
                }
                else
                {
                    // A pillow with two flat seams.
                    s.Lump(new Vector3(0,.047f*size,z),new Vector3(.1f,.05f,.092f)*size,8,14,shaded,white,.05f,2);
                    s.Append(new Sculpt(m.Block(.21f,.055f,.165f)),Matrix4x4.TRS(new Vector3(0,.036f*size,z),Quaternion.identity,new Vector3(.21f,.055f,.165f)*size),1,Vector2.zero,false);
                }
            }
            return store[stage,count]=m.Own(s.Build("Rząd "+(Stage)stage));
        }
        string RowColor(Stage stage,int flavor) =>
            stage==Stage.Raw?"B66B32":stage==Stage.Washed?"E8AF59":stage==Stage.Peeled?"FFE8A1":stage==Stage.Sliced?"FFE39D":
            stage==Stage.Fried?Gold:stage==Stage.Salted?flavor==0?"FFD772":game.rules.flavors[flavor].color:game.rules.flavors[flavor].color;
        RowView NewRow()
        {
            var v=new RowView {root=m.Group(root,"Rząd",Vector3.zero)};
            var body=m.Piece(v.root,Portion(0,2,false),m.Paint(Oak),Vector3.zero);
            var trim=m.Piece(v.root,Portion((int)Stage.Packed,2,true),m.Paint(Gold),Vector3.zero,0,1,false);
            v.body=body.GetComponent<MeshFilter>(); v.bodyPaint=body.GetComponent<MeshRenderer>();
            v.trim=trim.GetComponent<MeshFilter>(); v.trimPaint=trim.GetComponent<MeshRenderer>();
            v.root.gameObject.SetActive(false);
            return v;
        }
        void Dress(RowView v,Row row)
        {
            int key=((int)row.stage*8+row.count)*8+row.flavor;
            if(v.key==key) return;
            v.key=key;
            int stage=(int)row.stage;
            v.body.sharedMesh=Portion(stage,row.count,false);
            v.color=RowColor(row.stage,row.flavor);
            v.bodyPaint.sharedMaterial=m.Paint(v.color);
            bool extra=row.stage>=Stage.Salted;
            v.trim.gameObject.SetActive(extra);
            if(!extra) return;
            v.trim.sharedMesh=Portion(stage,row.count,true);
            v.trimPaint.sharedMaterial=m.Paint(Milk);
        }

        void LineView(float dt)
        {
            bool open=f.workshop, moving=open && (f.line.Count>0 || f.hopper>0);
            beltPace=Mathf.MoveTowards(beltPace,moving?f.BeltSpeed:0,dt*2.5f);
            beltShift=Mathf.Repeat(beltShift+beltPace*dt,SlatStep*8);
            slats.localPosition=new Vector3(BeltStart+Mathf.Repeat(beltShift,SlatStep),.872f,BeltZ);
            foreach(var drum in drums) drum.Rotate(0,0,-beltPace*dt/.1f*Mathf.Rad2Deg);

            while(rows.Count<f.line.Count) rows.Add(NewRow());
            int prizeRow=-1;
            for(int i=0;i<rows.Count;i++)
            {
                var v=rows[i];
                bool shown=i<f.line.Count;
                if(v.root.gameObject.activeSelf!=shown) v.root.gameObject.SetActive(shown);
                if(!shown) continue;
                var row=f.line[i];
                if(row.prize) prizeRow=i;
                Dress(v,row);
                Vector3 at=OnBelt(row.at);
                if(row.stage<=Stage.Peeled)
                {
                    // Whole potatoes roll along. Under water they also bob up and down.
                    at.y+=.068f;
                    v.root.localRotation=Quaternion.Euler(0,0,-row.at/.3f*Mathf.Rad2Deg);
                }
                else
                {
                    at.y+=.008f;
                    v.root.localRotation=Quaternion.identity;
                }
                at.y+=RowLift(row);
                v.root.localPosition=at;
            }

            SetVisible(prize.transform,prizeRow>=0);
            if(prizeRow>=0)
            {
                float swing=Time.time*3;
                prize.transform.localPosition=OnBelt(f.line[prizeRow].at)+Vector3.up*(.30f+.025f*Mathf.Sin(swing));
                prizeModel.localRotation=Quaternion.Euler(6*Mathf.Sin(swing*.7f),Time.time*70%360,0);
                if(Sparkling<=0 && Time.time-lastTwinkle>.9f) { lastTwinkle=Time.time; Sparkle(prize.transform.position,.45f); }
            }
            Falling(dt);
            HopperView(dt);
            OutboxView(dt);
            ElevatorView();
            Sparks(dt);
            int boost=Mathf.RoundToInt(30*f.momentum);
            gaugeNeedle.localRotation=Quaternion.Euler(0,0,200-220*f.momentum+(beltPace>0?1.5f*Mathf.Sin(Time.time*21)*f.momentum:0));
            if(boost==shownBoost) return;
            shownBoost=boost;
            gaugeText.text="+"+boost+"%";
        }

        // Packets that have just left the belt drop into the crate.
        void Falling(float dt)
        {
            if(game.Delivered!=seenDelivered)
            {
                int count=Mathf.Clamp(game.Delivered-seenDelivered,1,f.RowSize);
                seenDelivered=game.Delivered;
                fallen[nextFall]=new Row {stage=Stage.Packed,count=count,flavor=f.outFlavor};
                fallTime[nextFall]=.34f;
                nextFall=(nextFall+1)%falling.Length;
            }
            for(int i=0;i<falling.Length;i++)
            {
                var v=falling[i];
                bool shown=fallTime[i]>0;
                if(v.root.gameObject.activeSelf!=shown) v.root.gameObject.SetActive(shown);
                if(!shown) continue;
                fallTime[i]-=dt;
                float t=1-Mathf.Clamp01(fallTime[i]/.34f);
                Dress(v,fallen[i]);
                v.root.localPosition=Vector3.Lerp(OnBelt(Farm.Length),new Vector3(Handling.OutboxX-.1f,.42f,BeltZ),t)+Vector3.up*(.16f*Mathf.Sin(t*Mathf.PI*.9f));
                v.root.localRotation=Quaternion.Euler(0,0,-150*t);
                if(fallTime[i]<=0) outboxKnock=1;
            }
        }
        void HopperView(float dt)
        {
            hopperKnock=Mathf.Max(0,hopperKnock-dt*3.2f);
            float full=(float)f.hopper/f.HopperLimit;
            heapHeight=Mathf.MoveTowards(heapHeight,full,dt*1.6f);
            SetVisible(heap,f.hopper>0);
            float width=.62f+.42f*heapHeight;
            heap.localScale=new Vector3(width,.7f+.35f*heapHeight+.16f*Mathf.Sin(hopperKnock*Mathf.PI),width);
            heap.localPosition=new Vector3(Handling.HopperX,.95f+.2f*heapHeight,BeltZ);
            int key=f.hopper*1000+f.HopperLimit;
            if(key==shownHopper) return;
            shownHopper=key;
            hopperText.text=f.hopper==0?"wsyp ziemniaki":f.hopper+" / "+f.HopperLimit;
        }
        void OutboxView(float dt)
        {
            outboxKnock=Mathf.Max(0,outboxKnock-dt*4);
            cargo.Show(outView,f.Outbox,root,new Vector3(Handling.OutboxX,.2f-.02f*Mathf.Sin(outboxKnock*Mathf.PI),BeltZ),1.18f);
            if(f.outCount==shownOutbox) return;
            shownOutbox=f.outCount;
            outboxText.text=f.outCount==Farm.Capacity?"pełna":f.outCount+" / "+Farm.Capacity;
        }
        void ElevatorView()
        {
            bool owned=f.workshop && f.owns[Farm.Intake];
            SetVisible(elevator,owned);
            if(!owned) return;
            bool run=f.autoIntake && f.intakeTimer>0;
            elevatorLamp.sharedMaterial=m.Paint(!f.autoIntake?Red:run?"90ED7D":Gold);
            for(int i=0;i<lifted.Length;i++)
            {
                SetVisible(lifted[i],run);
                if(!run) continue;
                float t=Mathf.Repeat(Time.time*.42f+i/(float)lifted.Length,1);
                lifted[i].localPosition=Lift(t)+Vector3.up*.045f;
                lifted[i].localRotation=Quaternion.Euler(t*2200,i*40,0);
            }
        }

        float lastTwinkle;
        float Sparkling => sparkTime;
        float sparkForce;
        public void Sparkle(Vector3 from,float force)
        {
            sparkFrom=from;
            sparkForce=force;
            sparkTime=.6f;
        }
        void Sparks(float dt)
        {
            if(sparkTime<=0) return;
            sparkTime-=dt;
            float t=.6f-sparkTime;
            for(int i=0;i<sparks.Length;i++)
            {
                float a=i*2.4f, up=(.9f+.5f*(i%3))*sparkForce;
                bool shown=sparkTime>0;
                if(sparks[i].gameObject.activeSelf!=shown) sparks[i].gameObject.SetActive(shown);
                sparks[i].position=sparkFrom+new Vector3(Mathf.Cos(a)*t*1.7f*sparkForce,up*2*t-3.2f*sparkForce*t*t,Mathf.Sin(a)*t*1.7f*sparkForce);
                sparks[i].localScale=Vector3.one*(.055f*Mathf.Clamp01(sparkTime*3));
            }
        }

        // The potatoes leave the hand and fall into the hopper as tokens of the same colour.
        public void PourIntoHopper(Vector3 from,int count)
        {
            hopperKnock=1;
            pourFrom=from;
            pourCount=Mathf.Min(count,pouring.Length);
            pourTime=.42f;
        }
        readonly Transform[] pouring=new Transform[10];
        Vector3 pourFrom;
        int pourCount;
        float pourTime;
        void PourView(float dt)
        {
            if(pourTime<=0) return;
            pourTime-=dt;
            for(int i=0;i<pouring.Length;i++)
            {
                if(!pouring[i]) pouring[i]=m.Soft(root,0,0,0,.19f,.145f,.155f,i%2==0?"B66B32":"C4803A");
                float t=Mathf.Clamp01((.42f-pourTime)/.26f-i*.055f);
                bool shown=pourTime>0 && i<pourCount && t<1;
                if(pouring[i].gameObject.activeSelf!=shown) pouring[i].gameObject.SetActive(shown);
                if(!shown) continue;
                var to=new Vector3(Handling.HopperX+.12f*Mathf.Cos(i*2.4f),1.12f,BeltZ+.14f*Mathf.Sin(i*2.4f));
                pouring[i].position=Vector3.Lerp(pourFrom,to,t)+Vector3.up*(.38f*Mathf.Sin(Mathf.PI*t));
                pouring[i].rotation=Quaternion.Euler(t*300,i*50,0);
            }
        }
        // Packets fly between the crate and the bucket.
        public void CollectPacks()
        {
            outboxKnock=1;
            TransferEffect(f.hand,false,new Vector3(Handling.OutboxX,.6f,BeltZ),inHands);
        }
        bool CatchHopper(Loose p,Bulb v,ref Vector3 position)
        {
            if(!Handling.HopperCrossing(p.x,p.y,p.z,position.x,position.y,position.z)) return false;
            if(game.CatchInHopper(p.item.id))
            {
                hopperKnock=1;
                sound.Store();
                return true;
            }
            position.y=Handling.HopperLip+.05f;
            v.body.position=position;
            v.body.linearVelocity=new Vector3(.3f,1.7f,-2.3f);
            sound.Impact(3);
            return false;
        }
    }
}
