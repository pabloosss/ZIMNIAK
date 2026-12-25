using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The way from selling raw potatoes to making chips, one machine at a time.
    public sealed partial class Ranch
    {
        // The garage opens with its first machine. The other five are bought one by one.
        bool BuyStation()
        {
            bool first=!f.workshop;
            if(!game.BuildStation()) return false;
            sound.Store();
            yard.StationArrived();
            RefreshTips();
            goalNow=game.Advice();
            Save(false);
            Notify(first?"Garaż otwarty!   Wsyp ziemniaki do żółtego leja":rules.recipes[f.steps-1].station+" stoi przy taśmie   •   "+rules.products[f.steps].label+" po "+Money(f.MadePrice(rules,95)));
            noticeLeft=5;
            return true;
        }
        // The next machine in the bottom right corner, until orders for packets take its place.
        void StationGoal(float x,float y)
        {
            int cost=game.StationCost;
            bool ready=f.cash>=cost;
            Card(x,y,310,88,dark);
            Symbol(f.steps,x+8,y+11,64);
            Text(x+78,y+7,146,30,f.workshop?rules.recipes[f.steps].station:"Garaż z myjką",18,cream,true);
            Text(x+206,y+7,90,30,Zl(cost),17,yellow,true,TextAnchor.MiddleRight);
            Bar(x+78,y+42,218,16,(float)f.cash/cost,ready?good:yellow);
            Text(x+78,y+59,218,23,ready?f.workshop?"Podejdź do skrzyni przy taśmie":"Otwórz bramę garażu":"brakuje "+Zl(cost-f.cash),14,ready?good:muted,true);
        }
        static string Money(double n) => n.ToString("0.0",digits)+" zł";
    }
}
