using UnityEngine;
using static Potato.Words;

namespace Potato
{
    // Carrying. Left button: picks up what is in front of the player and works on the field, whether with
    // bare hands or the vacuum. Right button: throws the load into whatever is under the crosshair.
    public sealed partial class Ranch
    {
        readonly float[] bedWork=new float[Farm.MaxBeds];
        float drawDebt, shotDebt, popRest, complaint;
        int popRun, workingBed=-1;
        bool drawing, shooting;
        int saleSum;
        float saleRest;

        void StopStream()
        {
            drawing=shooting=false;
            workingBed=-1;
            drawDebt=shotDebt=0;
            driveSpeed=0;
            yard?.LetGo();
            yard?.ShowSwath(false,Vector3.zero,0,1);
            sound?.Hum(0);
        }
        // How many pieces fall on this frame. The first one goes at once.
        static int Portion(ref float debt,float rate,float dt)
        {
            debt+=rate*dt;
            int n=(int)debt;
            debt-=n;
            return n;
        }
        // Every potato that gets in sounds a little higher than the one before.
        void Swallow(int count)
        {
            popRun=popRest>0?popRun+count:count;
            popRest=.55f;
            sound.Pop(popRun);
            game.Cheer(.0025f*Mathf.Min(count,8));
        }
        void Complain(string text)
        {
            if(complaint>0) return;
            complaint=2.4f;
            Notify(text);
            sound.Deny();
        }
        void Stream(float dt)
        {
            popRest-=dt;
            complaint-=dt;
            bool draw=Keys.Held(Act.Take) && !waitRelease && !handsBusy, shoot=Keys.Held(Act.Throw) && !waitRelease && !draw;
            if(Keys.Down(Act.Throw)) { shotDebt=1; complaint=0; }
            if(Keys.Down(Act.Take)) complaint=0;
            var from=eye.transform.position;
            var dir=eye.transform.forward;
            Vector3 end=from+dir*f.PickupReach;
            if(dir.y<0) end=from+dir*Mathf.Min(f.PickupReach,(from.y-.12f)/-dir.y);
            if(drawing && !draw) { yard.LetGo(); System.Array.Clear(bedWork,0,bedWork.Length); }
            drawing=draw;
            workingBed=-1;
            if(draw) DrawIn(from,dir,end,dt);
            shooting=shoot && !f.hand.Empty;
            if(shoot) ShootOut(from,dir,dt);
            yard.VacuumPose(end,draw,dt);
            bool ground=end.y<1.25f && FieldLayout.At(end.x,end.z,.4f,f.Fields)>=0;
            yard.ShowSwath(ground && !f.riding && !(aim && aim.kind!=Kind.Plot),end,f.yaw,f.StripWidth);
            if(f.riding) HarvestTick(dt);
            else sound.Hum(draw && f.Gear==Gear.Vacuum?1:0);
        }
        void DrawIn(Vector3 from,Vector3 dir,Vector3 end,float dt)
        {
            int got=yard.Suck(from,dir,f.PickupReach,f.StreamWidth,dt,out bool blocked);
            if(got>0) Swallow(got);
            if(aim && aim.kind==Kind.Prize) { Use(aim); handsBusy=true; return; }
            if(aim && near && aim.kind==Kind.Keepsake) { Use(aim); handsBusy=true; return; }
            if(Chase(from,dir,dt)) return;
            if(aim && (aim.kind==Kind.Cellar || aim.kind==Kind.Outbox)) { DrawFromChest(dt); return; }
            if(blocked) Complain(FullText);
            if(f.riding) return;
            // Whoever looks at the field from a step away reaches the plants in front, unless the player looks up.
            if(end.y>1.25f) return;
            WorkField(end,body.transform.forward,dt);
        }
        void DrawFromChest(float dt)
        {
            int n=Portion(ref drawDebt,f.ShotRate,dt);
            if(n==0) return;
            bool crop=aim.kind==Kind.Cellar;
            int got=crop?game.Draw(n):game.DrawGoods(n);
            if(got==0)
            {
                Complain(f.hand.count<f.PailLimit && (crop?f.rawStock.Empty:f.DepotCount==0)?"Skrzynia jest pusta":FullText);
                return;
            }
            var mouth=crop?yard.CellarMouth:yard.DepotMouth;
            for(int i=0;i<Mathf.Min(got,2);i++) yard.Fly(mouth,yard.NozzleMouth,f.hand.stage,f.hand.flavor,true,.3f);
            Swallow(got);
        }
        // True while the stream holds the runner or the giant.
        bool Chase(Vector3 from,Vector3 dir,float dt)
        {
            if(game.chance!=Chance.Runner && game.chance!=Chance.Giant) return false;
            Vector3 way=yard.ChancePoint-from;
            float along=Vector3.Dot(way,dir), size=game.chance==Chance.Giant?.75f:.4f;
            if(along<=0 || along>f.PickupReach+size || (way-dir*along).magnitude>size+f.StreamWidth*.45f) return false;
            bool giant=game.chance==Chance.Giant;
            var at=yard.ChancePoint;
            if(!game.Pull(dt)) return !giant;
            yard.DirtBurst(new Vector3(at.x,.2f,at.z),giant?30:12,giant?2:1.3f);
            Won(at,giant?"Olbrzym wyrwany!":"Złoty uciekinier złapany!");
            return true;
        }
        void Won(Vector3 at,string text)
        {
            yard.Sparkle(at,2);
            sound.Fanfare();
            Pop(at+Vector3.up*.6f,"+"+Zl(game.ChanceWon),yellow,46);
            Notify(L(text)+"   +"+Zl(game.ChanceWon));
        }
        // One quarter of a patch in front of the player.
        struct Quarter { public int bed, quarter; public float far; }
        readonly System.Collections.Generic.List<Quarter> strip=new System.Collections.Generic.List<Quarter>();
        static readonly System.Comparison<Quarter> nearer=(a,b) => a.far.CompareTo(b.far);
        // Work on the strip across the way of the player: ripe quarters are picked, bare patches get new potatoes.
        void WorkField(Vector3 at,Vector3 ahead,float dt)
        {
            float half=f.StripWidth/2+.6f, along=f.Gear==Gear.Tractor?1.9f:f.Gear==Gear.Vacuum?1.8f:1.3f, reach=Mathf.Max(half,along)+4;
            float nearest=float.MaxValue;
            strip.Clear();
            for(int i=0;i<f.Area;i++)
            {
                float mx=FieldLayout.X(i)-at.x, mz=FieldLayout.Z(i)-at.z;
                var soil=f.plots[i].soil;
                if(soil==Soil.Growing || Mathf.Abs(mx)>reach || Mathf.Abs(mz)>reach) { bedWork[i]=0; continue; }
                bool bare=false;
                float close=float.MaxValue;
                for(int q=0;q<Farm.Quarters;q++)
                {
                    float x=FieldLayout.QuarterX(i,q)-at.x, z=FieldLayout.QuarterZ(i,q)-at.z, far=x*x+z*z;
                    bool under=Mathf.Abs(x)<=FieldLayout.Width/4 && Mathf.Abs(z)<=FieldLayout.Depth/4;
                    if(!under && (Mathf.Abs(x*ahead.x+z*ahead.z)>along || Mathf.Abs(x*ahead.z-z*ahead.x)>half)) continue;
                    if(soil==Soil.Ripe) { if(game.QuarterLeft(i,q)>0) strip.Add(new Quarter {bed=i,quarter=q,far=under?0:far}); }
                    else { bare=true; close=Mathf.Min(close,far); }
                }
                if(!bare) { bedWork[i]=0; continue; }
                if(close<nearest) { nearest=close; workingBed=i; }
                bedWork[i]+=dt;
                if(bedWork[i]<f.BedSeconds) continue;
                bedWork[i]=0;
                if(!game.Tend(i)) continue;
                yard.BedImpact(i);
                sound.Soil();
            }
            if(strip.Count>0) PickStrip(ahead,dt);
        }
        void PickStrip(Vector3 ahead,float dt)
        {
            workingBed=-1;
            if(!f.hand.Empty && f.hand.stage!=Stage.Raw || f.hand.count>=f.PailLimit)
            {
                if(!f.riding) Complain(FullText);
                drawDebt=0;
                return;
            }
            int n=Portion(ref drawDebt,f.PickRate,dt), all=0, shown=0;
            if(n==0) return;
            strip.Sort(nearer);
            foreach(var part in strip)
            {
                int bed=part.bed, most=Mathf.Min(n,game.QuarterLeft(bed,part.quarter));
                if(most<=0) continue;
                bool golden=f.plots[bed].golden;
                int crop=f.CropSize(bed), got=game.Gather(bed,most,part.quarter);
                if(got==0) break;
                n-=got; all+=got;
                var spot=new Vector3(FieldLayout.QuarterX(bed,part.quarter),.25f,FieldLayout.QuarterZ(bed,part.quarter));
                if(shown<3)
                {
                    shown++;
                    float a=Random.value*6.28f, r=Random.value*.9f;
                    yard.Fly(spot+new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r),yard.NozzleMouth,Stage.Raw,0,true,.05f);
                }
                pickDirt-=got;
                if(pickDirt<=0) { pickDirt=Mathf.Max(8,f.PickRate*.09f); yard.DirtBurst(new Vector3(spot.x,.2f,spot.z),5,.8f); }
                if(f.plots[bed].soil!=Soil.Ripe) Cleared(bed,crop,golden);
                if(n<=0) break;
            }
            if(all>0) Swallow(all);
        }
        float pickDirt;
        // The last potato of a patch.
        void Cleared(int bed,int crop,bool golden)
        {
            var middle=yard.beds[bed].transform.position;
            sound.Dig();
            yard.DirtBurst(middle+Vector3.up*.2f,14,1.4f);
            Pop(middle+Vector3.up*.6f,"+"+crop,golden?yellow:cream,golden?34:28,Icon.Raw);
            if(golden && f.Fields<=Farm.OldLand) yard.Sparkle(middle+Vector3.up*.5f,1.6f);
        }

