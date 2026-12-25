namespace Potato
{
    public sealed partial class Farm
    {
        // A grown farm that works behind the title screen before the first game. It is never saved.
        public static Farm Showcase(Rules rules)
        {
            var f=new Farm
            {
                cash=48000,workshop=true,steps=Machines,land=MaxBeds,mission=70,stars=1,
                dug=900,rawSold=900,fed=900,sold=600,order=9,time=Day*.27f,hopper=60,hopperGrades=60*96,
                autoIntake=true,autoCourier=true,autoPack=true,autoPlant=true,autoFeed=true
            };
            for(int i=0;i<EquipmentCount;i++)
            {
                // Roofs would hide the crops.
                if(Retired(i) || i==Greenhouse) continue;
                f.owns[i]=true;
                f.extra[i]=System.Math.Min(rules.machines[i].max-1,i<Machines?6:3);
            }
            f.extra[Lane]=rules.machines[Lane].max-1;
            for(int i=0;i<Rows;i++) { f.baskets[i]=8+i*5%17; f.basketGrades[i]=95*f.baskets[i]; }
            f.levels[Compost]=3;
            f.levels[Brand]=4;
            for(int i=0;i<f.land;i++)
                f.plots[i]=new Plot {soil=i%5==4?Soil.Planted:Soil.Wet,growth=i%5==4?0:.25f+.7f*(i*7%10)/10f};
            return f;
        }
    }
}
