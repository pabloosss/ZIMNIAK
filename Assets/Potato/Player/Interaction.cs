using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch
    {
        readonly RaycastHit[] nearAim=new RaycastHit[24];
        float pickDelay;
        int collected,bucketPick;
        float gainTime,gainX,gainY;

        void FixedUpdate()
        {
            if(scene) yard.Snapshot();
        }
        Target PointAt()
        {
            Ray ray=new Ray(eye.transform.position,eye.transform.forward);
            Target normal=null;
            bool sweeping=f.owns[Farm.Rake] && Input.GetKey(KeyCode.E) && f.carrying && !f.grip.Present;
            float radius=sweeping?.65f:.14f,limit=f.PickupReach;
            if(Physics.Raycast(ray,out RaycastHit hit,limit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide))
            {
                normal=hit.collider.GetComponent<Target>();
                if(PrizeInSight(ray)) return yard.prize;
                if(hit.distance>Reach && normal && normal.kind!=Kind.Potato) normal=null;
                if(normal && (normal.kind==Kind.Potato || normal.kind==Kind.Bucket)) return normal;
                if(normal && (normal.kind==Kind.Outbox || normal.kind==Kind.Cellar))
                {
                    if(!f.grip.Present && Physics.Raycast(ray,out var front,limit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                        && front.collider.TryGetComponent<Target>(out var loose) && loose.kind==Kind.Potato) return loose;
                    return normal;
                }
                if(hit.collider.isTrigger && Physics.Raycast(ray,out var solid,limit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                {
                    var item=solid.collider.GetComponent<Target>();
                    if(item && item.kind==Kind.Potato) return item;
                    limit=solid.distance;
                }
                else limit=hit.distance;
            }
            if(f.grip.Present || f.hand.count>=f.PailLimit && Input.GetKey(KeyCode.E)) return normal;
            if(sweeping && normal && normal.kind!=Kind.Plot) return normal;
            if(workingBed>=0) return normal;
            // Small aim assist for loose potatoes. A solid surface always wins over a hidden item.
            int n=Physics.SphereCastNonAlloc(ray,radius,nearAim,limit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            float best=radius+.08f;
            for(int i=0;i<n;i++)
            {
                Target t=nearAim[i].collider.GetComponent<Target>();
                if(!t || t.kind!=Kind.Potato) continue;
                var loose=game.Find(t.index);
                if(loose==null || sweeping && !game.Fits(loose.item)) continue;
                Vector3 v=t.transform.position-ray.origin;
                float miss=Vector3.Cross(v,ray.direction).magnitude;
                if(miss>=best || v.magnitude>f.PickupReach) continue;
                if(Physics.Raycast(ray.origin,v,out var blocker,v.magnitude,Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore) && blocker.collider!=nearAim[i].collider) continue;
                normal=t; best=miss;
            }
            return normal;
        }
        void Pop()
        {
            sound.Bucket(f.hand.count);
            collected=gainTime>0?collected+1:1;
            gainTime=.67f;
            gainX=.5f; gainY=.5f;
            if(!aim) return;
            Vector3 p=eye.WorldToViewportPoint(aim.transform.position);
            gainX=p.x; gainY=1-p.y;
        }
        string FitError() =>
            f.hand.count>=f.PailLimit?"Wiadro jest pełne":"W wiadrze jest inny produkt";
        bool AimedThrow => aim && (aim.kind==Kind.Outbox || aim.kind==Kind.Cellar || aim.kind==Kind.Hopper || aim.kind==Kind.Basket || aim.kind==Kind.Bucket && !f.carrying);
        bool ClearToCatch => aim.kind==Kind.Cellar?game.PreviewDeposit()>0:aim.kind==Kind.Hopper?game.PreviewPour()>0:aim.kind==Kind.Basket?game.PreviewLoad(aim.index)>0:
            aim.kind==Kind.Outbox?game.PreviewPut()>0:game.Fits(f.grip);
        int Launch(bool toss,out Vector3 pos,out Vector3 vel)
        {
            Transform cam=eye.transform;
            Vector3 dir=cam.forward;
            Vector3 offset=yard.GripPosition-cam.position;
            pos=cam.position+offset;
            if(Physics.SphereCast(cam.position,.09f,offset.normalized,out var hit,offset.magnitude,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                pos=cam.position+offset.normalized*Mathf.Max(.014f,hit.distance-.025f);
            vel=toss?dir*6.6f+Vector3.up*1.35f:dir*.6f;
            if(toss && AimedThrow)
            {
                Vector3 target=aim.kind==Kind.Cellar?yard.CellarMouth:
                    aim.kind==Kind.Basket?yard.BasketMouth(aim.index):
                    aim.kind==Kind.Hopper?new Vector3(Handling.HopperX,Handling.HopperLip,Handling.LineZ):
                    aim.kind==Kind.Outbox?yard.DepotMouth:new Vector3(f.bucketX,Handling.BucketLip,f.bucketZ);
                Vector3 delta=target-pos;
                float step=Time.fixedDeltaTime;
                int steps=Handling.FlightSteps(delta.magnitude,step);
                vel=new Vector3(Handling.LaunchSpeed(delta.x,0,Handling.Drag,step,steps),
                    Handling.LaunchSpeed(delta.y,Physics.gravity.y,Handling.Drag,step,steps),
                    Handling.LaunchSpeed(delta.z,0,Handling.Drag,step,steps));
                return steps;
            }
            return 0;
        }
        void Throw(bool toss)
        {
            Launch(toss,out var pos,out var vel);
            game.Release(new Loose {x=pos.x,y=pos.y,z=pos.z,vx=vel.x,vy=vel.y,vz=vel.z,wx=4,wy=2,wz=-5});
        }
        // Preview the same damped arc as the throw, clipped by solid obstacles.
        void AimArc()
        {
            int steps=Launch(true,out Vector3 pos,out Vector3 vel);
            float dt=Time.fixedDeltaTime;
            int samples=Mathf.Min(10,steps);
            Vector3 last=pos;
            int mark=1;
            Color dot=ClearToCatch?Models.Hex("B3FF89"):Models.Hex("FF7951");
            for(int i=1;i<=steps;i++)
            {
                vel=(vel+Physics.gravity*dt)*(1-Handling.Drag*dt);
                pos+=vel*dt;
                if(i*samples<mark*steps) continue;
                if(Physics.Linecast(last,pos,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) break;
                last=pos;
                Vector3 p=eye.WorldToViewportPoint(pos);
                if(p.z<=0) break;
                float size=mark==samples?10:4;
                float x=p.x*width-size*.5f,y=(1-p.y)*height-size*.5f;
                Fill(x-1,y-1,size+2,size+2,ink);
                Fill(x,y,size,size,dot);
                mark++;
            }
        }
        void Explore(float dt)
        {
            f.yaw+=Input.GetAxisRaw("Mouse X")*2.15f*sensitivity;
            f.pitch=Mathf.Clamp(f.pitch-Input.GetAxisRaw("Mouse Y")*2.15f*sensitivity,-83,85);
            Look();
            Vector3 move=new Vector3((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),0,
                (Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
            float speed=Input.GetKey(KeyCode.LeftShift)?6.1f:3.85f;
            body.Move((body.transform.TransformDirection(move.normalized)*speed*f.WalkRate-Vector3.up*6)*dt);
            f.playerX=body.transform.position.x; f.playerZ=body.transform.position.z;
            aim=PointAt();
            yard.ClearSelection();
            bucketPick=aim && aim.kind==Kind.Bucket?
                yard.SelectFromPail(new Ray(eye.transform.position,eye.transform.forward)):0;
            Interact(dt);
            yard.Animate(aim,progress,move.sqrMagnitude>0);
            yard.FieldMotion(dt);
        }
        void Interact(float dt)
        {
            bool key=Input.GetKeyDown(KeyCode.E), tap=Input.GetMouseButtonDown(0);
            bool pressed=Input.GetKey(KeyCode.E)||Input.GetMouseButton(0);
            bool secondary=Input.GetMouseButtonDown(1);
            WatchCrank();
            if(!pressed) waitRelease=false;
            pickDelay-=dt;
            if(f.grip.Present || secondary || Input.GetKeyDown(KeyCode.Q) || (aim && aim.kind!=Kind.Plot)) CancelField();
            if(aim && aim.kind==Kind.Sale && Input.GetKeyDown(KeyCode.F))
            {
                int payout=game.DispatchQuote(out int count);
                if(payout>0)
                {
                    yard.ShowShipment();
                    int orders=f.order, money=game.Dispatch();
                    sound.Store();
                    Notify((f.order>orders?"Zamówienie zrealizowane!   ":"")+"Wysłano "+count+" szt.   +"+Zl(money));
                }
                else Notify("Skrzynia na towary jest pusta");
                waitRelease=true;
                return;
            }
            if(aim && (aim.kind==Kind.Station && aim.index<f.steps || aim.kind==Kind.Outbox && f.workshop) && Input.GetKeyDown(KeyCode.F))
            {
                BuyHere(aim.kind==Kind.Outbox?Farm.Depot:aim.index);
                return;
            }
            if(aim && aim.kind==Kind.Cellar && !secondary)
            {
                CellarInput(tap,key);
                return;
            }
            if(aim && aim.kind==Kind.Outbox && f.workshop && !secondary)
            {
                DepotInput(tap,key);
                return;
            }
            if(f.grip.Present)
            {
                progress=0;
                if(key && aim && aim.kind==Kind.Hopper) PourIn();
                else if(key && aim && aim.kind==Kind.Basket) FillBasket(aim.index);
                else if(key)
                {
                    bool close=aim && aim.kind==Kind.Bucket;
                    var picked=f.grip;
                    if(game.Pocket(close)) { yard.MoveOne(picked); Pop(); }
                    else Notify(!f.carrying && !close?"Wyceluj w wiadro":FitError());
                }
                else if(tap || secondary) Throw(tap);
                waitRelease=true;
                return;
            }
            if(tap && bucketPick>0)
            {
                if(game.Withdraw(bucketPick)) { yard.MoveOne(f.grip); sound.Click(); }
                progress=0; waitRelease=true;
                return;
            }
            if(Input.GetKeyDown(KeyCode.Q))
            {
                if(game.Withdraw()) { yard.MoveOne(f.grip); sound.Click(); }
                else Notify("Potrzebujesz wiadra z ziemniakami");
                progress=0; waitRelease=true;
                return;
            }
            if(aim && aim.kind==Kind.Station && aim.index<f.steps && !secondary)
            {
                progress=0;
                CrankInput(dt,tap || key,pressed && !waitRelease);
                return;
            }
            if(secondary && f.carrying) { Drop(); progress=0; waitRelease=true; return; }
            if(aim && aim.kind==Kind.Potato)
            {
                progress=0;
                if(tap || key && !f.carrying)
                {
                    if(game.Pick(aim.index,false)) sound.Click();
                    waitRelease=true;
                }
                else if(f.carrying && Input.GetKey(KeyCode.E) && (key || pickDelay<=0))
                {
                    if(game.Pick(aim.index,true)) Pop();
                    else if(key) Notify(FitError());
                    pickDelay=f.owns[Farm.Rake]?.052f:.103f;
                    waitRelease=true;
                }
                return;
            }
            if(FieldInput(dt,pressed,key || tap)) return;
            var action=Describe(aim);
            if(last!=aim || !pressed || lastAction!=action.label) progress=0;
            last=aim; lastAction=action.label;
            if(waitRelease || !pressed || action.duration<=0) return;
            bool quick=aim.kind!=Kind.Sale || f.Quote(rules)>0;
            progress+=quick?1:dt/action.duration;
            if(progress>=1)
            {
                Use(aim);
                waitRelease=true; progress=0;
            }
        }
    }
}