        // What the player holds, in words.
        string FullText => !f.hand.Empty && f.hand.stage!=Stage.Raw?L(HeldIn)+L(" jest już inny towar   •   PPM   Wrzuć"):
            (f.Gear==Gear.Hands?L("Masz pełne ręce"):f.Gear==Gear.Bucket?L("Wiadro jest pełne"):f.Gear==Gear.Barrow?L("Taczka jest pełna"):f.riding?L("Przyczepa jest pełna"):L("Zbiornik jest pełny"))+L("   •   PPM   Wrzuć do SKUPU");
        string HeldIn => f.Gear==Gear.Hands?"W rękach":f.Gear==Gear.Bucket?"W wiadrze":f.Gear==Gear.Barrow?"Na taczce":f.riding?"Na przyczepie":"W zbiorniku";
        string EmptyText => f.Gear==Gear.Hands?"Masz puste ręce":f.Gear==Gear.Bucket?"Wiadro jest puste":f.Gear==Gear.Barrow?"Taczka jest pusta":f.riding?"Przyczepa jest pusta":"Zbiornik jest pusty";

        static bool Place(Target t,out Into place)
        {
            place=Into.Sale;
            if(!t) return false;
            switch(t.kind)
            {
                case Kind.Sale: return true;
                case Kind.Cellar: place=Into.Cellar; return true;
                case Kind.Hopper: place=Into.Hopper; return true;
                case Kind.Basket: place=Into.Basket; return true;
                case Kind.Outbox: place=Into.Goods; return true;
                case Kind.Board: place=Into.Town; return true;
                case Kind.Truck: place=Into.Van; return true;
                default: return false;
            }
        }
        Vector3 MouthOf(Into place,int index) => place==Into.Cellar?yard.CellarMouth:place==Into.Hopper?yard.HopperMouth:place==Into.Basket?yard.BasketMouth(index):
            place==Into.Goods?yard.DepotMouth:place==Into.Town?yard.board.transform.position:place==Into.Van?yard.truck.transform.position:yard.StallTop;
        void ShootOut(Vector3 from,Vector3 dir,float dt)
        {
            if(f.hand.Empty) { if(Keys.Down(Act.Throw)) Complain(L(EmptyText)+L("   •   LPM   Zbieraj")); return; }
            if(HitMole(from,dir,dt)) return;
            if(Place(aim,out var place) && (place!=Into.Goods || f.workshop))
            {
                ShootInto(place,aim.index,dt);
                return;
            }
            if(f.hand.stage!=Stage.Raw) { if(Keys.Down(Act.Throw)) Complain("Towar wrzuć w SKUP albo do skrzyni"); return; }
            // Into the open one by one. Whatever flies over the rim of a chest falls in.
            if(Portion(ref shotDebt,12,dt)==0) return;
            var speed=dir*13+Vector3.up*1.2f;
            var at=yard.NozzleMouth;
            if(!game.Eject(new Loose {x=at.x,y=at.y,z=at.z,vx=speed.x,vy=speed.y,vz=speed.z,wx=9,wy=3,wz=-8})) return;
            yard.Kick();
            sound.Shot(0);
        }
        void ShootInto(Into place,int index,float dt)
        {
            int n=Portion(ref shotDebt,f.ShotRate,dt);
            if(n==0) return;
            var stage=f.hand.stage;
            int flavor=f.hand.flavor, orders=f.order, deals=f.contractsDone;
            int moved=game.Shoot(place,n,index);
            if(moved==0) { Complain(Refusal(place,index)); return; }
            var mouth=MouthOf(place,index);
            for(int i=0;i<Mathf.Min(moved,2);i++) yard.Fly(yard.NozzleMouth,mouth,stage,flavor,false,place==Into.Cellar?.4f:.14f);
            yard.Knock(place,index);
            popRun=popRest>0?popRun+moved:moved;
            popRest=.55f;
            sound.Shot(popRun);
            if(place==Into.Sale)
            {
                saleSum=saleRest>0?saleSum+game.LastSale:game.LastSale;
                saleRest=.8f;
                if(saleSum>0) Pop(mouth+Vector3.up*.55f,"+"+Zl(saleSum),yellow,Mathf.Min(46,26+popRun*.25f),Icon.Coin,1);
                if(game.LastSale>0) sound.Coin(popRun);
            }
            if(f.order>orders) Notify("Zamówienie zrealizowane!");
            if(f.contractsDone>deals) { sound.Fanfare(); Notify("Umowa z miastem wykonana!"); }
        }
        string Refusal(Into place,int index)
        {
            bool raw=f.hand.stage==Stage.Raw;
            switch(place)
            {
                case Into.Cellar: return raw?"Skrzynia na plony jest pełna":"Tutaj trafiają surowe ziemniaki";
                case Into.Hopper: return raw?"Lej jest pełny":"Do leja trafiają surowe ziemniaki";
                case Into.Basket: return raw?"Kosz jest pełny":"Do kosza trafiają surowe ziemniaki";
                case Into.Goods: return "Skrzynia na towary jest pełna";
                case Into.Town: return "Miasto kupuje tylko paczki chipsów";
                case Into.Van: return f.TruckHome?"Auto jest pełne":"Auto jest w drodze";
                default: return "";
            }
        }
        bool HitMole(Vector3 from,Vector3 dir,float dt)
        {
            if(!yard.MoleOut || f.hand.stage!=Stage.Raw) return false;
            var head=yard.ChancePoint;
            Vector3 way=head-from;
            float along=Vector3.Dot(way,dir);
            if(along<=0 || along>ShotReach || (way-dir*along).magnitude>.55f) return false;
            if(Portion(ref shotDebt,5,dt)==0) return true;
            yard.Fly(yard.NozzleMouth,head,Stage.Raw,0,false,.05f);
            if(!game.HitMole())
            {
                if(game.MoleUp) return true;
                yard.MoleStruck();
                sound.Bonk();
                Pop(head+Vector3.up*.6f,Mathf.RoundToInt(game.ChanceDone*Business.MoleHits)+" / "+Business.MoleHits,cream,30);
                return true;
            }
            sound.Bonk();
            yard.DirtBurst(head,20,1.6f);
            Won(head,"Kret przegoniony!");
            return true;
        }
    }
}
