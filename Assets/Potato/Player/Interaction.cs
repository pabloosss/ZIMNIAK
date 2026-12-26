using UnityEngine;

namespace Potato
{
    // Looking, walking and everything done with a key or a single click. Carrying has its own file.
    public sealed partial class Ranch
    {
        const float ShotReach=7.5f;
        readonly RaycastHit[] wideAim=new RaycastHit[16];
        bool near;              // The target can be touched, not only shot at.
        bool handsBusy;         // This press of the mouse has already done something else than drawing in.
        bool atMachine;         // This press of the mouse began at a machine.

        void FixedUpdate()
        {
            if(scene) yard.Snapshot();
        }
        // Places that the right button can shoot into.
        static bool Takes(Target t) => t && (t.kind==Kind.Sale || t.kind==Kind.Cellar || t.kind==Kind.Hopper || t.kind==Kind.Basket ||
            t.kind==Kind.Outbox || t.kind==Kind.Board || t.kind==Kind.Truck);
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
            f.pitch=Mathf.Clamp(f.pitch-Input.GetAxisRaw("Mouse Y")*2.15f*(inverted?-sensitivity:sensitivity),-83,85);
            Look();
            Vector3 move=new Vector3(Keys.Way(Act.Left,Act.Right),0,Keys.Way(Act.Back,Act.Forward));
            // Running is held, or switched on until the player stops.
            if(!runSwitch) running=Keys.Held(Act.Run);
            else if(Keys.Down(Act.Run)) running=!running;
            else if(move.sqrMagnitude==0) running=false;
            if(f.riding) DriveTick(dt);
            else
            {
                float speed=running?6.1f:3.85f;
                body.Move((body.transform.TransformDirection(move.normalized)*speed*f.WalkRate-Vector3.up*6)*dt);
            }
            var high=eye.transform.localPosition;
            high.y=Mathf.MoveTowards(high.y,f.riding?SeatHigh:StandHigh,dt*2.4f);
            eye.transform.localPosition=high;
            f.playerX=body.transform.position.x; f.playerZ=body.transform.position.z;
            aim=PointAt();
            Interact(dt);
            if(panel==Panel.Play) Stream(dt);
            yard.Animate(move.sqrMagnitude>0 && !f.riding,dt);
            yard.FieldMotion(dt);
        }
        // The upgrade that stands under the crosshair: a machine, a chest, a basket or the van. Otherwise -1.
        int BuyableHere()
        {
            if(!aim || !near) return -1;
            switch(aim.kind)
            {
                case Kind.Station: return MachineHere;
                case Kind.Cellar: return Unlocked(Farm.Silo)?Farm.Silo:-1;
                case Kind.Hopper: return Unlocked(Farm.Intake)?Farm.Intake:-1;
                case Kind.Basket: return Unlocked(Farm.Lane)?Farm.Lane:-1;
                case Kind.Hall: return game.MissingRequirement(Farm.Belts)==""?Farm.Belts:-1;
                case Kind.Truck: return f.owns[Farm.Driver]?Farm.Driver:-1;
                default: return -1;
            }
        }
        // One key does everything that the mouse does not: it buys, opens, rings and picks up.
        void Interact(float dt)
        {
            bool key=Keys.Down(Act.Use), held=Keys.Held(Act.Use);
            if(!held && !Keys.Held(Act.Take) && !Keys.Held(Act.Throw)) waitRelease=handsBusy=false;
            // The mouse belongs to the vacuum. Only at a machine does it turn the crank,
            // and even there it first picks up what has rolled under the belt.
            if(Keys.Down(Act.Take)) atMachine=!waitRelease && MachineHere>=0;
            if(atMachine && Keys.Held(Act.Take) && MachineHere>=0 && !handsBusy)
                handsBusy=!yard.LooseAhead(eye.transform.position,eye.transform.forward,f.PickupReach,f.StreamWidth);
            CrankTick(dt);
            if(!key || waitRelease) return;
            if(f.riding && (!aim || !near || aim.kind==Kind.Plot)) { Dismount(); return; }
            if(!aim || !near) return;
            int level=BuyableHere();
            if(level>=0?BuyHere(level):Use(aim)) yard.Press();
        }
        bool SellChest()
        {
            int payout=game.StockQuote(out _);
            if(payout<=0) { Notify("Skrzynia na towary jest pusta"); return false; }
            yard.ShowShipment();
            int orders=f.order, money=game.SellStock();
            sound.Coin(3);
            Pop(yard.StallTop,"+"+Zl(money),yellow,40,Icon.Coin);
            if(f.order>orders) Notify("Zamówienie zrealizowane!");
            return true;
        }
    }
}
