using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Every drone the player can own, and the deck where they wait for work.
    public sealed partial class Yard
    {
        sealed class Copter
        {
            public Transform body, tool;
            public readonly Transform[] fans=new Transform[4];
            public MeshRenderer led;
            public Vector3 home, leave, goal;
            public float trip, span;
        }
        const int RainPad=Farm.MaxCollectors, GuardPad=RainPad+1, CargoPad=RainPad+2, Pads=RainPad+3;
        const float DeckHeight=1.95f;
        static readonly Vector3 Deck=new Vector3(-8.5f,0,-6.35f);
        static readonly string[] shells={Milk,"FFE2A6","CDE8D5","F3C9B4","D6DCF0","8FD3F2","E8604A","FFC247"};
        readonly Copter[] fleet=new Copter[Pads];
        Transform deck, dish, radarArm, rain, parcel;
        readonly Transform[] drops=new Transform[6];
        int seenCargo;

        void BuildFleet()
        {
            deck=m.Group(root,"Stacja dronów",Deck);
            for(int s=-1;s<=1;s+=2) for(int j=-1;j<=1;j+=2)
                m.Can(deck,s*.92f,DeckHeight*.5f,j*1.78f,.12f,DeckHeight,Wood);
            m.Box(deck,0,DeckHeight-.07f,0,2.2f,.14f,3.96f,Oak);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(deck,s*1.1f,DeckHeight,0,.07f,.18f,4.02f,Pine);
                m.Box(deck,0,DeckHeight,s*1.98f,2.2f,.18f,.07f,Pine);
                m.Box(deck,.92f,1.05f,s*.9f,.06f,.08f,1.9f,Wood).localEulerAngles=Vector3.right*(s*38);
            }
            m.Box(deck,1.13f,1.55f,0,.05f,.42f,1.72f,Pine);
            m.Sign(m.Group(deck,"Tablica",new Vector3(1.17f,1.55f,0)),"DRONY",0,0,0,.3f).transform.parent.localEulerAngles=Vector3.up*-90;
            for(int i=0;i<Pads;i++)
            {
                var pad=Pad(i)-Deck;
                m.Can(deck,pad.x,DeckHeight+.005f,pad.z,.78f,.02f,"54483F");
                m.Can(deck,pad.x,DeckHeight+.012f,pad.z,.6f,.02f,i<RainPad?Gold:i==RainPad?"4FB4E0":i==GuardPad?Red:Pine);
                m.Can(deck,pad.x,DeckHeight+.019f,pad.z,.46f,.02f,"54483F");
            }
            // The mast grows into a radar with the first level of the station.
            dish=m.Group(deck,"Radar",new Vector3(-1.02f,DeckHeight,1.9f));
            m.Can(dish,0,.6f,0,.09f,1.3f,Tin);
            radarArm=m.Group(dish,"Antena",Vector3.up*1.28f);
            m.Round(radarArm,0,.05f,-.05f,.58f,.5f,.14f,Milk).localEulerAngles=Vector3.right*-18;
            m.Can(radarArm,0,.05f,-.2f,.04f,.22f,Dark).localEulerAngles=Vector3.right*90;
            m.Round(radarArm,0,.05f,-.32f,.09f,.09f,.09f,Red);

            for(int i=0;i<Pads;i++) fleet[i]=BuildCopter(i);
            FleetView(0);
        }
        static Vector3 Pad(int i) => Deck+new Vector3(i%2==0?.53f:-.53f,DeckHeight+.17f,-1.42f+i/2*.95f);

        Copter BuildCopter(int i)
        {
            var d=new Copter {home=Pad(i)};
            var body=d.body=m.Group(root,i<RainPad?"Dron zbieracz "+(i+1):i==RainPad?"Dron deszczowy":i==GuardPad?"Dron strażnik":"Dron dostawczy",d.home);
            float size=i==CargoPad?1.28f:i<RainPad?1:1.1f;
            m.Round(body,0,.047f,0,.42f*size,.231f,.36f*size,shells[i]);
            m.Can(body,0,-.045f,0,.32f*size,.11f,i==GuardPad?Dark:Pine);
            m.Can(body,0,-.114f,0,.21f*size,.058f,Dark);
            d.led=m.Round(body,0,.016f,-.158f*size,.117f,.065f,.054f,Gold).GetComponent<MeshRenderer>();
            d.tool=m.Group(body,"Narzędzie",Vector3.down*.087f);
            for(int j=0;j<4;j++)
            {
                var arm=m.Group(body,"Ramię",Vector3.zero);
                arm.localEulerAngles=Vector3.up*(45+j*90);
                m.Box(arm,0,.04f,.197f*size,.053f,.049f,.27f*size,Tin);
                m.Can(arm,0,.055f,.322f*size,.088f,.1f,Dark);
                d.fans[j]=m.Box(arm,0,.114f,.322f*size,.35f*size,.016f,.038f,j%2==0?Gold:Milk);
                if(i>=RainPad) continue;
                var hook=m.Group(d.tool,"Pazur",Vector3.zero);
                hook.localEulerAngles=arm.localEulerAngles;
                m.Box(hook,0,-.085f,.133f,.03f,.199f,.045f,Gold).localEulerAngles=Vector3.left*16;
                m.Box(hook,0,-.19f,.113f,.031f,.033f,.112f,Dark);
            }
            if(i==RainPad)
            {
                m.Can(d.tool,0,-.05f,0,.34f,.2f,"4FB4E0");
                m.Can(d.tool,0,-.17f,0,.46f,.035f,Tin);
                rain=m.Group(body,"Deszcz",Vector3.zero);
                for(int j=0;j<drops.Length;j++) drops[j]=m.Round(rain,0,0,0,.045f,.15f,.045f,"8FDCF5");
            }
            else if(i==GuardPad)
            {
                // A pair of eyes and a horn to scare beetles away.
                for(int s=-1;s<=1;s+=2)
                {
                    m.Round(body,s*.09f,.09f,-.17f,.12f,.12f,.06f,Milk);
                    m.Round(body,s*.09f,.09f,-.205f,.055f,.06f,.03f,Dark);
                }
                m.Can(d.tool,0,-.05f,-.06f,.16f,.2f,Gold).localEulerAngles=Vector3.right*62;
            }
            else if(i==CargoPad)
            {
                for(int s=-1;s<=1;s+=2) m.Box(d.tool,s*.19f,-.06f,0,.03f,.2f,.03f,Dark);
                parcel=m.Group(d.tool,"Paczki",Vector3.down*.3f);
                m.Box(parcel,0,0,0,.46f,.3f,.36f,Oak);
                m.Box(parcel,0,0,0,.09f,.31f,.37f,Red);
            }
            return d;
        }

        public void FleetView(float dt)
        {
            SetVisible(deck,f.AnyDrone);
            SetVisible(dish,f.owns[Farm.Station]);
            if(f.owns[Farm.Station]) radarArm.Rotate(0,dt*(50+10*f.Rank(Farm.Station)),0);
            for(int i=0;i<Farm.MaxCollectors;i++)
            {
                bool owned=i<f.Collectors;
                SetVisible(fleet[i].body,owned);
                if(owned) Collector(i,dt);
            }
            RainFlight(dt);
            GuardFlight(dt);
            CargoFlight(dt);
        }

        // Fans stop only on the deck. The lamp shows red for a pause and green for work.
        bool Awake(int pad,int id,float dt,bool busy,bool blocked=false)
        {
            var d=fleet[pad];
            SetVisible(d.body,f.owns[id]);
            if(!f.owns[id]) return false;
            bool on=f.Active(id);
            d.led.sharedMaterial=m.Paint(!on || blocked?Red:busy?"ADFF99":Gold);
            if(!on)
            {
                Fly(d,d.home,dt,4);
                if((d.body.position-d.home).sqrMagnitude<.01f) return false;
            }
            for(int j=0;j<d.fans.Length;j++) d.fans[j].Rotate(0,dt*(j%2==0?1610:-1610),0);
            return on;
        }
        static void Fly(Copter d,Vector3 to,float dt,float speed)
        {
            if(dt<=0) return;
            var from=d.body.position;
            d.body.position=Vector3.MoveTowards(from,to,dt*speed);
            // Lean into the flight.
            var way=to-from;
            way.y=0;
            float lean=Mathf.Clamp01(way.magnitude*.5f)*14;
            var tilt=way.sqrMagnitude>.01f?Quaternion.AngleAxis(lean,Vector3.Cross(Vector3.up,way.normalized)):Quaternion.identity;
            d.body.rotation=Quaternion.Slerp(d.body.rotation,tilt,Mathf.Clamp01(dt*7));
        }

        void Collector(int i,float dt)
        {
            var d=fleet[i];
            var p=game.droneTarget[i];
            if(!Awake(i,Farm.Drone,dt,p!=null,f.CellarCount>=f.CellarLimit)) return;

            // Reuse the physical bodies. Their new destination is resolved by
            // DrawTubers even if the intake has moved the crop to a machine.
            const float flight=.68f;
            if(dt>0)
                for(int n=0,mine=0;n<game.gatheredCount;n++)
                {
                    if(game.gatheredBy[n]!=i) continue;
                    int basket=game.gatheredTo[n];
                    if(!bodies.TryGetValue(game.gathered[n],out var v) || !v.free) continue;
                    v.start=v.body.position;
                    if(basket>=0) PourIntoBasket(v.start,basket,1);
                    Park(v);
                    v.flight=v.duration=flight+mine++*.016f;
                    v.arc=1.04f;
                    // Fly home with the catch only from the spot where it lay. On a large farm the next
                    // potatoes are ready before the drone lands, and restarting the return from the
                    // air kept it hopping above the store.
                    var gap=d.body.position-v.start;
                    gap.y=0;
                    if(mine>1 || d.trip>0 || gap.sqrMagnitude>1.7f) continue;
                    d.leave=d.body.position;
                    d.goal=basket>=0?BasketMouth(basket):CellarMouth(0);
                    d.trip=d.span=Mathf.Max(basket>=0?flight*.6f:flight,Vector3.Distance(d.leave,d.goal)/20);
                }
            if(d.trip>0)
            {
                d.trip=Mathf.Max(0,d.trip-dt);
                float t=1-d.trip/d.span;
                d.body.position=Vector3.Lerp(d.leave,d.goal+Vector3.up*(.5f+.28f*i),Mathf.SmoothStep(0,1,t))+
                    Vector3.up*(1.04f*Mathf.Sin(t*Mathf.PI));
                return;
            }
            float cycle=f.droneCycles[i];
            Vector3 dest=p==null?d.home:new Vector3(p.x,Mathf.Lerp(1.65f,p.y+.35f,Mathf.InverseLerp(.79f,1,cycle)),p.z);
            if(p!=null) dest.y+=Mathf.Sin(Time.time*5+i)*.032f;
            // Keep the grab aligned with the harvest clock, but never faster than the eye can follow.
            float speed=7;
            if(p!=null && dt>0)
            {
                float remaining=(.92f-cycle)*game.rules.machines[Farm.Drone].seconds/f.DroneRate;
                speed=Mathf.Clamp(Vector3.Distance(d.body.position,dest)/Mathf.Max(dt,remaining),9,24);
            }
            Fly(d,dest,dt,speed);
        }

        void RainFlight(float dt)
        {
            var d=fleet[RainPad];
            int bed=game.rainBed;
            bool work=Awake(RainPad,Farm.Rain,dt,bed>=0);
            if(work)
            {
                if(bed<0) Fly(d,d.home,dt,5);
                else Fly(d,beds[bed].transform.position+new Vector3(Mathf.Sin(Time.time*1.7f)*.5f,1.75f,Mathf.Cos(Time.time*1.3f)*.2f),dt,14);
            }
            bool pouring=work && bed>=0 && (d.body.position-beds[bed].transform.position).sqrMagnitude<4.6f;
            SetVisible(rain,pouring);
            if(!pouring) return;
            for(int j=0;j<drops.Length;j++)
            {
                float t=Mathf.Repeat(Time.time*1.9f+j*.37f,1);
                drops[j].localPosition=new Vector3(Mathf.Cos(j*2.4f)*(.13f+.25f*t),-.3f-1.2f*t,Mathf.Sin(j*2.4f)*(.13f+.25f*t));
            }
        }

        void GuardFlight(float dt)
        {
            var d=fleet[GuardPad];
            int bed=game.guardBed;
            if(!Awake(GuardPad,Farm.Guard,dt,bed>=0)) return;
            if(bed>=0)
            {
                // Circle above the beetles, then dive.
                float a=Time.time*4, dive=Mathf.InverseLerp(.7f,1,f.guardCycle);
                Fly(d,beds[bed].transform.position+new Vector3(Mathf.Cos(a)*.7f*(1-dive),Mathf.Lerp(1.5f,.75f,dive),Mathf.Sin(a)*.5f*(1-dive)),dt,13);
                return;
            }
            int watched=Mathf.FloorToInt(Time.time/5)*7%f.Area;
            Fly(d,beds[watched].transform.position+Vector3.up*(2.4f+.15f*Mathf.Sin(Time.time*2)),dt,2.6f);
        }

        void CargoFlight(float dt)
        {
            var d=fleet[CargoPad];
            const float trip=3.8f;
            bool work=Awake(CargoPad,Farm.Cargo,dt,game.cargoSlot>=0 || d.trip>0);
            int flown=game.CargoFlights;
            if(work && flown!=seenCargo && d.trip<=0 && dt>0) { d.trip=trip; d.leave=d.body.position; }
            seenCargo=flown;
            bool loaded=d.trip>trip*.5f;
            SetVisible(parcel,work && loaded);
            if(!work) { d.trip=0; return; }
            var shelf=new Vector3(Handling.X(0),2.25f,1.05f);
            if(d.trip<=0) { Fly(d,game.cargoSlot>=0?shelf+Vector3.up*(.05f*Mathf.Sin(Time.time*3)):d.home,dt,7); return; }
            // Out to the town over the road, then back for the next packs.
            d.trip=Mathf.Max(0,d.trip-dt);
            float t=1-d.trip/trip, away=t<.5f?Mathf.SmoothStep(0,1,t*2):Mathf.SmoothStep(0,1,2-t*2);
            var town=new Vector3(31,10.5f,-12);
            d.body.position=Vector3.Lerp(t<.5f?d.leave:shelf,town,away);
            d.body.rotation=Quaternion.Euler(0,0,(t<.5f?-1:1)*16*Mathf.Sin(away*Mathf.PI));
        }
    }
}
