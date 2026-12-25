using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The window for managing people: hire, train, send to another job, give a break.
    public sealed partial class Ranch
    {
        const float StaffWidth=308, StaffHeight=259;
        static readonly string[] postNames={"Pole","Taśma","Magazyn","Stoisko"};
        static readonly string[] postWork={"sadzi, zbiera, strząsa stonkę","przyspiesza zapchaną maszynę","dosypuje do leja, nosi towar","sprzedaje z regału po zwykłej cenie"};
        static readonly Color button=Hex("8A6A48"), green=Hex("3F7F24");

        // The K key opens the window from anywhere and closes it again.
        void StaffWindow()
        {
            if(panel==Panel.Store && shopPage==StaffPage) { Open(Panel.Play); return; }
            if(panel!=Panel.Play && panel!=Panel.Store) return;
            if(!PageOpen(StaffPage)) { Notify("Pracownicy pojawią się w rozdziale "+(opensWith[StaffPage]+1)); return; }
            if(panel==Panel.Play) Open(Panel.Store);
            shopPage=StaffPage;
        }
        void StaffItems(float x,float y)
        {
            // One wide sheet: the seam between the two papers would run through the cards.
            Paint.Box(x+654,y-2,46,577,Hex("F7E6C2"),0);
            PageTitle(x,y);
            Text(x+500,y+2,200,34,"Płace dzisiaj: "+Zl(f.wagesToday),16,bark,true,TextAnchor.MiddleRight);
            bool rest=!AnyoneWorking;
            if(Button(x+716,y-2,230,38,rest?"Wszyscy do pracy":"Przerwa dla wszystkich",AnyoneHired,rest?leaf:button))
            {
                if(f.owns[Farm.Worker]) f.workerPaused=!rest;
                for(int i=0;i<Farm.Hires;i++) if(f.owns[Farm.FirstHire+i]) f.disabled[Farm.FirstHire+i]=!rest;
                if(f.owns[Farm.Driver]) f.disabled[Farm.Driver]=!rest;
                sound.Click();
                Save(false);
            }
            Vector2 At(int n) => new Vector2(x+n%3*(StaffWidth+11),y+46+n/3*(StaffHeight+9));
            MajaCard(At(0));
            for(int i=0;i<Farm.Hires;i++) HireCard(i,At(i+1));
            DriverCard(At(5));
        }
        bool AnyoneHired => f.owns[Farm.Worker] || f.owns[Farm.Driver] || System.Array.IndexOf(f.owns,true,Farm.FirstHire,Farm.Hires)>=0;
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
            Tile(id,x+10,y+10,78,StaffPage,!owned && !Unlocked(id));
            string full=rules.machines[id].label;
            int comma=full.IndexOf(',');
            Text(x+98,y+9,owned?122:188,30,comma<0?full:full.Substring(0,comma),20,bark,true);
            Text(x+98,y+37,188,21,role,13.5f,soft,true);
            if(owned)
            {
                Paint.Box(x+98,y+68,11,11,busy?leaf:Hex("C9A86C"),6);
                Text(x+114,y+62,172,23,state,14,busy?green:soft,true);
                return true;
            }
            Paragraph(x+14,y+100,StaffWidth-28,60,AboutOf(id),15,bark,TextAnchor.UpperCenter);
            if(!Unlocked(id))
            {
                Symbol(Icon.Lock,x+StaffWidth/2-17,y+160,34);
                Text(x+14,y+200,StaffWidth-28,30,"Pojawi się w rozdziale "+(unlocks[id]+1),15,soft,true,TextAnchor.MiddleCenter);
                return false;
            }
            string need=NeedOf(id);
            if(need!="") { Text(x+14,y+200,StaffWidth-28,30,"Najpierw: "+need,15,soft,true,TextAnchor.MiddleCenter); return false; }
            Text(x+14,y+168,StaffWidth-28,24,CanBuy(id)?"Możesz zatrudnić od razu":"brakuje "+Zl(CostOf(id)-f.cash),13.5f,soft,true,TextAnchor.MiddleCenter);
            BuyButton(id,x+54,y+198,StaffWidth-108,46);
            return false;
        }
        void Training(int id,Vector2 at,string now,string after)
        {
            float x=at.x+12, y=at.y+StaffHeight-46;
            Paint.Box(x,y-8,StaffWidth-24,2,fold,1);
            Text(x,y-3,150,20,id==Farm.Driver?"Większe auto":"Szkolenie, poziom "+f.Rank(id),13,soft,true);
            if(game.Maxed(id)) { Text(x,y+15,270,22,now+", najwyższy poziom",14.5f,green,true); return; }
            float left=Paint.Width(now,14.5f,true);
            Text(x,y+15,left+2,22,now,14.5f,soft,true);
            Symbol(Icon.Next,x+left+2,y+17,18);
            Text(x+left+23,y+15,110,22,after,14.5f,green,true);
            BuyButton(id,x+164,y,120,37);
        }
        void Break(int id,Vector2 at,bool on)
        {
            if(!Toggle(at.x+StaffWidth-70,at.y+11,on)) return;
            if(id==Farm.Worker) f.workerPaused=!f.workerPaused;
            else game.ToggleDevice(id);
            sound.Click();
            Save(false);
        }
        bool Choice(float x,float y,float w,string label,bool chosen) => Button(x,y,w,33,label,true,chosen?yellow:button) && !chosen;

        void HireCard(int hire,Vector2 at)
        {
            int id=Farm.FirstHire+hire;
            string full=rules.machines[id].label;
            bool on=f.Working(hire);
            if(!PersonCard(id,at,full.Substring(full.IndexOf(',')+2),StaffState(hire),on && game.staffJob[hire]>=0)) return;
            Break(id,at,on);
            float x=at.x+12, y=at.y+96;
            for(int p=0;p<4;p++)
            {
                float left=x+p%2*144, top=y+p/2*37;
                if(Choice(left,top,140,postNames[p],f.posts[hire]==p) && game.Assign(hire,(Post)p)) { sound.Click(); Save(false); }
                if((int)Farm.Talent(hire)==p) Symbol(Icon.Star,left+114,top+4,22);
            }
            bool talent=f.PostOf(hire)==Farm.Talent(hire);
            Text(x,y+75,284,21,talent?"Ulubiona praca: +50% szybkości":postWork[f.posts[hire]],13,talent?green:soft,true);
            Training(id,at,Mathf.RoundToInt(100*f.StaffPace(hire))+"%",Mathf.RoundToInt(100*f.StaffPace(hire)*(1+.2f*f.Rank(id))/f.LevelRate(id))+"%");
        }
        string StaffState(int hire)
        {
            if(!f.Working(hire)) return "Ma przerwę";
            if(f.cash<Business.StaffPay) return "Czeka na wypłatę";
            int job=game.staffJob[hire];
            switch(f.PostOf(hire))
            {
                case Post.Field: return job<0?"Nie ma nic do zrobienia":"Pracuje na polu "+(job/3+1);
                case Post.Belt: return !f.workshop?"Garaż jest zamknięty":job<0?"Taśma jest pusta":"Pomaga: "+rules.recipes[job].station.ToLower();
                case Post.Store: return !f.workshop?"Garaż jest zamknięty":job<0?"Nie ma nic do noszenia":job==0?"Dosypuje do leja":"Nosi towar na regał";
                default: return job<0?"Czeka na towar":"Sprzedaje w skupie";
            }
        }
        string MajaState => f.workerPaused?"Ma przerwę":f.rest>0?"Odpoczywa "+Mathf.CeilToInt(f.rest)+" s":game.WorkerTarget()>=0?!f.workerLoad.Empty?"Niesie plon":"Pracuje na polu":
            f.cash<Business.WorkerPay?"Czeka na wypłatę":!f.workerLoad.Empty?"Czeka na miejsce":!game.CanStoreCrop(3)?"Magazyn pełny":"Czeka na plony";
        void MajaCard(Vector2 at)
        {
            if(!PersonCard(Farm.Worker,at,"rolniczka",MajaState,!f.workerPaused && game.WorkerTarget()>=0)) return;
            Break(Farm.Worker,at,!f.workerPaused);
            float x=at.x+12, y=at.y+96;
            Text(x,y-2,284,24,"Dokąd nosi plon",14,bark,true);
            if(!f.workshop) Text(x,y+24,284,30,"Do magazynu przy polu",15,soft,true);
            else
                for(int i=0;i<2;i++)
                    if(Choice(x+i*144,y+26,140,i>0?"Lej":f.Active(Farm.Lane)?"Kosz":"Magazyn",f.workerToCellar==(i==0)) && game.ToggleDevice(Farm.Worker)) { sound.Click(); Save(false); }
            Text(x,y+66,284,24,"Dostawy: "+f.xp+"   zawsze pracuje na polu",13,soft,true);
            Training(Farm.Worker,at,Effect(Farm.Worker,f.Rank(Farm.Worker)),Effect(Farm.Worker,f.Rank(Farm.Worker)+1));
        }
        void DriverCard(Vector2 at)
        {
            if(!PersonCard(Farm.Driver,at,"wozi towar do miasta",DriverState(),f.Active(Farm.Driver) && (f.TruckCount>0 || !f.TruckHome))) return;
            Break(Farm.Driver,at,f.Active(Farm.Driver));
            float x=at.x+12, y=at.y+96;
            Text(x,y-2,284,24,"Co wozi",14,bark,true);
            for(int i=0;i<goodsNames.Length;i++)
                if(Choice(x+i*96,y+26,92,goodsNames[i],f.truckGoods==i) && game.ChooseGoods(i)) { sound.Click(); Save(false); }
            Text(x,y+66,284,24,"Sprzedaje o 20% drożej niż skup",13,soft,true);
            Training(Farm.Driver,at,Effect(Farm.Driver,f.Rank(Farm.Driver)),Effect(Farm.Driver,f.Rank(Farm.Driver)+1));
        }
    }
}
