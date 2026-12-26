using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // The page about people: hire, train, send to another job, give a break.
    public sealed partial class Ranch
    {
        const float StaffWidth=(PageWidth-2*Gap)/3, StaffHeight=152;
        static readonly string[] postNames={"Pole","Taśma","Noszenie","Stoisko"};
        static readonly int[] postIcons={FirstLevel+Farm.Compost,FirstLevel+Farm.Tuning,Farm.Silo,(int)Icon.Coin};
        static readonly int[] order={1,4,5,6,0,2,3};

        void StaffItems(float x,float y)
        {
            // The title and the stars stand in the header above.
            y-=44;
            Text(x+PageWidth-470,y,240,34,L("Płace dzisiaj   ")+Zl(f.wagesToday),16.5f,soft,true,TextAnchor.MiddleRight);
            bool rest=!AnyoneWorking;
            if(Button(x+PageWidth-212,y-3,212,38,rest?"Wszyscy do pracy!":"Przerwa dla wszystkich",AnyoneHired,rest?leaf:button))
            {
                if(f.owns[Farm.Worker]) f.workerPaused=!rest;
                for(int i=0;i<Farm.Hires;i++) if(f.owns[Farm.HireId(i)]) f.disabled[Farm.HireId(i)]=!rest;
                if(f.owns[Farm.Driver]) f.disabled[Farm.Driver]=!rest;
                sound.Click();
                Save(false);
            }
            Vector2 At(int n) => new Vector2(x+n%3*(StaffWidth+Gap),y+46+n/3*(StaffHeight+9));
            // The farmers first, then everyone around the belt and the goods.
            if(PersonCard(Farm.Worker,At(0),"rolniczka",MajaState,!f.workerPaused)) Duty(At(0),FirstLevel+Farm.Compost,"Dba o pole");
            for(int i=0;i<Farm.Hires;i++) HireCard(order[i],At(i+1));
            if(PersonCard(Farm.Driver,At(Farm.Hires+1),"wozi towar",DriverState(),f.Active(Farm.Driver) && (f.TruckCount>0 || !f.TruckHome)))
                Duty(At(Farm.Hires+1),Farm.Fame,"W mieście sprzedaje o 20% drożej");
        }
        bool AnyoneHired => f.owns[Farm.Worker] || f.owns[Farm.Driver] || System.Array.Exists(order,i => f.owns[Farm.HireId(i)]);
        bool AnyoneWorking
        {
            get
            {
                if(f.owns[Farm.Worker] && !f.workerPaused || f.Active(Farm.Driver)) return true;
                for(int i=0;i<Farm.Hires;i++) if(f.Working(i)) return true;
                return false;
            }
        }
        // A big portrait, what the person is doing, a break and the next training. False while not hired yet.
        bool PersonCard(int id,Vector2 at,string role,string state,bool busy)
        {
            float x=at.x, y=at.y;
            const float left=112;
            bool owned=f.owns[id], open=Unlocked(id);
            string need=NeedOf(id);
            Sheet(x,y,StaffWidth,StaffHeight,owned?sheet:Hex("EFDFBB"),IsGoal(id)?yellow:line,IsGoal(id)?4:2.6f);
            Paint.Box(x+10,y+10,92,92,line,16);
            Paint.Box(x+13,y+13,86,86,owned?Color.Lerp(spotTints[(int)Spot.People],cream,.35f):Hex("D9C6A0"),14);
            Paint.Symbol(id,x+14,y+14,84,owned || open?Color.white:new Color(1,1,1,.4f));
            string full=rules.machines[id].label;
            int comma=full.IndexOf(',');
            Text(x+left,y+7,StaffWidth-left-(owned?82:12),30,(comma<0?L(full):L(full.Substring(0,comma)))+(owned?"":", "+L(role)),19,bark,true);
            if(!owned)
            {
                Paragraph(x+left,y+38,StaffWidth-left-14,44,AboutOf(id),14.5f,soft);
                if(!open) Text(x+14,y+108,StaffWidth-28,34,L("Pojawi się w rozdziale ")+(unlocks[id]+1),15,soft,true,TextAnchor.MiddleCenter);
                else if(need!="") Text(x+14,y+108,StaffWidth-28,34,L("Najpierw: ")+L(need),15,soft,true,TextAnchor.MiddleCenter);
                else BuyButton(id,x+left,y+104,StaffWidth-left-14,38);
                return false;
            }
            Paint.Box(x+left+1,y+44,11,11,busy?leaf:Hex("C9A86C"),6);
            Text(x+left+18,y+38,StaffWidth-left-26,23,state,14.5f,busy?green:soft,true);
            if(Toggle(x+StaffWidth-70,y+9,id==Farm.Worker?!f.workerPaused:f.Active(id)))
            {
                if(id==Farm.Worker) f.workerPaused=!f.workerPaused; else game.ToggleBreak(id);
                sound.Click();
                Save(false);
            }
            string now=id==Farm.Driver?f.TruckLoad.ToString():Effect(id,f.Rank(id)), then=id==Farm.Driver?f.TruckAt(f.Rank(id)+1).ToString():Effect(id,f.Rank(id)+1);
            if(game.Maxed(id)) { Text(x+left,y+108,StaffWidth-left-14,34,L(now)+(id==Farm.Driver?L(" sztuk"):"")+L(", najwyższy poziom"),15,green,true); return true; }
            float wide=Paint.Width(now,16,true);
            Text(x+12,y+108,92,34,L("poziom ")+f.Rank(id),14,soft,true,TextAnchor.MiddleCenter);
            Text(x+left,y+108,wide+3,34,now,16,soft,true);
            Symbol(Icon.Next,x+left+wide+4,y+115,20);
            Text(x+left+wide+28,y+108,90,34,then,16,green,true);
            BuyButton(id,x+StaffWidth-130,y+107,118,36);
            return true;
        }
        // Somebody with only one job.
        static void Duty(Vector2 at,int icon,string text)
        {
            Symbol(icon,at.x+110,at.y+64,36);
            Text(at.x+152,at.y+64,StaffWidth-164,36,text,14.5f,soft,true);
        }
        void HireCard(int hire,Vector2 at)
        {
            int id=Farm.HireId(hire);
            string full=rules.machines[id].label;
            if(!PersonCard(id,at,full.Substring(full.IndexOf(',')+2),StaffState(hire),f.Working(hire) && (game.staffJob[hire]>=0 || f.PostOf(hire)==Post.Field))) return;
            // Four pictures: click to send there. The star marks the job this person is best at.
            float x=at.x+112, y=at.y+63;
            for(int p=0;p<4;p++)
            {
                float left=x+p*47;
                bool chosen=f.posts[hire]==p, over=!chosen && Paint.Over(left,y,42,38);
                Paint.Box(left,y,42,38,line,11);
                Paint.Box(left+2.5f,y+2.5f,37,33,chosen?yellow:over?Hex("F4E2B8"):Hex("D9C6A0"),9);
                Paint.Symbol(postIcons[p],left+5,y+3,32,new Color(1,1,1,chosen || over?1:.6f));
                if((int)Farm.Talent(hire)==p) Symbol(Icon.Star,left+27,y-7,21);
                if(Paint.Click(left,y,42,38) && !chosen && game.Assign(hire,(Post)p)) { sound.Click(); Save(false); }
            }
            Text(x+194,y,StaffWidth-318,38,postNames[f.posts[hire]],15,f.PostOf(hire)==Farm.Talent(hire)?green:soft,true);
        }
        string StaffState(int hire)
        {
            if(!f.Working(hire)) return "Ma przerwę";
            int job=game.staffJob[hire];
            if(job>=0 && game.staffAt[hire]==Post.Field) return game.Helping(hire)?L("Pomaga, ")+L(FieldWork(job)).ToLower():FieldWork(job);
            switch(f.PostOf(hire))
            {
                case Post.Field: return "Dogląda pola";
                case Post.Belt: return job<0?"Taśma radzi sobie sama":L("Pomaga: ")+L(rules.recipes[job].station).ToLower();
                case Post.Store: return job<0?"Nie ma co nosić":storeWork[job];
                default: return job<0?"Czeka na towar":"Sprzedaje w skupie";
            }
        }
        static readonly string[] storeWork={"Dosypuje do leja","Sprzedaje nadwyżkę","Zbiera rozsypane ziemniaki"};
        string FieldWork(int job) => job<Farm.MaxBeds?BedWork(job):job==Farm.SellJob?"Pełno, wiezie do skupu":"Wiezie plon";
        // What a farmer is doing at a bed, in one or two words.
        string BedWork(int bed)
        {
            var p=f.plots[bed];
            string work=p.soil==Soil.Ripe || game.LitterAt(bed)?"Zbiera":p.soil==Soil.Planted?"Podlewa":p.soil==Soil.Wet?"Nawozi":"Sadzi";
            return L(work)+L(", pole ")+(bed/Farm.Patches+1);
        }
        string MajaState
        {
            get
            {
                if(f.workerPaused) return "Ma przerwę";
                int job=game.WorkerTarget();
                return job<0?"Dogląda pola":FieldWork(job);
            }
        }
    }
}
