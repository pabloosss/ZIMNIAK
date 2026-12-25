using System;

namespace Potato
{
    // What the player carries potatoes with: first the bare hands, then a bucket, a wheelbarrow and at last
    // the vacuum. The left button picks up, the right one throws in.
    // Every hand-off happens here, so the view can never lose or double a potato.
    public sealed partial class Farm
    {
        // How many pieces fit with each level of the upgrade, and what the player holds then.
        static readonly int[] tank={5,Capacity,100,150,220,400,600,850,1200};
        public const int BarrowGear=2, VacuumGear=5;
        public static Gear GearAt(int rank) => rank<=0?Gear.Hands:rank<BarrowGear?Gear.Bucket:rank<VacuumGear?Gear.Barrow:Gear.Vacuum;
        public Gear Gear => GearAt(Rank(Pail));
        public int PailLimit => tank[Math.Min(Rank(Pail),tank.Length-1)];
        public static int TankAt(int rank) => tank[Math.Max(0,Math.Min(rank,tank.Length-1))];
        // How far the player reaches, and the radius around the crosshair at that distance. The vacuum clears whole rows.
        public float PickupReach => Gear==Gear.Vacuum?6.5f:3.4f;
        public float StreamWidth => Gear==Gear.Vacuum?3.4f:.9f;
        // Pieces a second from a ripe patch.
        static readonly float[] pickSpeed={6,10,22,70};
        public static float SpeedAt(int rank) => 1+.25f*rank;
        public float PickRate => pickSpeed[(int)Gear]*SpeedAt(Rank(Rake));
        // A full load leaves in about two seconds, whatever its size.
        public float ShotRate => 6+PailLimit/2.2f;
        // Seconds of work that one stage of a bed needs under the stream.
        public float BedSeconds => (Gear==Gear.Vacuum?.3f:.45f)/SpeedAt(Rank(Rake));
        // Fractions of a złoty left over from selling one potato at a time.
        public double change;
        bool VacuumValid() => change>=0 && change<1;
    }

    public enum Gear { Hands, Bucket, Barrow, Vacuum }
    public enum Into { Sale, Cellar, Hopper, Basket, Goods, Town, Van }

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
                case Into.Van: return PreviewLoad();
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
                case Into.Van: Stow(TakePart(count)); break;
                default: { int slot=HandOffer; var part=TakePart(count); Deliver(slot,ref part,count); break; }
            }
            Cheer(.08f*count/f.PailLimit);
            return count;
        }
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
            double exact=f.GoodsPrice(rules,part.stage,part.quality)*count*SaleFactor+f.change;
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
            return f.GoodsPrice(rules,lot.stage,lot.quality);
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
            if(p.soil==Soil.Ripe) return false;
            return p.soil!=Soil.Wet || !p.enriched && f.cash>Farm.FeedPrice;
        }
        public bool Tend(int i)
        {
            if(!BedReady(i) || !Field(i)) return false;
            Cheer(.012f);
            return true;
        }
    }
}
