using UnityEngine;

namespace Potato
{
    public sealed partial class Ranch
    {
        readonly Irrigation[] watering = System.Array.ConvertAll(new int[Farm.MaxBeds], _ => new Irrigation());
        Farm wateringOwner;
        int workingBed = -1;
        Soil engagedStage;
        float startPitch, fieldSeconds, lift;
        Vector3 furrow;

        void CancelField()
        {
            workingBed = -1;
            fieldSeconds = lift = 0;
            yard?.HideFieldPose();
            if (wateringOwner == f) return;
            wateringOwner = f;
            foreach (var rows in watering) rows.Clear();
        }

        string FieldLabel(int i)
        {
            var p = f.plots[i];
            bool active = workingBed == i;
            switch (p.soil)
            {
                case Soil.Grass: return "Przekop ziemię";
                case Soil.Dug: return f.Broke ? "Brakuje pieniędzy na sadzeniaki" :
                    active ? "Puść, żeby zasadzić" : "Posadź ziemniaki   −"+Farm.SeedPrice+" zł";
                case Soil.Planted: return active ? "Przesuwaj strumień po grządce" : "Przytrzymaj, żeby podlać";
                case Soil.Wet when p.pests>0: return "Strząśnij stonkę   +"+p.pests+" zł";
                case Soil.Wet: return p.enriched ? "Nawożone   •   "+f.YieldFor(i,true)+" szt." :
                    f.cash < 1 ? "Ziemniaki rosną" : "Rozsyp nawóz   −1 zł";
                default: return active ? "Puść, żeby wyrwać plon" : "Podważ i puść";
            }
        }

        Vector3 BedAim(int index)
        {
            var cam = eye.transform;
            // Hit the top of the bed even when the reticle is close to its front lip.
            float distance = (cam.position.y - .175f) / Mathf.Max(.05f, -cam.forward.y);
            var point = cam.position + cam.forward * distance - yard.beds[index].transform.position;
            return new Vector3(Mathf.Clamp(point.x,-.82f,.82f), .145f, Mathf.Clamp(point.z,-.55f,.55f));
        }

        bool FieldInput(float dt, bool pressed, bool tap)
        {
            if (wateringOwner != f) CancelField();
            int i = aim && aim.kind == Kind.Plot ? aim.index : -1;
            // Keep the lever planted on the original bed through an upward motion,
            // even if the ray briefly crosses the far edge or the next row.
            if (workingBed >= 0 && engagedStage == Soil.Ripe && workingBed != i &&
                !f.grip.Present && (!aim || aim.kind == Kind.Plot) &&
                f.plots[workingBed].soil == Soil.Ripe &&
                (eye.transform.position-yard.beds[workingBed].transform.position).sqrMagnitude < Reach*Reach)
            {
                if (!pressed) FinishField(workingBed, false);
                else
                {
                    fieldSeconds += dt;
                    lift = HarvestLift.Strength(fieldSeconds,startPitch-f.pitch);
                    yard.FieldPose(workingBed, Soil.Ripe, true, furrow, lift);
                }
                return true;
            }
            if (i < 0 || f.grip.Present)
            {
                CancelField();
                return false;
            }
            progress = 0;
            var p = f.plots[i];
            if (p.soil != Soil.Planted) watering[i].Clear();
            if (workingBed<0 && !pressed && !tap && !waitRelease)
            {
                int row=i/3;
                if (Input.GetKeyDown(KeyCode.F) && game.ToggleField(row))
                {
                    sound.Click();
                    Save(false);
                    Notify("Pole "+(row+1)+(f.Automated(i)?"   •   Rolnicy znów tu pracują":"   •   Pracujesz tu tylko Ty"));
                }
                else if (p.soil<=Soil.Dug && Input.GetKeyDown(KeyCode.R) &&
                    game.PlanCrop(row,(f.plantingPlan[row]+1)%Farm.Varieties))
                {
                    sound.Click();
                    Save(false);
                    Notify("Pole "+(row+1)+"   •   Kolejny wysiew   "+f.VarietyName(i));
                }
            }
            if (workingBed >= 0 && (workingBed != i || engagedStage != p.soil))
            {
                // A worker or a sprinkler may have changed the bed during a gesture.
                CancelField();
                waitRelease = pressed;
            }
            if(p.pests>0 && p.soil==Soil.Wet && workingBed<0 && tap && !waitRelease)
            {
                int saved=p.pests;
                if(game.Brush(i))
                {
                    yard.BrushEffect(i);
                    sound.Soil();
                    Notify("Stonka przegnana!   Ocalone ziemniaki: "+saved);
                }
                waitRelease=true;
                return true;
            }
            furrow = BedAim(i);
            if (workingBed < 0 && tap && !waitRelease)
            {
                if (p.soil == Soil.Dug && f.Broke) Notify("Sadzeniaki kosztują "+Farm.SeedPrice+" zł. W skupie czeka zlecenie.");
                else if (p.soil != Soil.Wet || (!p.enriched && f.cash >= 1))
                {
                    workingBed = i;
                    engagedStage = p.soil;
                    startPitch = f.pitch;
                    fieldSeconds = lift = 0;
                    if (p.soil == Soil.Planted) sound.Water();
                }
            }

            if (workingBed >= 0)
            {
                fieldSeconds += dt;
                switch (engagedStage)
                {
                    case Soil.Planted:
                        if (!pressed) CancelField();
                        else if (watering[i].Pour(dt,furrow.x)) FinishField(i, true);
                        break;
                    case Soil.Dug:
                        if (!pressed) FinishField(i, false);
                        break;
                    case Soil.Ripe:
                        lift = HarvestLift.Strength(fieldSeconds,startPitch-f.pitch);
                        if (!pressed) FinishField(i, false);
                        break;
                    default: FinishField(i, pressed); break;
                }
            }
            yard.FieldPose(i, p.soil, workingBed==i, furrow, lift, watering[i]);
            return true;
        }

