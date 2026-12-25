using System;

namespace Potato
{
    [Serializable] public class Contract
    {
        public int client, flavor, size, done;
        // Seconds since the line stopped making this flavour.
        public float wait;
        public bool Empty => size==0;
    }

    // Three clients from the town wait for packs of a chosen flavour. They pay more
    // than the buying station, but only for the whole delivery.
    public sealed partial class Farm
    {
        public const int Fame=59, ContractCount=3;
        public const float Patience=240;
        public static readonly string[] Clients={"Szkoła","Kino","Stadion","Hotel","Dworzec","Basen","Festyn","Piekarnia"};
        public Contract[] contracts=Array.ConvertAll(new int[ContractCount],_ => new Contract());
        public int contractSeed, contractsDone;

        // Deliveries stop growing at 60 packets, before the bonus for larger offers.
        internal int ContractSize(int slot) => (6+2*Math.Min(contractsDone,27))*(2+slot)/2;
        // Larger offers and every level of the town's trust add a tenth to the price.
        public double ContractFactor(int slot) => 1.4+.1*slot+.1*Rank(Fame);

        bool ContractsValid()
        {
            if(contracts?.Length!=ContractCount || contractSeed<0 || contractsDone<0) return false;
            return Array.TrueForAll(contracts,c => c!=null && (c.size==0?c.done==0:
                FullLine && c.size>0 && c.size<=1000 && c.done>=0 && c.done<c.size && c.wait>=0 && c.wait<=Patience && c.client>=0 && c.client<Clients.Length &&
                c.flavor>=0 && c.flavor<FlavorCount && recipes[c.flavor]));
        }
    }

    public sealed partial class Business
    {
        // The regular price without the daily changes, so an offer stays predictable.
        public int ContractReward(int slot) => ContractValue(slot,f.contracts[slot].size,f.ContractFactor(slot));
        // Packs already sent for an offer that will not be finished. Paid like in the buying station.
        public int ContractRefund(int slot) => ContractValue(slot,f.contracts[slot].done,1);
        int ContractValue(int slot,int count,double factor) =>
            (int)Math.Round((rules.products[6].price+1+rules.flavors[f.contracts[slot].flavor].price)*f.PriceFactor*count*factor,
                MidpointRounding.AwayFromZero);
        public void TickContracts(float dt)
        {
            if(!f.FullLine) return;
            for(int i=0;i<Farm.ContractCount;i++)
            {
                var c=f.contracts[i];
                if(c.Empty) { Offer(i); continue; }
                // A client waits as long as the line makes the right flavour.
                if(c.flavor==f.flavor) { c.wait=0; continue; }
                c.wait=Math.Min(Farm.Patience,c.wait+dt);
                if(c.wait>=Farm.Patience) SwapContract(i);
            }
        }
        void Offer(int slot)
        {
            int n=f.contractSeed=(f.contractSeed+1)%1000000;
            // The first client always wants what the line is making. Others pick from known recipes.
            int flavor=f.flavor;
            if(slot>0) for(int k=0;k<=n%Farm.FlavorCount;k++)
                do flavor=(flavor+1)%Farm.FlavorCount; while(!f.recipes[flavor]);
            int client=(n*5+slot)%Farm.Clients.Length;
            while(Array.Exists(f.contracts,c => !c.Empty && c.client==client)) client=(client+1)%Farm.Clients.Length;
            f.contracts[slot]=new Contract {client=client,flavor=flavor,size=f.ContractSize(slot)};
        }
        // An offer can be exchanged at any time. Packs already sent are paid for.
        public bool SwapContract(int slot)
        {
            if(slot<0 || slot>=Farm.ContractCount || f.contracts[slot].Empty) return false;
            int money=ContractRefund(slot);
            if(money>0) RecordSale(money,0);
            Offer(slot);
            return true;
        }

        int LotFor(int slot)
        {
            var c=f.contracts[slot];
            return c.Empty?-1:f.FindLot((int)Stage.Packed,c.flavor);
        }
        // Packs in the chest and in the pail that fit an offer.
        public int PacksFor(int slot)
        {
            var c=f.contracts[slot];
            if(c.Empty) return 0;
            int count=f.carrying && IsPacks(f.hand) && f.hand.flavor==c.flavor?f.hand.count:0;
            int lot=LotFor(slot);
            if(lot>=0) count+=f.DepotLot(lot).count;
            return Math.Min(count,c.size-c.done);
        }
        // The first offer that takes the packs from the pail, or -1.
        public int HandOffer
        {
            get
            {
                if(!f.carrying || !IsPacks(f.hand)) return -1;
                return Array.FindIndex(f.contracts,c => !c.Empty && c.flavor==f.hand.flavor);
            }
        }
        public bool ShipContract(int slot)
        {
            if(slot<0 || slot>=Farm.ContractCount || PacksFor(slot)==0) return false;
            // A finished offer is replaced at once, so watch the counter.
            int done=f.contractsDone, flavor=f.contracts[slot].flavor;
            if(f.carrying && IsPacks(f.hand) && f.hand.flavor==flavor) Deliver(slot,ref f.hand,f.hand.count);
            if(f.contractsDone==done && LotFor(slot)>=0) DeliverLot(slot,LotFor(slot),int.MaxValue);
            return true;
        }
        int DeliverLot(int slot,int lot,int limit)
        {
            var c=f.contracts[slot];
            var packs=f.TakeLot(lot,Math.Min(limit,c.size-c.done));
            if(f.DepotCount==0) f.courierTimer=0;
            return Deliver(slot,ref packs,packs.count);
        }
        int Deliver(int slot,ref Batch packs,int limit)
        {
            var c=f.contracts[slot];
            int count=Math.Min(limit,Math.Min(packs.count,c.size-c.done));
            // Packs for the town also count towards the regular order.
            int money=f.BonusAt(count);
            packs.count-=count;
            if(packs.count==0) packs=default;
            c.done+=count;
            bool complete=c.done==c.size;
            if(complete) money+=ContractReward(slot);
            RecordSale(money,count);
            if(!complete) return money;
            f.contractsDone++;
            f.contracts[slot]=new Contract();
            Offer(slot);
            return money;
        }
    }
}
