using System;

namespace Potato
{
    // The player's only tool. The left button draws potatoes in, the right one shoots them out.
    // Every hand-off happens here, so the view can never lose or double a potato.
    public sealed partial class Farm
    {
        // How large the tank is with each level of the upgrade.
        static readonly int[] tank={Capacity,30,45,65,90,120,160,220,300};
        public int PailLimit => tank[Math.Min(Rank(Pail),tank.Length-1)];
        public static int TankAt(int rank) => tank[Math.Max(0,Math.Min(rank,tank.Length-1))];
        // Metres in front of the nozzle, and the radius of the stream at its far end.
        public static float ReachAt(int rank) => 3.9f+.4f*rank;
        public static float WidthAt(int rank) => .75f+.27f*rank;
        public float PickupReach => ReachAt(Rank(Rake));
        public float StreamWidth => WidthAt(Rank(Rake));
        // Both ways a full tank takes about two seconds, whatever its size.
        public float ShotRate => 6+PailLimit/2.2f;
        // Seconds of work that one stage of a bed needs under the stream.
        public float BedSeconds => .2f/(1+.18f*Rank(Rake));
        // Fractions of a złoty left over from selling one potato at a time.
        public double change;
        bool VacuumValid() => change>=0 && change<1;
    }

    public enum Into { Sale, Cellar, Hopper, Basket, Goods, Town }

    public sealed partial class Business
    {
        // How many pieces from the tank this place would take right now.
        public int Room(Into place,int index=0)
        {
            if(f.hand.Empty || f.grip.Present || !f.carrying) return 0;
            switch(place)
            {
                case Into.Sale: return f.hand.count;
                case Into.Cellar: return PreviewDeposit();
                case Into.Hopper: return PreviewPour();
                case Into.Basket: return PreviewLoad(index);
                case Into.Goods: return PreviewPut();
                default: return HandOffer>=0?PacksFromHand():0;
            }
        }
        int PacksFromHand()
        {
            var c=f.contracts[HandOffer];
            return Math.Min(f.hand.count,c.size-c.done);
        }
        // Shoots up to this many pieces into a place and returns how many have gone in.
        public int Shoot(Into place,int most,int index=0)
        {
            int count=Math.Min(most,Room(place,index));
            if(count<=0) return 0;
            switch(place)
            {
                case Into.Sale: SellPart(count); break;
                case Into.Cellar: Pour(ref f.hand,ref f.rawStock,count); break;
                case Into.Hopper: ToHopper(ref f.hand,count); break;
                case Into.Basket: { var part=TakePart(count); Load(index,count,GradesOf(part)); break; }
                case Into.Goods: { var part=TakePart(count); f.Store((int)part.stage,part.flavor,count,GradesOf(part)); break; }
                default: { var part=TakePart(count); Deliver(HandSlot(part.flavor),ref part,count); break; }
            }
            Cheer(.08f*count/f.PailLimit);
            return count;
        }
        int HandSlot(int flavor) => Array.FindIndex(f.contracts,c => !c.Empty && c.flavor==flavor);
        Batch TakePart(int count)
        {
            Batch part=default;
            if(f.hand.stage==Stage.Raw) { Pour(ref f.hand,ref part,count); return part; }
            part=f.hand;
            part.count=count;
            f.hand.count-=count;
            if(f.hand.count==0) f.hand=default;
            return part;
        }
        // Money for the last shot at the buying station, for the label that flies up from it.
        public int LastSale { get; private set; }
        void SellPart(int count)
        {
            var part=TakePart(count);
            double exact=f.GoodsPrice(rules,part.stage,part.quality,part.flavor)*count*SaleFactor+f.change;
            int money=(int)Math.Floor(exact+1e-9);
            f.change=Math.Min(.999999,Math.Max(0,exact-money));
            if(part.stage==Stage.Packed) money+=f.BonusAt(count);
            else if(part.stage==Stage.Raw) f.CountRaw(count);
            RecordSale(money,part);
            LastSale=money;
        }
        // The player sells the whole chest of goods with one key. The rush pays three times for it too.
        public int StockQuote(out int count) => (int)Math.Min(Farm.MaxCash,DispatchQuote(out count)*SaleFactor);
        public int SellStock()
        {
            int money=Dispatch(), more=(int)Math.Min(Farm.MaxCash-money,money*(SaleFactor-1));
            if(money==0) return 0;
            if(more>0) Earn(more);
            Cheer(.1f);
            return money+more;
        }
        // Draws up to this many potatoes from the crop chest, or one kind of goods from the other one.
        public int Draw(int most)
        {
            int count=Math.Min(most,PreviewWithdrawal());
            if(count>0) Pour(ref f.rawStock,ref f.hand,count);
            return Math.Max(0,count);
        }
        public int DrawGoods(int most)
        {
            // The dearest kind first, unless the tank already holds something.
            int best=-1;
            for(int i=0;i<f.DepotKinds;i++)
                if(PreviewTake(i)>0 && (best<0 || Worth(i)>Worth(best))) best=i;
            if(best<0) return 0;
            int count=Math.Min(most,PreviewTake(best));
            var lot=f.TakeLot(best,count);
            if(lot.stage==Stage.Raw)
            {
                var crop=Numbered(count,lot.quality*count);
                Move(ref crop,ref f.hand,false);
            }
            else AddPacks(ref f.hand,lot);
            return count;
        }
        double Worth(int kind)
        {
            var lot=f.DepotLot(kind);
            return f.GoodsPrice(rules,lot.stage,lot.quality,lot.flavor);
        }
        // One potato leaves the tank and flies on its own.
        public bool Eject(Loose motion)
        {
            if(f.hand.Empty || f.hand.stage!=Stage.Raw || f.grip.Present || motion==null || motion.item.Present) return false;
            Batch one=default;
            Pour(ref f.hand,ref one,1);
            motion.item=one.items[0];
            f.loose.Add(motion);
            return true;
        }
        // Which stage of a bed the stream would work on. Dry soil, seed, water and food take the same tool.
        public bool BedReady(int i)
        {
            if(i<0 || i>=f.Area) return false;
            var p=f.plots[i];
            if(p.soil==Soil.Dug) return f.cash>=Farm.SeedPrice;
            return p.soil!=Soil.Wet || p.pests>0 || !p.enriched && f.cash>Farm.FeedPrice;
        }
        public bool Tend(int i)
        {
            if(!BedReady(i)) return false;
            var p=f.plots[i];
            if(p.pests>0 && p.soil==Soil.Wet) return Brush(i);
            if(!Field(i)) return false;
            Cheer(.012f);
            return true;
        }
    }
}