        void FinishField(int i, bool pressed)
        {
            var old = f.plots[i].soil;
            int first = f.loose.Count;
            bool golden = f.plots[i].golden;
            if (old == engagedStage && game.Field(i))
            {
                if (old == Soil.Ripe)
                {
                    var toward = body.transform.position - yard.beds[i].transform.position;
                    toward.y = 0;
                    toward.Normalize();
                    HarvestLift.Apply(f, first, lift, toward.x, toward.z);
                    if(golden) { yard.Sparkle(yard.beds[i].transform.position+Vector3.up*.4f,1.4f); Notify("Podwójny plon!   "+(f.loose.Count-first)+" ziemniaków"); }
                    else Notify(f.carrying ? "Przesuwaj celownik po ziemniakach z wciśniętym E" :
                        "Chwyć ziemniaka i wrzuć go do wiadra");
                }
                if (old == Soil.Ripe || old == Soil.Grass) yard.DirtBurst(i);
                if (old == Soil.Dug) sound.Bucket(1);
                else if (old != Soil.Planted) sound.Soil();
                watering[i].Clear();
                yard.BedImpact(i, old, furrow);
            }
            CancelField();
            waitRelease = pressed;
        }

        void FieldHud(float cx, float cy)
        {
            int i = workingBed>=0?workingBed:aim.index;
            var p = f.plots[i];
            float x = cx-216, y = cy+54;
            bool eaten = p.pests>0 && p.soil==Soil.Wet;
            bool available = eaten || p.soil == Soil.Dug ? eaten || !f.Broke :
                p.soil != Soil.Wet || (!p.enriched && f.cash >= 1);
            bool shortcuts=workingBed<0;
            int crop=f.CropSize(i);
            Card(x,y,432,shortcuts?148:110,dark);
            Symbol(eaten?(int)Icon.Beetle:p.soil==Soil.Grass?SpadeIcon:p.soil==Soil.Dug?LandCard:p.soil==Soil.Planted?Farm.Sprinkler:
                p.soil==Soil.Wet?(available?FeedIcon:(int)Icon.Level+Farm.Compost):(int)Icon.Raw,x+10,y+9,60);
            Prompt(x+80,y+7,340,34,(available?"E / LPM   ":"")+FieldLabel(i),18,cream);
            Text(x+16,y+77,404,25,"Pole "+(i/3+1)+"   •   "+f.VarietyName(i)+"   •   "+crop+
                " szt.   •   jakość "+f.GradeFor(i,p.enriched)+(p.golden?"   •   podwójny plon":""),14,p.golden?yellow:muted,true,TextAnchor.MiddleCenter);
            if(shortcuts)
            {
                Paint.Box(x+12,y+105,408,2,new Color(1,.88f,.66f,.22f),1);
                Prompt(x+16,y+108,400,33,(f.Automated(i)?"F   Zostaw to pole mi":"F   Wpuść rolników")+
                    (p.soil<=Soil.Dug?"      R   Zmień odmianę":""),14,yellow,true);
            }
            if (p.soil == Soil.Planted)
            {
                for (int j=0;j<3;j++)
                {
                    Bar(x+80+j*114,y+49,106,14,watering[i][j],sky);
                }
                return;
            }
            string hint;
            switch (p.soil)
            {
                case Soil.Grass: hint="Jedno uderzenie łopatką"; break;
                case Soil.Dug: hint=available ? "Wyceluj w bruzdę i zwolnij przycisk" : "Pomóż w skupie za 10 zł"; break;
                case Soil.Wet when eaten: hint="Zjada "+p.pests+" szt. z najbliższego zbioru"; break;
                case Soil.Wet:
                    hint="Do zbioru   "+Mathf.CeilToInt((1-p.growth)*f.GrowthFor(i))+" s"+
                        (available?"      Z nawozem   "+f.YieldFor(i,true)*(p.golden?2:1)+" szt.":"");
                    Bar(x+80,y+63,338,12,p.growth,leaf);
                    break;
                default:
                    hint="Ruch w górę podbije ziemniaki mocniej";
                    if (workingBed == i) Bar(x+80,y+63,338,12,lift,yellow);
                    break;
            }
            Text(x+80,y+38,340,25,hint,15,muted,true);
        }
    }
}
