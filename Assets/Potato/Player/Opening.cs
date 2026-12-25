using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The step from selling potatoes to making chips.
    public sealed partial class Ranch
    {
        static readonly string[] stepNames={"Mycie","Obieranie","Krojenie","Smażenie","Solenie","Pakowanie"};
        static readonly string[] stepGoods={"","","","olej","sól","folia"};

        bool OpenWorkshop()
        {
            if(!game.OpenWorkshop()) return false;
            sound.Store();
            Save(false);
            Notify("Chipsownia otwarta!   Zanieś ziemniaki do zlewu");
            noticeLeft=5;
            return true;
        }
        // Names the materials used by a step, so the price of chips is never hidden.
        string StepPrice(int station,int count)
        {
            int cost=game.StepCost(station,count);
            return cost>0?"   •   "+stepGoods[station]+" "+Zl(cost):"";
        }
        void WorkshopGoal(float x,float y)
        {
            bool ready=f.cash>=rules.workshop;
            Card(x,y,310,88,dark);
            Symbol(Icon.Packed,x+8,y+11,64);
            Text(x+78,y+7,130,30,"Chipsownia",18,cream,true);
            Text(x+190,y+7,106,30,Zl(rules.workshop),17,yellow,true,TextAnchor.MiddleRight);
            Bar(x+78,y+42,218,16,(float)f.cash/rules.workshop,ready?good:yellow);
            Text(x+78,y+59,218,23,ready?"Otwórz bramę garażu":"brakuje "+Zl(rules.workshop-f.cash),14,ready?good:muted,true);
        }
        void Offer(float x,float y,int icon,string title,double price,double cost,string note,Color tint)
        {
            Paint.Box(x,y,312,164,line,12);
            Paint.Box(x+2.6f,y+2.6f,306.8f,158.8f,tint,10);
            Symbol(icon,x+10,y+12,92);
            Text(x+110,y+10,192,28,title,18,bark,true);
            Row(x+110,y+42,192,"Cena",price);
            Row(x+110,y+66,192,"Koszty",-cost);
            Paint.Box(x+110,y+95,190,2.4f,fold,1);
            Text(x+110,y+99,90,34,"Zostaje",17,bark,true);
            Text(x+190,y+99,110,34,Money(price-cost),24,Hex("3F7F24"),true,TextAnchor.MiddleRight);
            Text(x+12,y+134,290,24,note,13,soft,true,TextAnchor.MiddleCenter);
        }
        static string Money(double n) => n.ToString("0.0",digits)+" zł";
        static void Row(float x,float y,float w,string title,double value)
        {
            Text(x,y,90,24,title,15,soft,true);
            Text(x+80,y,w-82,24,value==0?"0 zł":Money(value).Replace("-","−"),16,value<0?brick:bark,true,TextAnchor.MiddleRight);
        }
        void WorkshopOffer(float x,float y)
        {
            Sheet(x,y+44,664,533,sheet,line);
            Text(x+20,y+54,624,38,"Rób chipsy zamiast sprzedawać surowe",24,bark,true,TextAnchor.MiddleCenter);
            Paragraph(x+40,y+92,584,42,"Z jednego ziemniaka powstaje jedna paczka. Sprzedasz ją drożej, ale zapłacisz za materiały i sam przejdziesz sześć stanowisk albo kupisz do nich automaty.",14,soft,TextAnchor.UpperCenter);
            Offer(x+14,y+142,(int)Icon.Raw,"Ziemniak",f.RawPrice(rules,100),0,"Jakość od 95. Sprzedajesz od razu.",Hex("F0D9A8"));
            Offer(x+338,y+142,(int)Icon.Packed,"Paczka chipsów",f.PackPrice(rules,100),game.PacketCost,"Jakość od 95. Praca przy blatach.",Hex("DCEBBE"));
            for(int i=0;i<6;i++)
            {
                float left=x+16+i*107;
                int cost=game.StepCost(i,5);
                Paint.Box(left,y+322,97,122,Hex("F0D9A8"),10);
                Symbol(i,left+15,y+326,66);
                Text(left+3,y+392,91,24,stepNames[i],14,bark,true,TextAnchor.MiddleCenter);
                Text(left+3,y+414,91,22,cost>0?stepGoods[i]+" "+Zl(cost):"bez kosztu",13,cost>0?brick:soft,true,TextAnchor.MiddleCenter);
                if(i<5) Symbol(Icon.Next,left+89,y+350,27);
            }
            Text(x+20,y+448,624,24,"Koszty za 5 sztuk. Automaty zużywają też prąd.",13.5f,soft,false,TextAnchor.MiddleCenter);
            bool ready=f.cash>=rules.workshop;
            if(!ready)
            {
                Bar(x+132,y+482,400,16,(float)f.cash/rules.workshop,yellow);
                Text(x+132,y+500,400,24,"brakuje "+Zl(rules.workshop-f.cash),14,soft,true,TextAnchor.MiddleCenter);
            }
            if(Button(x+132,y+(ready?496:526),400,ready?56:42,"Otwórz chipsownię   "+Zl(rules.workshop),ready,yellow,ready?(int)Icon.Coin:(int)Icon.Lock) && OpenWorkshop())
                UpdateEquipment(0);
        }
    }
}
