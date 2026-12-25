using UnityEngine;

namespace Potato
{
    // Looking, walking and everything done with a key or a single click. The vacuum has its own file.
    public sealed partial class Ranch
    {
        const float ShotReach=7.5f;
        readonly RaycastHit[] wideAim=new RaycastHit[16];
        bool near;              // The target can be touched, not only shot at.
        bool handsBusy;         // This press of the mouse has already done something else than drawing in.

        void FixedUpdate()
        {
            if(scene) yard.Snapshot();
        }
        // Places that the right button can shoot into.
        static bool Takes(Target t) => t && (t.kind==Kind.Sale || t.kind==Kind.Cellar || t.kind==Kind.Hopper || t.kind==Kind.Basket ||
            t.kind==Kind.Outbox || t.kind==Kind.Board);
        Target PointAt()
        {
            Ray ray=new Ray(eye.transform.position,eye.transform.forward);
            near=true;
            if(PrizeInSight(ray)) return yard.prize;
            float limit=ShotReach;
            if(Physics.Raycast(ray,out RaycastHit hit,ShotReach,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide))
            {
                var t=hit.collider.GetComponent<Target>();
                near=hit.distance<=Reach;
                if(t && (near || Takes(t) || t.kind==Kind.Plot && hit.distance<=f.PickupReach)) return t;
                limit=hit.distance;
            }
            near=false;
            if(f.hand.Empty) return null;
            // With something in the tank a chest or a stall next to the crosshair is good enough.
            int n=Physics.SphereCastNonAlloc(ray,.3f,wideAim,limit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            Target best=null;
            float distance=float.MaxValue;
            for(int i=0;i<n;i++)
            {
                var t=wideAim[i].collider.GetComponent<Target>();
                if(!Takes(t) || wideAim[i].distance>=distance) continue;
                distance=wideAim[i].distance; best=t;
            }
            return best;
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
            Interact(dt);
            if(panel==Panel.Play) Stream(dt);
            yard.Animate(move.sqrMagnitude>0,dt);
            yard.FieldMotion(dt);
        }
        // The next level of whatever stands under the crosshair, or -1.
        int BuyableHere()
        {
            if(!aim || !near) return -1;
            switch(aim.kind)
            {
                case Kind.Station: return aim.index<f.steps?aim.index:-1;
                case Kind.Outbox: return f.workshop?Farm.Depot:-1;
                case Kind.Cellar: return Unlocked(Farm.Silo)?Farm.Silo:-1;
                case Kind.Hopper: return Unlocked(Farm.Intake)?Farm.Intake:-1;
                case Kind.Basket: return Unlocked(Farm.Lane)?Farm.Lane:-1;
                case Kind.Truck: return f.owns[Farm.Driver]?Farm.Driver:-1;
                case Kind.Bell: return Farm.Bell;
                default: return -1;
            }
        }
        void Interact(float dt)
        {
            bool key=Input.GetKeyDown(KeyCode.E), tap=Input.GetMouseButtonDown(0);
            bool pressed=Input.GetKey(KeyCode.E) || Input.GetMouseButton(0);
            WatchCrank();
            if(!pressed && !Input.GetMouseButton(1)) waitRelease=handsBusy=false;
            if(!aim || waitRelease) return;
            if(aim.kind==Kind.Plot) { FieldKeys(); return; }
            if(!near) return;
            if(Input.GetKeyDown(KeyCode.F))
            {
                int next=BuyableHere();
                if(next>=0) BuyHere(next);
                else if(aim.kind==Kind.Sale) SellChest();
                return;
            }
            if(aim.kind==Kind.Station && aim.index<f.steps)
            {
                handsBusy|=tap;
                CrankInput(dt,tap || key,pressed);
                return;
            }
            if(aim.kind==Kind.Cellar) { if(key) CellarKey(); return; }
            if(aim.kind==Kind.Outbox && f.workshop) { if(key || Input.GetKeyDown(KeyCode.R)) DepotKey(key); return; }
            // The mouse belongs to the vacuum. Everything that opens or costs money waits for the key.
            if(!key || Describe(aim).duration<=0) return;
            handsBusy=waitRelease=true;
            Use(aim);
        }
        void SellChest()
        {
            int payout=game.StockQuote(out int count);
            if(payout<=0) { Notify("Skrzynia na towary jest pusta"); return; }
            yard.ShowShipment();
            int orders=f.order, money=game.SellStock();
            sound.Coin(3);
            Pop(yard.StallTop,"+"+Zl(money),yellow,34);
            if(f.order>orders) Notify("Zamówienie zrealizowane!");
        }
    }
}
