using UnityEngine;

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
            yard?.LetGo();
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
            bool draw=Input.GetMouseButton(0) && !waitRelease && !handsBusy, shoot=Input.GetMouseButton(1) && !waitRelease && !draw;
            if(Input.GetMouseButtonDown(1)) { shotDebt=1; complaint=0; }
            if(Input.GetMouseButtonDown(0)) complaint=0;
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
            sound.Hum(draw && f.Gear==Gear.Vacuum?1:0);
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
            // Whoever looks at the field from a step away reaches the plants in front, unless the player looks up.
            if(end.y>1.25f) return;
            WorkField(end,dt);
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
            Notify(text+"   +"+Zl(game.ChanceWon));
        }
        // Work on the ground around the end of the reach: ripe patches are picked, the rest gets its next stage.
        void WorkField(Vector3 end,float dt)
        {
            float nearest=float.MaxValue, ripeNear=float.MaxValue;
            int ripe=-1;
            for(int i=0;i<f.Area;i++)
            {
                var bed=yard.beds[i].transform.position;
                // From the edge of the patch, not from its middle.
                float dx=Mathf.Max(0,Mathf.Abs(end.x-bed.x)-FieldLayout.Width/2), dz=Mathf.Max(0,Mathf.Abs(end.z-bed.z)-FieldLayout.Depth/2), off=Mathf.Sqrt(dx*dx+dz*dz);
                if(off>f.StreamWidth*.5f) { bedWork[i]=0; continue; }
                var soil=f.plots[i].soil;
                if(soil==Soil.Ripe)
                {
                    if(off<ripeNear) { ripeNear=off; ripe=i; }
                    continue;
                }
                // Hands do one patch at a time. The wide stream of the vacuum does all it reaches.
                if(f.Gear!=Gear.Vacuum && off>0) { bedWork[i]=0; continue; }
                if(off<nearest) { nearest=off; workingBed=i; }
                if(!game.BedReady(i)) continue;
                bedWork[i]+=dt;
                if(bedWork[i]<f.BedSeconds) continue;
                bedWork[i]=0;
                Finish(i,soil);
            }
            if(ripe>=0) PickCrop(ripe,end,dt);
        }
        void PickCrop(int bed,Vector3 end,float dt)
        {
            workingBed=-1;
            if(!f.hand.Empty && f.hand.stage!=Stage.Raw || f.hand.count>=f.PailLimit) { Complain(FullText); return; }
            int n=Portion(ref drawDebt,f.PickRate,dt);
            if(n==0) return;
            bool golden=f.plots[bed].golden;
            int crop=f.CropSize(bed), got=game.Gather(bed,n);
            if(got==0) return;
            var middle=yard.beds[bed].transform.position;
            for(int i=0;i<Mathf.Min(got,3);i++)
            {
                float a=Random.value*6.28f, r=Random.value*f.StreamWidth*.6f;
                var at=new Vector3(Mathf.Clamp(end.x+Mathf.Cos(a)*r,middle.x-1.9f,middle.x+1.9f),.25f,Mathf.Clamp(end.z+Mathf.Sin(a)*r,middle.z-1.7f,middle.z+1.7f));
                yard.Fly(at,yard.NozzleMouth,Stage.Raw,0,true,.05f);
            }
            pickDirt-=got;
            if(pickDirt<=0) { pickDirt=8; yard.DirtBurst(new Vector3(end.x,.2f,end.z),5,.7f); }
            Swallow(got);
            if(f.plots[bed].soil==Soil.Ripe) return;
            // The last potato of a patch.
            sound.Dig();
            yard.DirtBurst(middle+Vector3.up*.2f,18,1.4f);
            Pop(middle+Vector3.up*.6f,"+"+crop,golden?yellow:cream,golden?38:28,Icon.Raw);
            if(golden) yard.Sparkle(middle+Vector3.up*.5f,1.6f);
        }
        int pickDirt;
        void Finish(int i,Soil soil)
        {
            if(!game.Tend(i)) return;
            yard.BedImpact(i,soil);
            if(soil==Soil.Dug) sound.Click();
            else if(soil==Soil.Planted) sound.Water();
            else if(soil==Soil.Wet) sound.Soil();
            else sound.Dig();
        }

        // What the player holds, in words.
        string FullText => !f.hand.Empty && f.hand.stage!=Stage.Raw?HeldIn+" jest już inny towar   •   PPM   Wrzuć":
            (f.Gear==Gear.Hands?"Masz pełne ręce":f.Gear==Gear.Bucket?"Wiadro jest pełne":f.Gear==Gear.Barrow?"Taczka jest pełna":"Zbiornik jest pełny")+"   •   PPM   Wrzuć do SKUPU";
        string HeldIn => f.Gear==Gear.Hands?"W rękach":f.Gear==Gear.Bucket?"W wiadrze":f.Gear==Gear.Barrow?"Na taczce":"W zbiorniku";
        string EmptyText => f.Gear==Gear.Hands?"Masz puste ręce":f.Gear==Gear.Bucket?"Wiadro jest puste":f.Gear==Gear.Barrow?"Taczka jest pusta":"Zbiornik jest pusty";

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
            if(f.hand.Empty) { if(Input.GetMouseButtonDown(1)) Complain(EmptyText+"   •   LPM   Zbieraj"); return; }
            if(HitMole(from,dir,dt)) return;
            if(Place(aim,out var place) && (place!=Into.Goods || f.workshop))
            {
                ShootInto(place,aim.index,dt);
                return;
            }
            if(f.hand.stage!=Stage.Raw) { if(Input.GetMouseButtonDown(1)) Complain("Towar wrzuć w SKUP albo do skrzyni"); return; }
            // Into the open one by one. Whatever flies over the rim of a chest falls in.
            if(f.Gear==Gear.Bucket)
            {
                if(Portion(ref shotDebt,9,dt)==0) return;
                Vector3 lip=yard.NozzleMouth;
                Vector3 reach=lip-from;
                // Keep the release point on this side of walls, including when looking down.
                if(Physics.SphereCast(from,.09f,reach.normalized,out RaycastHit wall,reach.magnitude,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                    lip=from+reach.normalized*Mathf.Max(0,wall.distance-.02f);
                float spread=Mathf.Sin(f.hand.count*2.4f);
                Vector3 drift=Vector3.ProjectOnPlane(dir,Vector3.up)*1.65f
                    +eye.transform.right*(spread*.48f)+Vector3.down*.7f;
                if(game.Eject(new Loose {x=lip.x,y=lip.y,z=lip.z,vx=drift.x,vy=drift.y,vz=drift.z,
                    wx=5+spread*3,wy=spread*4,wz=-4}))
                {
                    yard.TipBucket();
                    sound.Shot(0);
                }
                return;
            }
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
            if(f.Gear==Gear.Bucket) yard.TipBucket();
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
