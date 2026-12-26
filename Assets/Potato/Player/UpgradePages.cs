using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // The upgrades under Q. A row of places on top follows the potato from the field to the money, with people,
    // drones and the player beside it. Choosing a place shows its upgrades and nothing else.
    public sealed partial class Ranch
    {
        static readonly string[] spotNames={"Pole","Plony","Taśma","Sprzedaż","Cena","Ty","Ludzie","Drony"},
            spotAbout={"Tu rosną ziemniaki","Droga ziemniaków z pola do leja","Tu powstają chipsy","Kto i jak szybko sprzedaje","Ile dostajesz za towar",
                "Ile uniesiesz i jak szybko pracujesz","","Same latają i pomagają"};
        static readonly int[] spotIcons={LandCard,Farm.Silo,FirstLevel+Farm.Tuning,Farm.Driver,(int)Icon.Coin,(int)Icon.Hands,Farm.Worker,Farm.Drone};
        static readonly Color[] spotTints={Hex("63AD3C"),Hex("B98A3E"),Hex("D8452F"),Hex("E8912D"),Hex("DDA21B"),Hex("2E9E92"),Hex("D0704A"),Hex("5B7BD5")};
        // How many places stand on the way of the potato. The rest help everywhere.
        const int WayLength=5;
        const float TopBar=66, StripTop=76, StripHeight=106, SheetTop=190, SheetWidth=1218, CardHeight=146;

        // Every upgrade of a place, always in the same order, so each one keeps its spot on the screen.
        static readonly int[][] spotKeys=SpotKeys();
        static int[][] SpotKeys()
        {
            var all=new int[Farm.Spots][];
            for(int s=0;s<Farm.Spots;s++)
            {
                var keys=new List<int>();
                if(s==(int)Spot.Field) keys.Add(LandCard);
                foreach(int id in Farm.LevelsOf((Spot)s)) keys.Add(FirstLevel+id);
                foreach(int id in Farm.GearOf((Spot)s)) keys.Add(id);
                if(s==(int)Spot.Price) for(int i=1;i<Farm.FlavorCount;i++) keys.Add(FirstFlavor+i);
                if(s==(int)Spot.Line) keys.Add(Farm.Triple);
                all[s]=keys.ToArray();
            }
            return all;
        }
        static int SpotOf(int key) => IsField(key)?(int)Spot.Field:System.Array.FindIndex(spotKeys,keys => System.Array.IndexOf(keys,key)>=0);

        struct Fleck { public float x, y, vx, vy, age, life; public Color color; }
        // What lies under the mouse: written down while drawing, read by the next step of the game.
        struct Offer { public Rect at; public int key; }
        readonly Fleck[] flecks=new Fleck[90];
        readonly List<Offer> offers=new List<Offer>();
        readonly Dictionary<int,float> bounce=new Dictionary<int,float>(), shake=new Dictionary<int,float>();
        readonly int[] spotReady=new int[Farm.Spots];
        readonly List<int> page=new List<int>();
        int spot, nextFleck, boughtRun, hotKey=-1, heldKey=-1;
        float pageAge, holdTime, holdRest, wheelRest;
        bool boughtAny;

        // Without a look at the whole farm the player should land where something can be done.
        void OpenUpgrades()
        {
            hotKey=heldKey=-1;
            boughtAny=false;
            System.Array.Clear(flecks,0,flecks.Length);
            bounce.Clear(); shake.Clear();
            int goal=GoalAffordable?GoalSpot:-1, slow=WeakSpot;
            ShowSpot(goal>=0?goal:slow>=0 && SpotOpen(slow) && ReadyIn(slow)>0?slow:SpotOpen(spot)?spot:0);
        }
        int GoalSpot
        {
            get
            {
                if(goalNow==null || f.Done(goalNow)) return -1;
                if(goalNow.goal==Goal.Station || goalNow.goal==Goal.Workshop || goalNow.goal==Goal.Set) return (int)Spot.Line;
                int key=MissionKey(goalNow);
                return key<0?-1:SpotOf(key);
            }
        }
        // The place that holds the whole farm back, or -1.
        int WeakSpot
        {
            get
            {
                switch(game.Weakest)
                {
                    case Choke.Field: return (int)Spot.Field;
                    case Choke.Hopper: return (int)Spot.Crop;
                    case Choke.Belt: return (int)Spot.Line;
                    case Choke.Shelf: return f.workshop?(int)Spot.Sales:(int)Spot.Crop;
                    default: return -1;
                }
            }
        }
        bool SpotOpen(int s) => s==(int)Spot.Line?f.workshop || IsGoal(0) || CanBuy(0):System.Array.Exists(spotKeys[s],Listed);
        int ReadyIn(int s)
        {
            int n=0;
            foreach(int key in spotKeys[s]) if(Offered(key) && CanBuy(key)) n++;
            if(s==(int)Spot.Field) for(int i=0;i<f.Fields;i++) if(CanBuy(FirstField+i)) n++;
            return n;
        }
        // A machine further down the belt or a recipe nobody can use yet would only be noise.
        bool Offered(int key) => IsFlavor(key)?f.FullLine:IsStation(key)?key==f.steps:Listed(key);
        void ShowSpot(int s)
        {
            Settle();
            spot=s;
            pageAge=0;
            hotKey=-1;
            offers.Clear();
        }
        void StepSpot(int way)
        {
            int s=spot;
            do s=(s+way+Farm.Spots)%Farm.Spots; while(!SpotOpen(s));
            if(s==spot) return;
            ShowSpot(s);
            sound.Click();
        }

        // The size of the view, also before the first frame has been drawn.
        float Tall => height>0?height:760;
        Vector2 MouseAt => new Vector2(Input.mousePosition.x/Paint.Scale,Tall-Input.mousePosition.y/Paint.Scale);

        void UpgradesTick(float dt)
        {
            pageAge+=dt;
            var mouse=MouseAt;
            int over=-1;
            foreach(var o in offers) if(o.at.Contains(mouse)) over=o.key;
            if(over!=hotKey) { hotKey=over; if(over>=0) sound.Tick(); }

            // Buying, once or for as long as the button is held.
            if(Input.GetMouseButtonDown(0) && over>=0) { heldKey=over; holdTime=0; holdRest=.42f; boughtRun=0; Press(over,true); }
            if(!Input.GetMouseButton(0)) Settle();
            else if(heldKey>=0)
            {
                holdTime+=dt;
                holdRest-=dt;
                if(over!=heldKey) Settle();
                else if(holdRest<=0) { holdRest=Mathf.Max(.045f,.16f-.03f*holdTime); if(MaxOf(heldKey)>1) Press(heldKey,false); }
            }

            // From place to place: numbers, the walking keys or the wheel.
            for(int i=0;i<Farm.Spots;i++) if(Input.GetKeyDown(KeyCode.Alpha1+i) && SpotOpen(i) && i!=spot) { ShowSpot(i); sound.Click(); }
            if(Keys.Down(Act.Left) || Input.GetKeyDown(KeyCode.LeftArrow)) StepSpot(-1);
            if(Keys.Down(Act.Right) || Input.GetKeyDown(KeyCode.RightArrow)) StepSpot(1);
            wheelRest-=dt;
            float wheel=Input.mouseScrollDelta.y;
            if(wheel!=0 && wheelRest<=0) { wheelRest=.16f; StepSpot(wheel>0?-1:1); }

            Fade(bounce,dt*2.6f);
            Fade(shake,dt*3);
            for(int i=0;i<flecks.Length;i++)
            {
                ref var c=ref flecks[i];
                if(c.life<=0) continue;
                c.age+=dt;
                if(c.age>=c.life) { c.life=0; continue; }
                c.x+=c.vx*dt; c.y+=c.vy*dt;
                c.vy+=520*dt;
            }
        }
        readonly List<int> fading=new List<int>();
        void Fade(Dictionary<int,float> all,float by)
        {
            if(all.Count==0) return;
            fading.Clear();
            fading.AddRange(all.Keys);
            foreach(int key in fading) if((all[key]-=by)<=0) all.Remove(key);
        }
        static float Part(Dictionary<int,float> all,int key) => all.TryGetValue(key,out float part)?part:0;
        // Writes the farm to the disk once, after the last purchase of a series.
        void Settle()
        {
            heldKey=-1;
            if(!boughtAny) return;
            boughtAny=false;
            Save(false);
        }
        void Press(int key,bool first)
        {
            if(RankOf(key)>=MaxOf(key)) { if(first) sound.Click(); return; }
            if(!Unlocked(key) || !CanBuy(key))
            {
                if(!first) return;
                shake[key]=1;
                sound.Deny();
                // Takes the player to the thing that has to be bought first.
                string need=Unlocked(key)?NeedOf(key):"";
                foreach(var keys in spotKeys) foreach(int other in keys)
                    if(need!="" && Offered(other) && (TitleOf(other)==need || other<Farm.Machines && L("Silnik: ")+L(rules.recipes[other].station)==need)) bounce[other]=1;
                return;
            }
            bool station=IsStation(key), once=station || RankOf(key)==0;
            int stars=f.MasteryStars, sets=f.Sets;
            if(!(station?BuyStation():BuyCard(key))) return;
            boughtRun++;
            bool shine=f.MasteryStars>stars || f.Sets>sets;
            Celebrate(key,once || shine);
            RefreshFarm();
            if(f.Sets>sets) Notify(L("Komplet maszyn!   Cała hala szybsza o ")+Mathf.RoundToInt(100*Farm.SetBonus)+"%");
            else if(f.MasteryStars>stars) Notify(L("Nowa gwiazdka!   Wszystkie ceny +")+Mathf.RoundToInt(100*(float)Farm.StarBonus)+"%");
            if(MaxOf(key)<=RankOf(key) || once || shine) sound.Fanfare();
            else sound.Coin(boughtRun);
            boughtAny=true;
        }
        void RefreshFarm()
        {
            // A new belt comes down from the roof. Nobody should stand under it.
            var at=body.transform.position;
            if(yard.OnBelt(at)) { body.enabled=false; body.transform.position=Yard.Passage(at); body.enabled=true; }
            yard.Refresh(eye,0);
            yard.UpdateCellar(false);
            UpdateEquipment(0);
            RefreshTips();
            goalNow=game.Advice();
            readyClock=0;
        }
        void Celebrate(int key,bool big)
        {
            bounce[key]=1;
            var tint=spotTints[spot];
            var mouse=MouseAt;
            for(int n=0;n<(big?26:10);n++)
            {
                float a=n*2.39996f+pageAge*7, speed=(big?300:210)*(.55f+.45f*((n*7)%10)/10f);
                flecks[nextFleck]=new Fleck {x=mouse.x+Mathf.Cos(a)*20,y=mouse.y+Mathf.Sin(a)*20,vx=Mathf.Cos(a)*speed,vy=Mathf.Sin(a)*speed-150,
                    life=big?.9f:.6f,color=n%3==0?yellow:n%3==1?cream:Color.Lerp(tint,Color.white,.25f)};
                nextFleck=(nextFleck+1)%flecks.Length;
            }
        }

        void UpgradesGui()
        {
            float x=width/2-SheetWidth/2;
            Strip(x);
            if(Paint.Repaint) offers.Clear();
            page.Clear();
            int later=0, soon=-1;
            foreach(int key in spotKeys[spot])
            {
                if(spot==(int)Spot.Line && key<Farm.Machines || key==LandCard) continue;
                if(Offered(key)) page.Add(key);
                else if(!(key<FirstLevel && key!=LandCard && game.Outdated(key)) && !IsFlavor(key))
                {
                    // Of everything that comes later only the nearest is shown.
                    later++;
                    if(soon<0 || unlocks[key]<unlocks[soon]) soon=key;
                }
            }
            if(soon>=0) page.Add(soon);
            bool belt=spot==(int)Spot.Line, people=spot==(int)Spot.People, fields=spot==(int)Spot.Field;
            int across=fields?2:belt?Mathf.Max(3,page.Count):3, rows=(page.Count+across-1)/across;
            float tall=people?546:fields?56+MapTall+16:56+(belt?BeltHeight+10:0)+rows*(CardHeight+10)+6;
            // The sheet hangs on the chosen place.
            Paint.Box(x-1,SheetTop+6,SheetWidth+2,tall+2,new Color(0,0,0,.4f),22);
            Paint.Box(x,SheetTop,SheetWidth,tall,line,20);
            Paint.Box(x+4,SheetTop+4,SheetWidth-8,tall-8,spotTints[spot],17);
            Paint.Box(x+10,SheetTop+10,SheetWidth-20,tall-20,Color.Lerp(spotTints[spot],cream,.76f),12);
            float left=x+22, top=SheetTop+14;
            SpotHeader(left,top,SheetWidth-44);
            top+=44;
            if(people) StaffItems(x+(SheetWidth-PageWidth)/2,top);
            else
            {
                if(belt) { BeltBoard(left,top,SheetWidth-44); top+=BeltHeight+10; }
                if(fields) FieldMap(left,top);
                float near=fields?MapWide+12:0, w=(SheetWidth-44-near-(across-1)*10)/across;
                left+=near;
                for(int i=0;i<page.Count;i++) UpgradeCard(page[i],left+i%across*(w+10),top+i/across*(CardHeight+10),w,CardHeight);
            }
            if(!Paint.Repaint) return;
            foreach(var c in flecks)
            {
                if(c.life<=0) continue;
                float size=12*(1-c.age/c.life);
                Paint.Box(c.x-size/2,c.y-size/2,size,size,c.color,3);
            }
        }
        // The name of the place and its four stars: how many levels are missing to the next one and what it gives.
        void SpotHeader(float x,float y,float w)
        {
            var s=(Spot)spot;
            float wide=Paint.Width(spotNames[spot],25,true);
            Text(x+2,y-2,wide+6,36,spotNames[spot],25,bark,true);
            if(s!=Spot.People) Text(x+wide+16,y,330,34,spotAbout[spot],15,soft,true);
            int stars=f.SpotStarsOf(s), bought=f.Bought(s), all=Farm.LevelsIn(s);
            float at=s==Spot.People?x+wide+20:x+w-468;
            for(int i=0;i<Farm.SpotStars;i++) Paint.Symbol((int)Icon.Star,at+i*27,y+2,30,i<stars?Color.white:new Color(.35f,.22f,.12f,.28f));
            at+=118;
            if(stars==Farm.SpotStars) { Text(at,y,340,34,"Mistrz! Masz tu wszystko.",15.5f,green,true); return; }
            int from=Farm.LevelsFor(s,stars), to=Farm.LevelsFor(s,stars+1);
            Bar(at,y+11,100,13,(float)(bought-from)/(to-from),yellow);
            Text(at+108,y,s==Spot.People?190:250,34,L("jeszcze ")+(to-bought)+L(" do gwiazdki: ceny +")+Mathf.RoundToInt(100*(float)Farm.StarBonus)+"%",14.5f,bark,true);
        }
        void Strip(float x)
        {
            if(readyClock<=0 || pageAge==0) ReadyUpgrades();
            const float gap=22, wide=148, split=24, small=(SheetWidth-WayLength*wide-(WayLength-1)*gap-split-2*8)/3;
            int weak=WeakSpot, goal=GoalSpot;
            for(int i=0;i<Farm.Spots;i++)
            {
                bool way=i<WayLength, open=SpotOpen(i), on=i==spot;
                float w=way?wide:small, left=way?x+i*(wide+gap):x+WayLength*wide+(WayLength-1)*gap+split+(i-WayLength)*(small+8), top=StripTop, h=StripHeight;
                if(way && i+1<WayLength) Symbol(Icon.Next,left+w-3,top+h/2-15,28);
                bool over=open && !on && Paint.Over(left,top,w,h), slow=i==weak && open;
                if(on) Paint.Box(left+w/2-16,top+h-4,32,18,line,4);
                Paint.Box(left,top+4,w,h,new Color(0,0,0,.35f),16);
                Paint.Box(left,top,w,h,slow?bad:line,16);
                Paint.Box(left+3,top+3,w-6,h-6,on?spotTints[i]:over?Hex("7A5236"):open?Hex("5A3A25"):Hex("3B2A1E"),13);
                if(on) Paint.Box(left+3,top+3,w-6,42,new Color(1,1,1,.12f),13);
                Paint.Symbol(PictureOf(spotIcons[i]),left+7,top+8,way?42:34,new Color(1,1,1,open?1:.3f));
                float text=left+(way?54:44);
                Text(text,top+8,left+w-text-8,24,spotNames[i],way?18:16.5f,open?cream:Fade(muted,.6f),true);
                if(!open) { Symbol(Icon.Lock,left+w/2-15,top+56,30); continue; }
                Text(text,top+30,left+w-text-8,20,(i+1).ToString(),12.5f,Fade(cream,.55f),true);
                Text(left+8,top+51,w-16,24,SpotNumber(i),way?17:16,slow?Hex("FFD0BD"):on?Color.white:yellow,true,TextAnchor.MiddleCenter);
                int stars=f.SpotStarsOf((Spot)i);
                for(int k=0;k<Farm.SpotStars;k++) Paint.Symbol((int)Icon.Star,left+w/2-37+k*18,top+75,21,k<stars?Color.white:new Color(0,0,0,.35f));
                if(slow)
                {
                    float tag=Paint.Width("Hamuje",12,true)+18;
                    Paint.Box(left+w/2-tag/2-2,top-10,tag+4,22,line,8);
                    Paint.Box(left+w/2-tag/2,top-8,tag,18,brick,7);
                    Text(left+w/2-tag/2,top-8,tag,17,"Hamuje",12,Color.white,true,TextAnchor.MiddleCenter);
                }
                if(i==goal) Symbol(Icon.Goal,left-7,top-13-3*Mathf.Abs(Mathf.Sin(pageAge*3.4f)),32);
                if(spotReady[i]>0)
                {
                    Paint.Box(left+w-24,top-6,28,28,line,14);
                    Paint.Box(left+w-22,top-4,24,24,Hex("4E9A2B"),12);
                    Text(left+w-24,top-6,28,27,spotReady[i].ToString(),14,Color.white,true,TextAnchor.MiddleCenter);
                }
                if(Paint.Click(left,top,w,h) && !on) { ShowSpot(i); sound.Click(); }
            }
        }
        // One live number for each place.
        string SpotNumber(int s)
        {
            switch((Spot)s)
            {
                case Spot.Field: return PerMinute(game.grown.PerMinute);
                case Spot.Crop: return Number(f.CellarCount)+" / "+Number(f.CellarLimit);
                case Spot.Line: return f.workshop?PerMinute(game.packed.PerMinute):Zl(rules.workshop);
                case Spot.Sales: return PerMinute(game.shipped.PerMinute);
                case Spot.Price: return Money(f.workshop?f.MadePrice(rules,95):f.RawPrice(rules,95));
                case Spot.You: return Number(Farm.TankAt(f.Rank(Farm.Pail)))+L(" szt.");
                case Spot.People:
                    int n=f.owns[Farm.Worker]?1:0;
                    for(int i=0;i<Farm.Hires;i++) if(f.owns[Farm.HireId(i)]) n++;
                    return n+L(" z ")+(Farm.Hires+1);
                default: return (f.Collectors+(f.owns[Farm.Guard]?1:0)+(f.owns[Farm.Cargo]?1:0)).ToString();
            }
        }
    }
}
