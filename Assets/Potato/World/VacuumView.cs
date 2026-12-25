using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The vacuum in the player's hand: a trumpet, a glass tank that fills up, and the wind in front of it.
    public sealed partial class Yard
    {
        const int Winds=24, Shots=56;
        struct Token { public Vector3 from, to; public float time, age, arc; public bool toNozzle; public Stage stage; }
        readonly Transform[] wind=new Transform[Winds];
        readonly float[] windTurn=new float[Winds];
        readonly Token[] tokens=new Token[Shots];
        readonly Transform[] tubers=new Transform[Shots], bags=new Transform[Shots];
        readonly MeshRenderer[] tuberSkin=new MeshRenderer[Shots], bagSkin=new MeshRenderer[Shots];
        Transform gun, tank, horn, fan;
        MeshRenderer ring;
        // What lies behind the glass: whole potatoes, slices or packets.
        Heap tankCrop, tankChips, tankBags;
        Heap[] tankHeaps;
        int nextToken, shownBand=-1;
        float suction, kick, gulp;
        Vector3 windEnd;
        static readonly string[] bandPaint={Tin,Milk,Pine,Blue,"4FA6C4",Gold,"F08A3C",Red,"8E4FA8","FFD86B","FF5E7E"};
        static readonly string[] stagePaint={"C4803A","E0A45C","F3DC96","FFE39D","F2B33D","F6C258","D8452F"};

        // The origin is where the glove closes around the handle. The barrel looks along +Z.
        void BuildGun(Transform holder)
        {
            const string Shell="1FA2B0", ShellDark="146E80", Trim="FFB52D", Rubber="2E2A38";
            Color shell=Tone(Shell), shade=Tone(ShellDark), trim=Tone(Trim), rubber=Tone(Rubber), cream=Tone("FFF3DA"), red=Tone("E0483A"), ink=Tone("17141F");
            gun=m.Group(holder,"Odkurzacz",Vector3.zero);
            var c=new Clay();
            c.Slab(new Vector3(0,.080f,.030f),new Vector3(.036f,.036f,.102f),.024f,shell);
            c.Slab(new Vector3(0,.056f,.036f),new Vector3(.031f,.018f,.088f),.013f,shade,.004f);
            c.Bone(new Vector3(0,.046f,-.006f),new Vector3(0,-.074f,-.040f),.0205f,.0225f,rubber,.012f);
            c.Bone(new Vector3(0,-.080f,-.042f),new Vector3(0,-.086f,-.043f),.0245f,.0245f,trim,.003f);
            // Guard in front of the trigger.
            c.Bone(new Vector3(0,.036f,.070f),new Vector3(0,-.004f,.072f),.0062f,.0062f,rubber,.008f);
            c.Bone(new Vector3(0,-.004f,.072f),new Vector3(0,-.022f,.044f),.0062f,.0062f,rubber,.004f);
            var s=new Sculpt();
            c.Into(s,.0036f);
            // Collar under the glass.
            s.Lathe(new Vector3(0,.100f,.040f),Vector3.up,26,(0,.030f,trim),(.008f,.043f,trim),(.012f,.0465f,trim),(.022f,.0465f,trim),(.026f,.044f,trim),(.026f,.044f,shade),(.026f,0,shade));
            // The engine at the back.
            var back=new Vector3(0,.080f,-.058f);
            s.Lathe(back,Vector3.back,24,(0,.036f,rubber),(.004f,.043f,rubber),(.010f,.0445f,rubber),(.010f,.0445f,red),(.046f,.0445f,red),(.054f,.042f,red),(.054f,.042f,trim),
                (.058f,.0415f,trim),(.063f,.038f,trim),(.063f,.034f,trim),(.052f,.033f,ink),(.052f,0,ink));
            // The barrel and the trumpet of the nozzle.
            s.Lathe(new Vector3(0,.080f,.126f),Vector3.forward,22,(0,.030f,rubber),(0,.033f,rubber),(.008f,.034f,rubber),(.012f,.031f,rubber),(.016f,.034f,rubber),(.022f,.031f,rubber),(.026f,.034f,rubber),(.032f,.031f,rubber));
            m.Piece(gun,m.Own(s.Build("Obudowa")),m.ClayPaint,Vector3.zero,0,1,false);

            horn=m.Group(gun,"Dysza",new Vector3(0,.080f,.154f));
            var h=new Sculpt();
            h.Lathe(Vector3.zero,Vector3.forward,30,(0,.032f,shell),(.004f,.037f,shell),(.022f,.040f,shell),(.040f,.046f,shell),(.040f,.046f,cream),(.052f,.0515f,cream),(.052f,.0515f,shell),
                (.070f,.062f,shell),(.090f,.077f,shell),(.108f,.093f,shell),(.108f,.093f,shade),(.120f,.102f,shade),(.126f,.104f,shade));
            h.Lathe(Vector3.zero,Vector3.forward,30,(.150f,.100f,ink),(.112f,.082f,ink),(.070f,.046f,ink),(.030f,.024f,ink),(.030f,0,ink));
            m.Piece(horn,m.Own(h.Build("Dysza")),m.ClayPaint,Vector3.zero,0,1,false);
            var r=new Sculpt();
            Color white=Color.white; white.a=0;
            r.Lathe(Vector3.zero,Vector3.forward,30,(.121f,.099f,white),(.120f,.106f,white),(.124f,.113f,white),(.134f,.1165f,white),(.145f,.114f,white),(.151f,.107f,white),(.150f,.099f,white));
            ring=m.Piece(horn,m.Own(r.Build("Obręcz")),m.Paint(Gold),Vector3.zero,0,1,false).GetComponent<MeshRenderer>();

            fan=m.Group(gun,"Wiatrak",new Vector3(0,.080f,-.112f));
            var blades=new Clay();
            blades.Blob(Vector3.zero,new Vector3(.009f,.009f,.007f),trim);
            for(int i=0;i<4;i++)
            {
                var turn=Quaternion.Euler(0,0,i*90);
                blades.Blob(turn*new Vector3(0,.018f,0),new Vector3(.0085f,.015f,.0028f),cream,.003f,turn*Quaternion.Euler(0,24,0));
            }
            m.Piece(fan,m.Own(blades.Build("Wiatrak",.0024f)),m.ClayPaint,Vector3.zero,0,1,false);
            BuildTank();
            BuildWind();
        }
        const float TankWide=.060f, TankTall=.054f;
        // A glass bubble on top of the vacuum. It fills with whatever flies in.
        void BuildTank()
        {
            tank=m.Group(gun,"Zbiornik",new Vector3(0,.168f,.040f));
            Color trim=Tone(Gold), shade=Tone("146E80"), clear=Color.white;
            clear.a=0;
            bool Within(Vector3 p,float r) => p.y>-.036f && new Vector3(p.x/(TankWide-r),p.y/(TankTall-r),p.z/(TankWide-r)).sqrMagnitude<1;
            var low=new Vector3(-TankWide,-.040f,-TankWide); var high=new Vector3(TankWide,TankTall,TankWide);
            tankCrop=new Heap(m,tank,Vector3.zero,m.Tuber,Heap.Pack(low,high,.0112f,p=>Within(p,.0105f),1),.0265f,m.Paint(stagePaint[0]));
            tankChips=new Heap(m,tank,Vector3.zero,m.Chip,Heap.Pack(low,high,.0108f,p=>Within(p,.011f),2),.030f,m.Paint(stagePaint[4]));
            tankBags=new Heap(m,tank,Vector3.zero,m.Bag,Heap.Pack(low,high,.0125f,p=>Within(p,.013f),3),.030f,m.Paint(Red),true);
            tankHeaps=new[]{tankCrop,tankChips,tankBags};
            foreach(var heap in tankHeaps) heap.shape.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            var g=new Sculpt();
            const int Rings=14;
            var egg=new (float,float,Color)[Rings+1];
            for(int i=0;i<=Rings;i++)
            {
                float a=Mathf.Lerp(.80f,-.86f,i/(float)Rings)*Mathf.PI*.5f;
                egg[i]=(-Mathf.Sin(a)*TankTall,Mathf.Cos(a)*TankWide,clear);
            }
            g.Lathe(Vector3.zero,Vector3.up,30,egg);
            var glass=m.Special("Glass",Window);
            m.Piece(tank,m.Own(g.Build("Szkło")),glass,Vector3.zero,0,1,false);
            var lid=new Sculpt();
            lid.Lathe(new Vector3(0,TankTall*.93f,0),Vector3.up,22,(-.004f,.0135f,trim),(-.003f,.0205f,trim),(.001f,.0225f,trim),(.007f,.0215f,trim),(.009f,.018f,trim),(.009f,.018f,shade),(.014f,.0125f,shade),(.016f,.006f,shade),(.016f,0,shade));
            m.Piece(tank,m.Own(lid.Build("Korek")),m.ClayPaint,Vector3.zero,0,1,false);
        }
        // A piece of a whirl: part of a ring with thin ends. Many of them make a funnel of air.
        static Mesh Whirl()
        {
            var s=new Sculpt();
            const int cuts=14, sides=5;
            const float reach=2.5f;
            for(int i=0;i<=cuts;i++)
            {
                float t=(float)i/cuts, a=reach*t, thick=.045f*Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.Clamp01(.03f+.94f*t)),.7f);
                var out_=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
                for(int j=0;j<sides;j++)
                {
                    float b=j*2*Mathf.PI/sides;
                    var dir=out_*Mathf.Cos(b)+Vector3.forward*Mathf.Sin(b);
                    int o=s.Add(out_+dir*thick,dir,new Color(1,1,1,0));
                    if(i==0) continue;
                    // The last corner of a cut closes the ring to the cut before it.
                    if(j<sides-1) continue;
                    for(int k=0;k<sides;k++)
                    {
                        int one=o-sides+1+k, two=o-sides+1+(k+1)%sides;
                        s.Quad(one-sides,two-sides,one,two);
                    }
                }
            }
            return s.Build("Wir");
        }
        void BuildWind()
        {
            var whirl=m.Own(Whirl());
            for(int i=0;i<Winds;i++)
            {
                wind[i]=i%3==2?m.Soft(root,0,0,0,.05f,.04f,.05f,"8A6242"):m.Piece(root,whirl,m.LeafPaint,Vector3.zero,0,1,false);
                wind[i].GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                wind[i].gameObject.SetActive(false);
                windTurn[i]=i*.61803f%1;
            }
            for(int i=0;i<Shots;i++)
            {
                tubers[i]=m.Piece(root,m.Tuber,m.Paint(Oak),Vector3.zero);
                bags[i]=m.Piece(root,m.Bag,m.Paint(Red),Vector3.zero);
                tuberSkin[i]=tubers[i].GetComponent<MeshRenderer>();
                bagSkin[i]=bags[i].GetComponent<MeshRenderer>();
                tubers[i].gameObject.SetActive(false);
                bags[i].gameObject.SetActive(false);
            }
        }
        public Vector3 PailMouth => tank.TransformPoint(0,.02f,0);
        public Vector3 NozzleMouth => horn.TransformPoint(0,0,.15f);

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
                    if(!InStream(at,from,dir,reach,width)) continue;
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
        static bool InStream(Vector3 at,Vector3 from,Vector3 dir,float reach,float width)
        {
            Vector3 way=at-from;
            float along=Vector3.Dot(way,dir);
            return along>0 && along<=reach+.5f && (way-dir*along).magnitude<=width*(.5f+.5f*along/reach);
        }
        // Something on the ground in front of the player that would go into the tank.
        public bool LooseAhead(Vector3 from,Vector3 dir,float reach,float width)
        {
            foreach(var p in f.loose)
                if(bodies.TryGetValue(p.item.id,out var v) && v.free && (v.drawn || InStream(v.body.position,from,dir,reach,width)) && game.Fits(p.item)) return true;
            return false;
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
            else if(place==Into.Sale) Bought(1);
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
                tr.localScale=t.stage==Stage.Packed?Vector3.one*(.2f*size):new Vector3(.17f,thin?.045f:.17f,.17f)*size;
            }
        }
        float fanTurn;
        void TankView()
        {
            var b=f.hand;
            bool packs=b.stage==Stage.Packed, chips=b.stage>=Stage.Sliced && !packs;
            var full=packs?tankBags:chips?tankChips:tankCrop;
            foreach(var heap in tankHeaps) heap.Fill(heap==full?b.count:0,f.PailLimit);
            if(b.count>0) full.Dye(m.Paint(packs?game.rules.flavors[b.flavor].color:stagePaint[(int)b.stage]));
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
            if(shownBand!=rank)
            {
                shownBand=rank;
                ring.sharedMaterial=m.Paint(bandPaint[Mathf.Min(rank,bandPaint.Length-1)]);
            }
            // The trumpet grows with the level and swells with every gulp.
            float size=1+.03f*Mathf.Min(rank,10)+.09f*gulp;
            horn.localScale=new Vector3(size,size,1+.012f*Mathf.Min(rank,10));
            fan.localRotation=Quaternion.Euler(0,0,fanTurn=Mathf.Repeat(fanTurn+dt*(suction*1500+40),360));
            tank.localScale=new Vector3(1+.05f*gulp,1-.045f*gulp,1+.05f*gulp);
            TankView();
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
                float angle=i*2.4f+t*9, r=Mathf.Lerp(wide,.05f,pull);
                float fade=Mathf.Min(1,Mathf.Min(t*5,(1-t)*6))*suction;
                var middle=Vector3.Lerp(windEnd,mouth,pull);
                // Two curls of air for every clod that the wind carries along.
                if(i%3==2)
                {
                    wind[i].position=middle+(sideA*Mathf.Cos(angle)+sideB*Mathf.Sin(angle))*(r*.9f);
                    wind[i].rotation=Quaternion.Euler(angle*90,i*50,angle*70);
                    wind[i].localScale=new Vector3(.055f,.045f,.05f)*fade;
                }
                else
                {
                    wind[i].position=middle;
                    wind[i].rotation=Quaternion.LookRotation(along)*Quaternion.Euler(0,0,-angle*Mathf.Rad2Deg);
                    wind[i].localScale=Vector3.one*Mathf.Max(.001f,r*fade*(.82f+.18f*(i%3)));
                }
            }
        }
    }
}
