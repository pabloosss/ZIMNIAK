using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The vacuum in the player's hands: a cage full of potatoes, a hose, a nozzle and the wind in front of it.
    public sealed partial class Yard
    {
        const int Winds=24, HoseRings=11, Shots=56;
        struct Token { public Vector3 from, to; public float time, age, arc; public bool toNozzle; public Stage stage; }
        readonly Transform[] wind=new Transform[Winds], hose=new Transform[HoseRings];
        readonly float[] windTurn=new float[Winds];
        readonly Token[] tokens=new Token[Shots];
        readonly Transform[] tubers=new Transform[Shots], bags=new Transform[Shots];
        readonly MeshRenderer[] tuberSkin=new MeshRenderer[Shots], bagSkin=new MeshRenderer[Shots];
        Transform nozzle, horn, bands, motor;
        MeshRenderer[] bandSkin;
        int nextToken, shownBands=-1;
        float suction, kick, gulp;
        Vector3 windEnd;
        static readonly string[] bandPaint={Tin,Milk,Pine,Blue,"4FA6C4",Gold,"F08A3C",Red,"8E4FA8","FFD86B","FF5E7E"};
        static readonly string[] stagePaint={"C4803A","E0A45C","F3DC96","FFE39D","F2B33D","F6C258","D8452F"};

        void BuildTank()
        {
            pail=m.Group(left,"Zbiornik",Vector3.zero);
            m.Can(pail,0,-.326f,0,.47f,.05f,Dark);
            m.Can(pail,0,-.296f,0,.43f,.02f,"16465C");
            for(int i=0;i<7;i++)
            {
                var bar=m.Group(pail,"Pręt",Vector3.zero);
                bar.localRotation=Quaternion.Euler(0,(i+.5f)*360f/7,0);
                m.Box(bar,0,-.15f,.232f,.02f,.32f,.02f,Tin);
            }
            for(int i=0;i<14;i++)
            {
                var part=m.Group(pail,"Rant",Vector3.zero);
                part.localRotation=Quaternion.Euler(0,i*360f/14,0);
                m.Box(part,0,.012f,.234f,.112f,.034f,.034f,Milk);
                m.Box(part,0,-.292f,.234f,.112f,.04f,.026f,Blue);
            }
            for(int s=-1;s<=1;s+=2) m.Box(pail,s*.233f,.09f,0,.026f,.26f,.03f,Tin);
            m.Box(pail,0,.225f,0,.5f,.03f,.032f,Wood);
            m.Weld(pail);
            motor=m.Group(pail,"Silnik",new Vector3(.27f,-.24f,.02f));
            m.Can(motor,0,0,0,.15f,.17f,Red);
            m.Can(motor,0,.095f,0,.12f,.03f,Dark);
            m.Can(motor,0,-.09f,0,.17f,.024f,Dark);
            m.Can(motor,.0f,.12f,0,.05f,.03f,Gold);
            m.Weld(motor);
        }
        void BuildNozzle()
        {
            nozzle=m.Group(right,"Rura",new Vector3(0,.012f,0));
            m.Limb(nozzle,new Vector3(0,0,-.2f),new Vector3(0,0,.4f),.062f,Tin);
            m.Limb(nozzle,new Vector3(0,0,-.24f),new Vector3(0,0,-.15f),.086f,Dark);
            m.Limb(nozzle,new Vector3(0,0,.1f),new Vector3(0,0,.16f),.084f,Dark);
            m.Box(nozzle,0,.05f,.17f,.05f,.05f,.13f,Blue);
            m.Weld(nozzle);
            horn=m.Group(nozzle,"Dysza",new Vector3(0,0,.4f));
            for(int i=0;i<6;i++)
            {
                float z=i*.036f, w=.075f+.021f*i+.0016f*i*i;
                m.Limb(horn,new Vector3(0,0,z-.02f),new Vector3(0,0,z+.02f),w,i%2==0?Blue:"2F8194");
            }
            m.Limb(horn,new Vector3(0,0,.196f),new Vector3(0,0,.206f),.178f,"191B22");
            m.Weld(horn);
            bands=m.Group(horn,"Obręcz",Vector3.zero);
            for(int i=0;i<12;i++)
            {
                var part=m.Group(bands,"Rant",new Vector3(0,0,.2f));
                part.localRotation=Quaternion.Euler(0,0,i*30);
                m.Box(part,0,.112f,0,.066f,.026f,.04f,Gold);
            }
            m.Weld(bands);
            bandSkin=bands.GetComponentsInChildren<MeshRenderer>();
            for(int i=0;i<HoseRings;i++)
            {
                hose[i]=m.Can(arms,0,0,0,.082f,.062f,i%2==0?Dark:"4B4753");
            }
            for(int i=0;i<Winds;i++)
            {
                wind[i]=i%3==2?m.Soft(root,0,0,0,.05f,.04f,.05f,"8A6242"):m.Box(root,0,0,0,.018f,.018f,.42f,i%3==0?"CFEFF5":Milk);
                wind[i].GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                wind[i].gameObject.SetActive(false);
                windTurn[i]=i*.61803f%1;
            }
            for(int i=0;i<Shots;i++)
            {
                tubers[i]=m.Soft(root,0,0,0,.17f,.13f,.14f,Oak);
                bags[i]=m.Box(root,0,0,0,.17f,.22f,.07f,Red);
                tuberSkin[i]=tubers[i].GetComponent<MeshRenderer>();
                bagSkin[i]=bags[i].GetComponent<MeshRenderer>();
                tubers[i].gameObject.SetActive(false);
                bags[i].gameObject.SetActive(false);
            }
        }
        public Vector3 PailMouth => pail.TransformPoint(0,.02f,0);
        public Vector3 NozzleMouth => horn.TransformPoint(0,0,.22f);

        // Potatoes in the stream leave the ground and fly into the nozzle. Returns how many got in.
        // Blocked means that the tank has no room for something the stream has reached.
        public int Suck(Vector3 from,Vector3 dir,float reach,float width,float dt,out bool blocked)
        {
            int got=0;
            blocked=false;
            var mouth=NozzleMouth;
            for(int i=f.loose.Count-1;i>=0;i--)
            {
                var p=f.loose[i];
                if(!bodies.TryGetValue(p.item.id,out var v) || !v.free) continue;
                Vector3 at=v.body.position;
                if(!v.drawn)
                {
                    Vector3 way=at-from;
                    float along=Vector3.Dot(way,dir);
                    if(along<=0 || along>reach+.5f) continue;
                    if((way-dir*along).magnitude>width*(.5f+.5f*along/reach)) continue;
                }
                if(!game.Fits(p.item)) { blocked=true; LetGo(v); continue; }
                if(!v.drawn)
                {
                    v.drawn=true;
                    v.pull=0;
                    v.hull.enabled=false;
                }
                v.pull+=dt;
                Vector3 to=mouth-at;
                float far=Mathf.Max(.001f,to.magnitude), speed=Mathf.Min(15,2.6f+24*v.pull);
                if((far<Mathf.Max(.3f,speed*.03f) || v.pull>1.3f) && game.Pick(p.item.id,true)) { got++; continue; }
                to/=far;
                // A spiral around the axis of the stream, tighter near the nozzle.
                Vector3 swirl=Vector3.Cross(to,Vector3.up)*Mathf.Cos(v.pull*13+p.item.id)+Vector3.up*Mathf.Sin(v.pull*13+p.item.id);
                v.body.linearVelocity=to*speed+swirl*(Mathf.Min(1,far*.5f)*speed*.38f);
                v.body.angularVelocity=new Vector3(9,14,-7);
            }
            if(got>0) gulp=1;
            return got;
        }
        static void LetGo(Bulb v)
        {
            if(!v.drawn) return;
            v.drawn=false;
            if(v.free) v.hull.enabled=true;
        }
        public void LetGo()
        {
            foreach(var pair in bodies) LetGo(pair.Value);
        }

        // One thing on its way between the nozzle and a chest, a machine or a stall.
        public void Fly(Vector3 from,Vector3 to,Stage stage,int flavor,bool intoNozzle=false,float spread=.12f)
        {
            int i=nextToken;
            nextToken=(nextToken+1)%Shots;
            float a=i*2.39996f, r=spread*Mathf.Sqrt((i%7+1)/7f);
            var side=new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);
            tokens[i]=new Token {from=intoNozzle?from+side:from,to=intoNozzle?Vector3.zero:to+side,toNozzle=intoNozzle,stage=stage,
                time=.1f+.045f*Vector3.Distance(from,to),arc=intoNozzle?.12f:.05f+.05f*Vector3.Distance(from,to)};
            bool bag=stage==Stage.Packed;
            var skin=bag?bagSkin[i]:tuberSkin[i];
            var paint=m.Paint(bag?game.rules.flavors[flavor].color:stagePaint[(int)stage]);
            if(skin.sharedMaterial!=paint) skin.sharedMaterial=paint;
            SetVisible(tubers[i],!bag);
            SetVisible(bags[i],bag);
            if(!intoNozzle) kick=Mathf.Min(1,kick+.45f);
        }
        public void Kick() => kick=1;
        public Vector3 HopperMouth => new Vector3(Handling.HopperX,Handling.HopperLip,BeltZ);
        public Vector3 StallTop => new Vector3(8.3f,1.2f,1.7f);
        // Something has just landed in one of the containers.
        public void Knock(Into place,int index)
        {
            if(place==Into.Hopper) hopperKnock=1;
            else if(place==Into.Basket) baskets[index].knock=1;
            else if(place==Into.Sale) stamp=.35f;
        }
        void TokensView(float dt)
        {
            for(int i=0;i<Shots;i++)
            {
                ref var t=ref tokens[i];
                if(t.time<=0) continue;
                t.age+=dt;
                float p=t.age/t.time;
                if(p>=1)
                {
                    t.time=0;
                    SetVisible(tubers[i],false);
                    SetVisible(bags[i],false);
                    continue;
                }
                Vector3 to=t.toNozzle?NozzleMouth:t.to;
                float way=t.toNozzle?p*p:p;
                var tr=t.stage==Stage.Packed?bags[i]:tubers[i];
                tr.position=Vector3.Lerp(t.from,to,way)+Vector3.up*(4*t.arc*p*(1-p));
                tr.rotation=Quaternion.Euler(p*430+i*40,i*71,p*260);
                float size=t.toNozzle?1-.45f*p*p:Mathf.Min(1,.55f+p*2);
                bool thin=t.stage>=Stage.Sliced && t.stage<Stage.Packed;
                tr.localScale=t.stage==Stage.Packed?new Vector3(.17f,.22f,.07f)*size:new Vector3(.17f,thin?.035f:.13f,.15f)*size;
            }
        }
        // Where the wind comes from and how strong it is. Called every frame of play.
        public void VacuumPose(Vector3 end,bool drawing,float dt)
        {
            windEnd=end;
            suction=Mathf.MoveTowards(suction,drawing?1:0,dt*(drawing?9:5));
            kick=Mathf.MoveTowards(kick,0,dt*6);
            gulp=Mathf.MoveTowards(gulp,0,dt*5);
        }
        void VacuumView(float dt)
        {
            TokensView(dt);
            int rank=f.Rank(Farm.Rake);
            if(shownBands!=rank)
            {
                shownBands=rank;
                var paint=m.Paint(bandPaint[Mathf.Min(rank,bandPaint.Length-1)]);
                foreach(var skin in bandSkin) skin.sharedMaterial=paint;
            }
            float size=1+.055f*rank;
            float swell=1+.09f*gulp;
            horn.localScale=new Vector3(size*swell,size*swell,1+.02f*rank);
            motor.localPosition=new Vector3(.27f,-.24f+suction*.004f*Mathf.Sin(Time.time*83),.02f);
            // The hose hangs between the tank and the back of the pipe.
            Vector3 a=arms.InverseTransformPoint(pail.TransformPoint(.27f,-.13f,.02f)), d=arms.InverseTransformPoint(nozzle.TransformPoint(0,0,-.23f));
            Vector3 b=a+Vector3.down*.02f+new Vector3(.1f,-.13f,-.06f), c=arms.InverseTransformPoint(nozzle.TransformPoint(0,-.1f,-.43f));
            Vector3 last=a;
            for(int i=0;i<HoseRings;i++)
            {
                float t=(i+.5f)/HoseRings, u=1-t;
                Vector3 p=u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;
                hose[i].localPosition=p;
                if((p-last).sqrMagnitude>1e-6f) hose[i].localRotation=Quaternion.LookRotation(p-last)*Quaternion.Euler(90,0,0);
                // Every potato that gets in runs along the hose as a bulge.
                float bulge=suction>0?Mathf.Max(0,1-Mathf.Abs(Mathf.Repeat(-Time.time*2.6f,1)-t)*5)*gulp:0;
                hose[i].localScale=new Vector3(.082f+.05f*bulge,.031f,.082f+.05f*bulge);
                last=p;
            }
            bool blowing=suction>.02f;
            Vector3 mouth=NozzleMouth, axis=windEnd-mouth;
            float length=axis.magnitude;
            if(length<.2f) blowing=false;
            Vector3 along=blowing?axis/length:Vector3.forward;
            Vector3 sideA=Vector3.Cross(along,Mathf.Abs(along.y)>.9f?Vector3.right:Vector3.up).normalized, sideB=Vector3.Cross(along,sideA);
            float wide=f.StreamWidth*.55f+.12f;
            for(int i=0;i<Winds;i++)
            {
                SetVisible(wind[i],blowing);
                if(!blowing) continue;
                float before=windTurn[i];
                windTurn[i]=Mathf.Repeat(before+dt*(1.5f+.5f*(i%4)),1);
                float t=windTurn[i], pull=t*t;
                float angle=i*2.4f+t*9;
                Vector3 At(float s,float turn)
                {
                    float r=Mathf.Lerp(wide*(.55f+.45f*(i%3)/2f),.03f,s);
                    return Vector3.Lerp(windEnd,mouth,s)+(sideA*Mathf.Cos(turn)+sideB*Mathf.Sin(turn))*r;
                }
                Vector3 here=At(pull,angle), next=At(Mathf.Min(1,pull+.06f),angle+.55f);
                wind[i].position=here;
                if((next-here).sqrMagnitude>1e-6f) wind[i].rotation=Quaternion.LookRotation(next-here);
                float fade=Mathf.Min(1,Mathf.Min(t*5,(1-t)*6))*suction;
                // Two streaks of air for every clod that the wind carries along.
                wind[i].localScale=i%3==2?new Vector3(.055f,.045f,.05f)*fade:new Vector3(.0085f*fade,.0085f*fade,.1f+.34f*t*fade);
            }
        }
    }
}
