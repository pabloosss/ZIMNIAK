using UnityEngine;
using static Potato.Models;
using static Potato.Words;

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
            Notify(first?"Garaż otwarty!   Wsyp ziemniaki do żółtego leja":L(rules.recipes[f.steps-1].station)+L(" stoi przy taśmie   •   ")+L(rules.products[f.steps].label)+L(" po ")+Money(f.MadePrice(rules,95)));
            noticeLeft=5;
            return true;
        }
        static string Money(double n) => n.ToString("0.0",digits)+L(" zł");
    }
}
