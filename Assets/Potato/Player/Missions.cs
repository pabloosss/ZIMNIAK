using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The campaign in the top left corner: what to do or buy next, and why.
    public sealed partial class Ranch
    {
        Mission goalNow;
        float goalClock, goalPop;

        void WatchMissions(float dt)
        {
            goalPop=Mathf.Max(0,goalPop-dt);
            goalClock-=dt;
            if(goalClock>0 && !(goalNow!=null && f.Done(goalNow))) return;
            goalClock=.5f;
            // Leave a moment to read the previous message.
            if(noticeLeft<1.4f)
            {
                int chapter=f.Chapter;
                var done=game.FinishMission();
                if(done!=null)
                {
                    goalPop=1;
                    sound.Store();
                    Notify(f.Chapter>chapter?"Rozdział "+(f.Chapter+1)+":   "+Campaign.Chapters[f.Chapter]+"   +"+Zl(game.RewardFor(done)):
                        "Cel osiągnięty   •   "+MissionTitle(done)+"   +"+Zl(game.RewardFor(done)));
                    Save(false);
                }
            }
            goalNow=game.Advice();
            RefreshTips();
        }
        bool GoalAffordable => goalNow!=null && goalNow.Paid && !f.Done(goalNow) && f.cash>=game.PriceOf(goalNow);

        static int MissionKey(Mission m) => m==null?-1:m.goal==Goal.Land?LandCard:m.goal==Goal.Buy?m.id:
            m.goal==Goal.Raise?FirstLevel+m.id:m.goal==Goal.Recipe?(int)Icon.Flavor+m.id:-1;
        static int MissionPage(Mission m) => m==null?-1:m.goal==Goal.Recipe?FlavorPage:m.goal==Goal.Workshop || m.goal==Goal.Station?MachinePage:
            m.goal==Goal.Star?FreshPage:m.goal==Goal.Contract?TownPage:MissionKey(m)>=0?PageFor(MissionKey(m)):-1;
        bool IsGoal(int key) => goalNow!=null && !f.Done(goalNow) && MissionKey(goalNow)==key;
        int MissionIcon(Mission m)
        {
            switch(m.goal)
            {
                case Goal.Dig: return (int)Icon.Raw;
                case Goal.SellRaw: return (int)Icon.Coin;
                case Goal.Feed: return Farm.Feeder;
                case Goal.SellPacks: return (int)Icon.Packed;
                case Goal.Goods: return (int)Icon.Washed;
                case Goal.Workshop: return 0;
                case Goal.Station: return m.amount-1;
                case Goal.Order: return (int)Icon.Order;
                case Goal.Star: return (int)Icon.Golden;
                case Goal.Brush: return (int)Icon.Beetle;
                case Goal.Contract: return Farm.Fame;
                case Goal.Peels: return (int)Icon.Peels;
                default: return MissionKey(m);
            }
        }
        string MissionTitle(Mission m)
        {
            switch(m.goal)
            {
                case Goal.Dig: return "Zbierz pierwsze ziemniaki";
                case Goal.SellRaw: return "Sprzedaj "+m.amount+" ziemniaki";
                case Goal.Feed: return "Nawieź grządkę";
                case Goal.Land: return m.amount==f.land+1?"Kup następną grządkę":"Miej "+Effect(LandCard,m.amount);
                case Goal.Buy: return m.amount==1?"Kup: "+rules.machines[m.id].label:rules.machines[m.id].label+", poziom "+m.amount;
                case Goal.Raise: return rules.levels[m.id].label+", poziom "+m.amount;
                case Goal.Workshop: return "Otwórz garaż z myjką";
                case Goal.Station: return "Postaw: "+rules.recipes[m.amount-1].station;
                case Goal.Goods: return "Sprzedaj "+m.amount+" umytych ziemniaków";
                case Goal.SellPacks: return "Sprzedaj "+m.amount+" paczek chipsów";
                case Goal.Order: return m.amount==1?"Zrealizuj zamówienie":"Zrealizuj "+m.amount+" zamówień";
                case Goal.Brush: return "Strząśnij stonkę z grządki";
                case Goal.Contract: return m.amount==1?"Wykonaj umowę z miastem":"Wykonaj "+m.amount+(m.amount<5?" umowy":" umów")+" z miastem";
                case Goal.Peels: return "Oddaj "+m.amount+" obierek";
                case Goal.Recipe: return "Kup przepis: "+rules.flavors[m.id].label;
                default: return "Załóż nową farmę";
            }
        }
        // Where to go with the money.
        string MissionPlace(Mission m) => m.goal==Goal.Workshop?"brama garażu":m.goal==Goal.Station?"skrzynia przy taśmie lub sklep":
            m.goal==Goal.Land?"tabliczka na polu lub sklep":"sklep SPRZĘT, "+shopTabs[MissionPage(m)];

        void CampaignPanel()
        {
            const float x=20, y=18, w=376;
            var m=goalNow;
            if(m==null)
            {
                Card(x,y,w,74,dark);
                Symbol(Icon.Star,x+9,y+9,54);
                Text(x+72,y,w-84,72,"Kupiłeś już wszystko. Brawo!",19,cream,true);
                return;
            }
            bool story=f.mission<Campaign.Count, paid=m.Paid, ready=GoalAffordable;
            Card(x,y,w,142,dark);
            if(goalPop>0) Paint.Box(x+3,y+3,w-6,136,Fade(good,goalPop*.45f),10);
            Text(x+14,y+7,w-90,20,story?"ROZDZIAŁ "+(m.chapter+1)+"   "+Campaign.Chapters[m.chapter]:"PORADA",13.5f,yellow,true);
            if(story) Text(x+w-84,y+7,70,20,f.mission-Campaign.First(m.chapter)+1+" / "+Campaign.Size(m.chapter),13.5f,muted,true,TextAnchor.MiddleRight);
            Symbol(MissionIcon(m),x+11,y+33,60);
            Text(x+80,y+28,w-92,30,MissionTitle(m),20,cream,true);
            Paragraph(x+80,y+57,w-92,40,m.hint,13.5f,muted);
            if(paid)
            {
                int price=game.PriceOf(m);
                Bar(x+14,y+103,w-28,13,Mathf.Clamp01((float)f.cash/price),ready?good:yellow);
                Text(x+14,y+116,w-28,22,ready?"Stać Cię!   "+Zl(price)+"  •  "+MissionPlace(m):"Zbierasz "+Zl(Mathf.Max(0,f.cash))+" z "+Zl(price),14,ready?good:cream,true);
            }
            else
            {
                int have=Mathf.Min(f.Reached(m),m.amount);
                Bar(x+14,y+103,w-28,13,(float)have/m.amount,yellow);
                Text(x+14,y+116,w-28,22,have+" z "+m.amount,14,cream,true);
            }
            if(story && !ready) Text(x+w-150,y+116,136,22,"nagroda +"+Zl(game.RewardFor(m)),13.5f,yellow,true,TextAnchor.MiddleRight);
        }
    }
}
