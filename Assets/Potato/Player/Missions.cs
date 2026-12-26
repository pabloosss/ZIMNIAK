using UnityEngine;
using static Potato.Models;
using static Potato.Words;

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
                    Notify(f.Chapter>chapter?L("Rozdział ")+(f.Chapter+1)+":   "+L(Campaign.Chapters[f.Chapter])+"   +"+Zl(game.RewardFor(done)):
                        L("Cel osiągnięty   •   ")+L(MissionTitle(done))+"   +"+Zl(game.RewardFor(done)));
                    Save(false);
                }
            }
            goalNow=game.Advice();
            gearIcon=GearIcon(Mathf.Min(f.Rank(Farm.Pail)+1,rules.machines[Farm.Pail].max));
            RefreshTips();
        }
        // Bought under Q and not at some place on the farm.
        static bool InTree(Mission m) => m.goal!=Goal.Land && m.goal!=Goal.Field && m.goal!=Goal.Workshop && m.goal!=Goal.Station;
        bool GoalAffordable => goalNow!=null && goalNow.Paid && !f.Done(goalNow) && f.cash>=game.PriceOf(goalNow);

        int MissionKey(Mission m) => m==null?-1:m.goal==Goal.Land?LandCard:m.goal==Goal.Field?game.CheapestField<0?-1:FirstField+game.CheapestField:m.goal==Goal.Buy?m.id:
            m.goal==Goal.Raise?FirstLevel+m.id:m.goal==Goal.Recipe?FirstFlavor+m.id:-1;
        bool IsGoal(int key) => goalNow!=null && !f.Done(goalNow) &&
            (goalNow.goal==Goal.Station || goalNow.goal==Goal.Workshop?key==f.steps:
            goalNow.goal==Goal.Set?key>=0 && key<Farm.Machines && f.Rank(key)<Farm.SetLevels[goalNow.amount-1]:MissionKey(goalNow)==key);
        int MissionIcon(Mission m)
        {
            switch(m.goal)
            {
                case Goal.Dig: return (int)Icon.Raw;
                case Goal.SellRaw: return (int)Icon.Coin;
                case Goal.Plant: return FirstLevel+Farm.Compost;
                case Goal.Field: return LandCard;
                case Goal.SellPacks: return (int)Icon.Packed;
                case Goal.Goods: return (int)Icon.Washed;
                case Goal.Workshop: return 0;
                case Goal.Station: return m.amount-1;
                case Goal.Set: return FirstLevel+Farm.Tuning;
                case Goal.Order: return (int)Icon.Order;
                case Goal.Star: return (int)Icon.Golden;
                case Goal.Contract: return Farm.Fame;
                default: return MissionKey(m);
            }
        }
        string MissionTitle(Mission m)
        {
            switch(m.goal)
            {
                case Goal.Dig: return "Zbierz pierwsze ziemniaki";
                case Goal.SellRaw: return L("Sprzedaj ")+m.amount+L(" ziemniaków");
                case Goal.Plant: return "Posadź nowe ziemniaki";
                case Goal.Field: return L("Pole na poziomie ")+m.amount;
                case Goal.Land: return m.amount==f.Fields+1?"Kup następne wielkie pole":L("Miej ")+L(Effect(LandCard,m.amount));
                case Goal.Buy: return m.id==Farm.Pail?L("Kup: ")+L(GearName(m.amount)):m.amount==1?L("Kup: ")+L(rules.machines[m.id].label):L(rules.machines[m.id].label)+L(", poziom ")+m.amount;
                case Goal.Raise: return L(rules.levels[m.id].label)+L(", poziom ")+m.amount;
                case Goal.Workshop: return "Otwórz garaż z myjką";
                case Goal.Station: return L("Postaw: ")+L(rules.recipes[m.amount-1].station);
                case Goal.Set: return L("Wszystkie maszyny na poziomie ")+Farm.SetLevels[m.amount-1];
                case Goal.Goods: return L("Sprzedaj ")+m.amount+L(" umytych ziemniaków");
                case Goal.SellPacks: return L("Sprzedaj ")+m.amount+L(" paczek chipsów");
                case Goal.Order: return m.amount==1?"Zrealizuj zamówienie":L("Zrealizuj ")+m.amount+L(" zamówień");
                case Goal.Contract: return m.amount==1?"Wykonaj umowę z miastem":L("Wykonaj ")+m.amount+(m.amount<5?L(" umowy"):L(" umów"))+L(" z miastem");
                case Goal.Recipe: return L("Kup przepis: ")+L(rules.flavors[m.id].label);
                default: return "Załóż nową farmę";
            }
        }
        // The next field is the big goal. It stands beside the small ones, so saving up for it never holds the campaign back.
        bool FieldGoal => f.Fields>1 && f.Fields<Farm.Rows && !(goalNow!=null && goalNow.goal==Goal.Land);
        float FieldCard(float x,float y,float w)
        {
            const float tall=44;
            int price=game.LandCost;
            bool ready=f.cash>=price, gold=f.Fields>=Farm.OldLand;
            Pill(x+22,y+2,w-22,tall-4);
            Token(LandCard,x+4,y-1,tall+2,ready?good:gold?yellow:Hex("CFE3AF"));
            float left=x+tall+16, room=w-tall-28;
            string name=(gold?L("Złote pole "):L("Pole "))+(f.Fields+1), cost=Zl(price);
            float side=Paint.Width(cost,15,true)+4, label=gold?104:62;
            Text(left,y+2,label,tall-5,name,15.5f,ready?good:cream,true);
            if(ready) { Prompt(x+w-46,y+2-3*Mathf.Abs(Mathf.Sin(Time.unscaledTime*4)),36,tall-4,"E",18,cream); return y+tall+8; }
            Bar(left+label+4,y+16,Mathf.Max(20,room-label-side-12),11,Mathf.Clamp01((float)f.cash/price),leaf);
            Text(x+w-14-side,y+2,side,tall-5,cost,15,yellow,true,TextAnchor.MiddleRight);
            return y+tall+8;
        }
        float goalOpen;
        Mission goalSeen;
        // One goal: a picture, a name and a bar. Below it the step that brings it closer.
        void GoalCard(string step)
        {
            const float x=16, y=14, w=330, disc=66;
            var m=goalNow;
            if(m!=goalSeen) { goalSeen=m; goalOpen=14; }
            goalOpen-=Time.unscaledDeltaTime;
            float bottom=y+disc+10;
            if(m==null)
            {
                Pill(x+30,y+7,w-30,50);
                Token((int)Icon.Star,x,y,disc,yellow);
                Text(x+78,y+7,w-92,49,"Masz już wszystko. Brawo!",18,cream,true);
            }
            else
            {
                bool ready=GoalAffordable, reach=m.Paid;
                Pill(x+30,y+6,w-30,54);
                if(goalPop>0) Paint.Box(x+33,y+9,w-36,48,Fade(good,goalPop*.5f),18);
                float jump=goalPop>0?12*goalPop*Mathf.Abs(Mathf.Sin(goalPop*9)):0;
                Token(MissionIcon(m),x-jump/2,y-jump/2,disc+jump,ready?good:Hex("F6E3B4"));
                float left=x+disc+10, room=w-disc-28;
                // Enough money: the card says which key buys it.
                if(ready)
                {
                    Text(left,y+6,room-46,53,MissionTitle(m),18,good,true);
                    float hop=3*Mathf.Abs(Mathf.Sin(Time.unscaledTime*4));
                    Prompt(x+w-50,y+6-hop,40,53,InTree(m)?"Q":"E",20,cream);
                }
                else
                {
                    int now=reach?0:Mathf.Min(f.Reached(m),m.amount);
                    float part=reach?Mathf.Clamp01((float)f.cash/game.PriceOf(m)):(float)now/m.amount;
                    string right=reach?Zl(game.PriceOf(m)):now+" / "+m.amount;
                    float side=Paint.Width(right,16,true)+4;
                    Text(left,y+8,room,27,MissionTitle(m),17.5f,cream,true);
                    Bar(left,y+39,room-side-8,11,part,yellow);
                    Text(x+w-16-side,y+32,side,25,right,16,yellow,true,TextAnchor.MiddleRight);
                }
                // The reason behind a goal, only while everything is new.
                if(m.chapter<2 && goalOpen>0 && f.stars==0 && m.hint!="")
                {
                    Pill(x,bottom,w,58,Mathf.Clamp01(goalOpen));
                    Paint.Label(x+16,bottom+1,w-30,56,Keys.Prose(m.hint),14.5f,Fade(cream,Mathf.Clamp01(goalOpen)),false,TextAnchor.MiddleLeft,true);
                    bottom+=66;
                }
            }
            if(FieldGoal) bottom=FieldCard(x,bottom,w);
            if(step=="") return;
            float wide=PromptWidth(Pieces(step),17)+34;
            Pill(x,bottom,wide,38);
            Prompt(x+15,bottom,wide-28,37,step,17,cream);
        }
    }
}
