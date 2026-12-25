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
            m.goal==Goal.Raise?FirstLevel+m.id:m.goal==Goal.Recipe?FirstFlavor+m.id:-1;
        bool IsGoal(int key) => goalNow!=null && !f.Done(goalNow) &&
            (goalNow.goal==Goal.Station || goalNow.goal==Goal.Workshop?key==f.steps:MissionKey(goalNow)==key);
        int MissionIcon(Mission m)
        {
            switch(m.goal)
            {
                case Goal.Dig: return (int)Icon.Raw;
                case Goal.SellRaw: return (int)Icon.Coin;
                case Goal.Feed: return FeedIcon;
                case Goal.SellPacks: return (int)Icon.Packed;
                case Goal.Goods: return (int)Icon.Washed;
                case Goal.Workshop: return 0;
                case Goal.Station: return m.amount-1;
                case Goal.Order: return (int)Icon.Order;
                case Goal.Star: return (int)Icon.Golden;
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
                case Goal.Contract: return m.amount==1?"Wykonaj umowę z miastem":"Wykonaj "+m.amount+(m.amount<5?" umowy":" umów")+" z miastem";
                case Goal.Peels: return "Oddaj "+m.amount+" obierek";
                case Goal.Recipe: return "Kup przepis: "+rules.flavors[m.id].label;
                default: return "Załóż nową farmę";
            }
        }
        float GoalBottom => goalNow==null?82:goalOpen>0?144:96;
        float goalOpen;
        Mission goalSeen;
        // One goal: a picture, a name and a bar. What it is good for shows for a while when it changes.
        void CampaignPanel()
        {
            const float x=20, y=18, w=330;
            var m=goalNow;
            if(m!=goalSeen) { goalSeen=m; goalOpen=14; }
            goalOpen-=Time.unscaledDeltaTime;
            if(m==null)
            {
                Card(x,y,w,56,dark);
                Symbol(Icon.Star,x+8,y+5,46);
                Text(x+62,y,w-72,55,"Masz już wszystko. Brawo!",18,cream,true);
                return;
            }
            bool story=f.mission<Campaign.Count, ready=GoalAffordable, open=goalOpen>0;
            float h=open?118:70;
            Card(x,y,w,h,dark);
            if(goalPop>0) Paint.Box(x+3,y+3,w-6,h-6,Fade(good,goalPop*.45f),10);
            Symbol(MissionIcon(m),x+8,y+8,54);
            Text(x+70,y+6,w-82,28,MissionTitle(m),18.5f,cream,true);
            float part=m.Paid?Mathf.Clamp01((float)f.cash/game.PriceOf(m)):(float)Mathf.Min(f.Reached(m),m.amount)/m.amount;
            string right=m.Paid?Zl(game.PriceOf(m)):Mathf.Min(f.Reached(m),m.amount)+" / "+m.amount;
            float side=Paint.Width(right,15,true)+4;
            Bar(x+70,y+40,w-94-side,15,part,ready?good:yellow);
            Text(x+w-14-side,y+34,side,26,right,15,ready?good:yellow,true,TextAnchor.MiddleRight);
            if(!open) return;
            Paragraph(x+14,y+66,w-28,42,m.hint,13.5f,muted);
            if(story) Text(x+w-144,y+h-20,132,18,"nagroda +"+Zl(game.RewardFor(m)),12.5f,yellow,true,TextAnchor.MiddleRight);
        }
    }
}
