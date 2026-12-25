using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The window for managing people: hire, train, send to another job, give a break.
    public sealed partial class Ranch
    {
        const float StaffWidth=308, StaffHeight=171;
        static readonly string[] postNames={"Pole","Taśma","Noszenie","Stoisko"};
        static readonly string[] postWork={"sadzi, podlewa, nawozi, zbiera","przyspiesza zapchaną maszynę","dosypuje do leja, wozi nadwyżkę","sprzedaje towar ze skrzyni"};

        static readonly int[] order={1,4,5,6,0,2,3};

        // The K key opens the window from anywhere and closes it again.
        void StaffWindow()
        {
            if(panel==Panel.Store && shopPage==StaffPage) { Open(Panel.Play); return; }
            if(panel!=Panel.Play && panel!=Panel.Store) return;
            if(!PageOpen(StaffPage)) { Notify("Pracownicy pojawią się w rozdziale "+(opensWith[StaffPage]+1)); return; }
            if(panel==Panel.Play) Open(Panel.Store);
            ShowPage(StaffPage);
        }
        void StaffItems(float x,float y)
        {
            // A column on the right with everything that concerns the whole team.
            float side=x+3*(StaffWidth+11)-3, wide=1142-3*(StaffWidth+11);
            Sheet(side,y,wide,PageHeight,sheet,line,3);
            Symbol(Farm.Worker,side+wide/2-38,y+12,76);
            Text(side+10,y+90,wide-20,28,"Twoi ludzie",20,bark,true,TextAnchor.MiddleCenter);
            Text(side+12,y+128,wide-24,20,"Płace dzisiaj",14,soft,true,TextAnchor.MiddleCenter);
            Text(side+12,y+148,wide-24,32,Zl(f.wagesToday),24,bark,true,TextAnchor.MiddleCenter);
            Paragraph(side+14,y+250,wide-28,250,"Rolnicy robią wszystko na grządkach: sadzą, podlewają, nawożą i zbierają. Kto nie ma nic do roboty na swoim miejscu, idzie im pomóc.\n\nGwiazdka pokazuje, w czym kto jest najlepszy: pracuje tam o połowę szybciej.\n\nNarzędzia rolników kupisz w dziale Pole.",14,soft);
            bool rest=!AnyoneWorking;
            if(Button(side+12,y+192,wide-24,42,rest?"Do pracy!":"Przerwa",AnyoneHired,rest?leaf:button))
            {
                if(f.owns[Farm.Worker]) f.workerPaused=!rest;
                for(int i=0;i<Farm.Hires;i++) if(f.owns[Farm.HireId(i)]) f.disabled[Farm.HireId(i)]=!rest;
                if(f.owns[Farm.Driver]) f.disabled[Farm.Driver]=!rest;
                sound.Click();
                Save(false);
            }
            Vector2 At(int n) => new Vector2(x+n%3*(StaffWidth+11),y+n/3*(StaffHeight+4));
            MajaCard(At(0));
            // The farmers first, then everyone around the belt and the goods.
            for(int i=0;i<Farm.Hires;i++) HireCard(order[i],At(i+1));
            DriverCard(At(Farm.Hires+1));
        }
        bool AnyoneHired => f.owns[Farm.Worker] || f.owns[Farm.Driver] || System.Array.Exists(catalog[StaffPage],id=>f.owns[id]);
        bool AnyoneWorking
        {
            get
            {
                if(f.owns[Farm.Worker] && !f.workerPaused || f.Active(Farm.Driver)) return true;
                for(int i=0;i<Farm.Hires;i++) if(f.Working(i)) return true;
                return false;
            }
        }
        // The common part of every card. False while the person is not hired yet.
        bool PersonCard(int id,Vector2 at,string role,string state,bool busy)
        {
            float x=at.x, y=at.y;
            bool owned=f.owns[id], wanted=IsGoal(id);
            Sheet(x,y,StaffWidth,StaffHeight,sheet,wanted?yellow:line,wanted?4:2.6f);
            bool faded=!owned && !Unlocked(id);
            Paint.Box(x+9,y+9,56,56,line,10);
            Paint.Box(x+11,y+11,52,52,faded?Hex("D9CDB8"):Color.Lerp(tabTints[StaffPage],cream,.4f),8);
            Paint.Symbol(id,x+11,y+11,52,faded?new Color(1,1,1,.45f):Color.white);
            string full=rules.machines[id].label;
            int comma=full.IndexOf(',');
            Text(x+74,y+5,owned?164:224,27,(comma<0?full:full.Substring(0,comma))+(owned?"":", "+role),owned?18:16.5f,bark,true);
            if(owned)
            {
                Paint.Box(x+75,y+41,10,10,busy?leaf:Hex("C9A86C"),5);
                Text(x+90,y+35,StaffWidth-98,22,state,13.5f,busy?green:soft,true);
                return true;
            }
            Paragraph(x+74,y+31,StaffWidth-84,40,AboutOf(id),13.5f,soft);
            string need=NeedOf(id);
            if(!Unlocked(id))
            {
                Symbol(Icon.Lock,x+StaffWidth/2-14,y+82,28);
                Text(x+14,y+116,StaffWidth-28,30,"Pojawi się w rozdziale "+(unlocks[id]+1),14.5f,soft,true,TextAnchor.MiddleCenter);
                return false;
            }
            if(need!="") { Text(x+14,y+112,StaffWidth-28,30,"Najpierw: "+need,14.5f,soft,true,TextAnchor.MiddleCenter); return false; }
            Text(x+14,y+84,StaffWidth-28,24,CanBuy(id)?"Możesz zatrudnić od razu":"brakuje "+Zl(CostOf(id)-f.cash),13.5f,soft,true,TextAnchor.MiddleCenter);
            BuyButton(id,x+64,y+112,StaffWidth-128,42);
            return false;
        }
        void Training(int id,Vector2 at,string now,string after)
        {
            float x=at.x+12, y=at.y+StaffHeight-42;
            Paint.Box(x,y-5,StaffWidth-24,2,fold,1);
            Text(x,y-1,150,18,id==Farm.Driver?"Większe auto":"Szkolenie, poziom "+f.Rank(id),12.5f,soft,true);
            if(game.Maxed(id)) { Text(x,y+15,270,22,now+", najwyższy poziom",14,green,true); return; }
            float left=Paint.Width(now,14,true);
            Text(x,y+15,left+2,22,now,14,soft,true);
            Symbol(Icon.Next,x+left+2,y+17,17);
            Text(x+left+22,y+15,110,22,after,14,green,true);
            BuyButton(id,x+168,y+1,116,34);
        }
        void Break(int id,Vector2 at,bool on)
        {
            if(!Toggle(at.x+StaffWidth-70,at.y+11,on)) return;
            if(id==Farm.Worker) f.workerPaused=!f.workerPaused;
            else game.ToggleDevice(id);
            sound.Click();
            Save(false);
        }
        bool Choice(float x,float y,float w,string label,bool chosen) => Button(x,y,w,29,label,true,chosen?yellow:button) && !chosen;

        void HireCard(int hire,Vector2 at)
        {
            int id=Farm.HireId(hire);
            string full=rules.machines[id].label;
            bool on=f.Working(hire);
            if(!PersonCard(id,at,full.Substring(full.IndexOf(',')+2),StaffState(hire),on && (game.staffJob[hire]>=0 || f.PostOf(hire)==Post.Field))) return;
            Break(id,at,on);
            float x=at.x+10, y=at.y+72;
            for(int p=0;p<4;p++)
            {
                float left=x+p*73;
                if(Choice(left,y,70,postNames[p],f.posts[hire]==p) && game.Assign(hire,(Post)p)) { sound.Click(); Save(false); }
                if((int)Farm.Talent(hire)==p) Symbol(Icon.Star,left+54,y-9,20);
            }
            bool talent=f.PostOf(hire)==Farm.Talent(hire);
            Text(x+2,y+31,286,20,postWork[f.posts[hire]]+(talent?", +50%":""),12.5f,talent?green:soft,true);
            Training(id,at,Mathf.RoundToInt(100*f.StaffPace(hire))+"%",Mathf.RoundToInt(100*f.StaffPace(hire)*(1+.2f*f.Rank(id))/f.LevelRate(id))+"%");
        }
        string StaffState(int hire)
        {
            if(!f.Working(hire)) return "Ma przerwę";
            int job=game.staffJob[hire];
            if(job>=0 && game.staffAt[hire]==Post.Field) return game.Helping(hire)?"Pomaga, "+FieldWork(job).ToLower():FieldWork(job);
            switch(f.PostOf(hire))
            {
                case Post.Field: return "Dogląda grządek";
                case Post.Belt: return job<0?"Taśma radzi sobie sama":"Pomaga: "+rules.recipes[job].station.ToLower();
                case Post.Store: return job<0?"Nie ma co nosić":storeWork[job];
                default: return job<0?"Czeka na towar":"Sprzedaje w skupie";
            }
        }
        static readonly string[] storeWork={"Dosypuje do leja","Oddaje obierki","Sprzedaje nadwyżkę ziemniaków","Zbiera rozsypane ziemniaki"};
        string FieldWork(int job) => job<Farm.MaxBeds?BedWork(job):job==Farm.SellJob?"Skrzynia pełna, wiezie do skupu":"Wiezie plon";
        // What a farmer is doing at a bed, in one or two words.
        string BedWork(int bed)
        {
            var p=f.plots[bed];
            string work=p.soil==Soil.Ripe || game.LitterAt(bed)?"Zbiera":p.soil==Soil.Planted?"Podlewa":p.soil==Soil.Wet?p.pests>0?"Strząsa stonkę":"Nawozi":"Sadzi";
            return work+", pole "+(bed/3+1);
        }
        string MajaState
        {
            get
            {
                if(f.workerPaused) return "Ma przerwę";
                int job=game.WorkerTarget();
                return job<0?"Dogląda grządek":FieldWork(job);
            }
        }
        void MajaCard(Vector2 at)
        {
            if(!PersonCard(Farm.Worker,at,"rolniczka",MajaState,!f.workerPaused)) return;
            Break(Farm.Worker,at,!f.workerPaused);
            float x=at.x+10, y=at.y+72;
            Text(x+2,y,82,29,"Nosi plon:",13.5f,bark,true);
            if(!f.workshop) Text(x+84,y,200,29,"do skrzyni na plony",13.5f,soft,true);
            else
                for(int i=0;i<2;i++)
                    if(Choice(x+84+i*103,y,100,i>0?"Lej":f.Active(Farm.Lane)?"Na taśmę":"Skrzynia",f.workerToCellar==(i==0)) && game.ToggleDevice(Farm.Worker)) { sound.Click(); Save(false); }
            Text(x+2,y+31,286,20,"sadzi, podlewa, nawozi, zbiera",12.5f,green,true);
            Training(Farm.Worker,at,Effect(Farm.Worker,f.Rank(Farm.Worker)),Effect(Farm.Worker,f.Rank(Farm.Worker)+1));
        }
        void DriverCard(Vector2 at)
        {
            if(!PersonCard(Farm.Driver,at,"wozi towar",DriverState(),f.Active(Farm.Driver) && (f.TruckCount>0 || !f.TruckHome))) return;
            Break(Farm.Driver,at,f.Active(Farm.Driver));
            float x=at.x+10, y=at.y+72;
            for(int i=0;i<goodsNames.Length;i++)
                if(Choice(x+i*97,y,94,goodsNames[i],f.truckGoods==i) && game.ChooseGoods(i)) { sound.Click(); Save(false); }
            Text(x+2,y+31,286,20,"w mieście sprzedaje o 20% drożej niż skup",12.5f,soft,true);
            Training(Farm.Driver,at,Load(0),Load(1));
            string Load(int more) => Effect(Farm.Driver,f.Rank(Farm.Driver)+more).Split(',')[0];
        }
    }
}
