using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The plan under Tab: the way of a potato from the field to the customer, who works on it,
    // what holds it back and what to buy about it.
    public sealed partial class Ranch
    {
        static readonly KeyCode[] tipKeys={KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3};
        List<Tip> tips=new List<Tip>();

        // The shop card of a purchase, or -1 when it has no "now and after".
        static int TipKey(Mission m) => m.goal==Goal.Recipe || m.goal==Goal.Workshop || m.goal==Goal.Station?-1:MissionKey(m);
        string TipTitle(Mission m)
        {
            int key=TipKey(m);
            if(key<0) return MissionTitle(m);
            int level=RankOf(key)+1;
            return TitleOf(key)+(key!=LandCard && level>1?", poziom "+level:"");
        }
        string TipHint(Mission m) => m.hint!=""?m.hint:m.goal==Goal.Station?rules.recipes[m.amount-1].description:TipKey(m)>=0?AboutOf(TipKey(m)):"";
        // Recommends only what the shop already shows.
        void RefreshTips()
        {
            shopChapter=f.Chapter;
            foreach(var item in unlocks) if(item.Key!=LandCard && RankOf(item.Key)>0) shopChapter=Mathf.Max(shopChapter,item.Value);
            tips=game.Tips(m => { int key=TipKey(m); return key<0 || Listed(key); });
        }
        void BuyTip(int i)
        {
            if(i>=tips.Count) return;
            var m=tips[i].buy;
            if(f.cash<game.PriceOf(m)) { Notify("Brakuje "+Zl(game.PriceOf(m)-f.cash)+"   •   "+TipTitle(m)); return; }
            if(m.goal==Goal.Workshop || m.goal==Goal.Station) { BuyStation(); return; }
            if(game.Buy(m)) Purchased(MissionKey(m));
        }
        void TipKeys()
        {
            if(!Input.GetKey(KeyCode.Tab)) return;
            for(int i=0;i<tipKeys.Length;i++) if(Input.GetKeyDown(tipKeys[i])) BuyTip(i);
        }

        static string PerMinute(double n) => (n<10?n.ToString("0.#",digits):Number(n))+" / min";
        // Every place on the way of a potato: how much goes through, how full it is, and who is there.
        const float FlowHeight=122;
        void FarmFlow(float x,float y,float w)
        {
            bool lane=f.owns[Farm.Lane];
            int n=(f.workshop?5:3)+(lane?1:0);
            const float gap=24;
            float each=(w-gap*(n-1))/n;
            int weak=game.Weakest==Choke.None?-1:game.Weakest==Choke.Field?0:!f.workshop || game.Weakest==Choke.Hopper?1:game.Weakest==Choke.Belt?2:3;
            if(lane && weak>0) weak++;
            bool narrow=each<130;
            int busy=0;
            for(int i=0;i<f.Area;i++) if(f.plots[i].soil==Soil.Wet || f.plots[i].soil==Soil.Ripe) busy++;
            int at=0;
            void Stage(int icon,string name,string value,string detail,float fill,int people)
            {
                float left=x+at*(each+gap), text=left+(narrow?39:54);
                bool slow=at==weak;
                Paint.Box(left,y,each,FlowHeight,slow?bad:line,11);
                Paint.Box(left+2.5f,y+2.5f,each-5,FlowHeight-5,slow?Hex("6B2F1C"):Hex("44271A"),9);
                Symbol(icon,left+6,y+9,narrow?30:42);
                Text(text,y+8,left+each-text-4,22,name,15,cream,true);
                Text(text,y+28,left+each-text-4,20,people==0?"":people==1?"1 osoba":people+(people<5?" osoby":" osób"),12.5f,muted,true);
                Text(left+6,y+51,each-12,26,value,17,slow?bad:yellow,true,TextAnchor.MiddleCenter);
                Bar(left+10,y+79,each-20,12,fill,slow?bad:good);
                Text(left+6,y+94,each-12,20,detail,12.5f,slow?cream:muted,true,TextAnchor.MiddleCenter);
                if(at<n-1) Symbol(Icon.Next,left+each-1,y+48,26);
                at++;
            }
            int sellers=f.PeopleAt(Post.Stall)+(f.Active(Farm.Driver)?1:0);
            Stage(LandCard,"Pole",PerMinute(game.grown.PerMinute),"rośnie "+busy+" z "+f.Area,(float)busy/f.Area,
                f.PeopleAt(Post.Field)+(f.owns[Farm.Worker] && !f.workerPaused?1:0));
            if(lane) Stage(Farm.Lane,"Taśma",f.InTransit+" szt.","pola "+Mathf.Min(f.Linked,f.Fields)+" z "+f.Fields,(float)f.InTransit/(Farm.BasketLimit*Mathf.Max(1,f.Linked)),0);
            Stage((int)Icon.Crate,"Magazyn",f.CellarCount+" / "+f.CellarLimit,f.workshop?"w leju "+f.hopper+" / "+f.HopperLimit:"ziemniaki do sprzedania",
                (float)f.CellarCount/f.CellarLimit,f.PeopleAt(Post.Store));
            if(f.workshop)
            {
                float speed=game.LineThroughput;
                int motors=0;
                for(int i=0;i<Farm.Machines;i++) if(f.owns[i]) motors++;
                Stage(Farm.Width,lane?"Maszyny":"Taśma",PerMinute(game.packed.PerMinute),speed>0?"może "+PerMinute(speed*60):"silniki "+motors+" z "+f.steps,
                    speed>0?(float)game.packed.PerMinute/(speed*60):(float)motors/f.steps,f.PeopleAt(Post.Belt));
                Stage(Farm.Rack,"Regał",f.GoodsStored+" / "+3*f.RackLimit,"z taśmy "+f.DepotCount+" / "+f.DepotLimit,(float)f.GoodsStored/(3*f.RackLimit),0);
            }
            double made=f.workshop?game.packed.PerMinute:game.grown.PerMinute;
            Stage((int)Icon.Coin,"Sprzedaż",PerMinute(game.shipped.PerMinute),"+"+Zl(game.earning.PerMinute)+" / min",
                made>0?(float)(game.shipped.PerMinute/made):0,sellers);
        }

        void PlanOverlay()
        {
            const float x=20, y=18, w=880;
            float tall=66+FlowHeight+(f.workshop?186:0), team=Team(0,0,false), choices=tips.Count>0?132:0;
            Card(x,y,w,tall+team+choices,dark);
            Text(x+17,y+7,420,30,"Droga ziemniaka",20,yellow,true);
            Text(x+w-437,y+7,420,30,"Ostatnia minuta:  +"+Zl(game.earning.PerMinute),18,game.earning.PerMinute>0?good:muted,true,TextAnchor.MiddleRight);
            FarmFlow(x+14,y+42,w-28);
            float top=y+50+FlowHeight;
            if(f.workshop) { BeltPlan(x,top,w); top+=186; }
            Team(x+14,top+4,true);
            top+=team;
            if(choices>0) TipRow(x+14,top+12,w-28);
        }
        static void Rule(float x,float y,float w) => Paint.Box(x,y,w,2,new Color(1,.88f,.66f,.22f),1);

        // Everybody and everything that works alone, five in a row. Returns the height it takes.
        float Team(float x,float y,bool draw)
        {
            int n=0;
            void Member(int id,string name,string state,bool busy)
            {
                if(!f.owns[id]) return;
                if(draw)
                {
                    float left=x+n%5*171, top=y+10+n/5*40;
                    Symbol(id,left,top,34);
                    Text(left+40,top-1,128,19,name,14,cream,true);
                    Text(left+40,top+16,128,18,state,12.5f,busy?good:muted,true);
                }
                n++;
            }
            string First(int id) { string s=rules.machines[id].label; int c=s.IndexOf(','); return c<0?s:s.Substring(0,c); }
            Member(Farm.Worker,First(Farm.Worker),MajaState,!f.workerPaused && game.WorkerTarget()>=0);
            for(int i=0;i<Farm.Hires;i++)
                Member(Farm.FirstHire+i,First(Farm.FirstHire+i),StaffState(i),f.Working(i) && game.staffJob[i]>=0);
            Member(Farm.Driver,"Kierowca",DriverState(),f.Active(Farm.Driver) && (f.TruckCount>0 || !f.TruckHome));
            Member(Farm.Drone,f.Collectors>1?"Drony × "+f.Collectors:"Dron",FlyerState(Farm.Drone),System.Array.Exists(f.droneTargets,id=>id>0));
            Member(Farm.Digger,"Kopaczka",!f.Active(Farm.Digger)?"Pauza":game.diggingBed>=0?"Kopie":"Czeka na plony",game.diggingBed>=0);
            Member(Farm.Courier,"Kurier",DeviceLabel(Farm.Courier),f.autoCourier && f.courierTimer>0);
            Member(Farm.Kiosk,"Automat",!f.Active(Farm.Kiosk)?"Pauza":f.kioskTimer>0?"Sprzedaje":"Czeka na towar",f.kioskTimer>0);
            if(n==0) return 0;
            if(draw) Rule(x,y,852);
            return 16+(n+4)/5*40;
        }
        string FlyerState(int id) => f.Active(id)?FleetState(id):"Pauza";

        void TipRow(float x,float y,float w)
        {
            Rule(x,y-6,w);
            Text(x+3,y-1,300,24,"Co teraz kupić",16,yellow,true);
            Text(x+w-403,y-1,400,24,"Trzymaj Tab i naciśnij numer",13.5f,muted,true,TextAnchor.MiddleRight);
            for(int i=0;i<tips.Count;i++)
            {
                var m=tips[i].buy;
                int key=TipKey(m), price=game.PriceOf(m);
                float left=x+i*289, top=y+27;
                bool afford=f.cash>=price;
                Paint.Box(left,top,274,78,afford?good:line,11);
                Paint.Box(left+2.5f,top+2.5f,269,73,Hex("44271A"),9);
                Prompt(left+8,top+4,30,28,(i+1).ToString(),16,cream);
                Symbol(MissionIcon(m),left+6,top+34,38);
                Text(left+50,top+4,216,18,tips[i].reason,12.5f,muted,true);
                Text(left+50,top+21,216,24,TipTitle(m),16,cream,true);
                if(key>=0) Text(left+50,top+46,124,24,"teraz "+Effect(key,RankOf(key)),13,muted,true);
                Text(left+172,top+44,94,28,Zl(price),17,afford?good:yellow,true,TextAnchor.MiddleRight);
            }
        }
    }
}
