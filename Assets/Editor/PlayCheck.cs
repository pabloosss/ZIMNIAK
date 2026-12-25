using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Potato.Editor
{
    public static class PlayCheck
    {
        static void Require(bool condition,string problem)
        {
            if(!condition) throw new InvalidOperationException("Potato Empire • "+problem);
        }

        [MenuItem("Potato Empire/Sprawdź scenę podczas gry",true)]
        static bool CanRun() => EditorApplication.isPlaying;

        [MenuItem("Potato Empire/Sprawdź scenę podczas gry")]
        static void Run()
        {
            Require(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset,"Brak URP");
            Require(Camera.main && Camera.main.GetComponentInParent<CharacterController>(),"Brak postaci FPP");
            var actors=UnityEngine.Object.FindObjectsByType<Target>(FindObjectsInactive.Include,FindObjectsSortMode.None);
            Require(Array.FindAll(actors,t=>t.kind==Kind.Station).Length==6,"Niepoprawna liczba stanowisk");
            Require(Array.FindAll(actors,t=>t.kind==Kind.Plot).Length==Farm.MaxBeds,"Niepoprawna liczba grządek");
            Require(Array.FindAll(actors,t=>t.kind==Kind.Land).Length==1,"Brak tabliczki z nową grządką");
            Require(Array.FindAll(actors,t=>t.kind==Kind.Board).Length==1 && Array.FindAll(actors,t=>t.kind==Kind.Peels).Length==1,"Brak tablicy miasta lub beczki na obierki");
            Require(Array.FindAll(actors,t=>t.kind==Kind.Stock).Length==Farm.StockCount,"Brak skrzyń magazynu");
            Require(Array.FindAll(actors,t=>t.kind==Kind.Cellar).Length==2,"Brak komór magazynu przy polu");
            Require(Array.FindAll(actors,t=>t.kind==Kind.Hopper || t.kind==Kind.Outbox || t.kind==Kind.Prize).Length==3,"Brak leja, skrzyni na paczki lub rekordowej bulwy");
            Physics.SyncTransforms();
            foreach(var t in actors)
            {
                if(!t.isActiveAndEnabled || t.kind==Kind.Bucket || t.TryGetComponent<Collider>(out var solid) && !solid.enabled) continue;
                if(t.kind==Kind.Potato)
                {
                    Require(t.TryGetComponent<Rigidbody>(out var rigid) && t.TryGetComponent<SphereCollider>(out var hull)
                        && hull.enabled!=rigid.isKinematic && t.index>0,"Błędna fizyka ziemniaka");
                    continue;
                }
                bool side=t.kind==Kind.Shop || t.kind==Kind.Sale || t.kind==Kind.Stock || t.kind==Kind.Board;
                Vector3 approach=side?Vector3.left:Vector3.back;
                if(t.kind==Kind.Stock)
                    Require(t.index>=0 && t.index<Farm.StockCount && t.transform.position.x>0 &&
                        Mathf.Abs(t.transform.position.z-Handling.Z(t.index))<.01f,"Błędne położenie skrzyni "+t.index);
                if(t.kind==Kind.Cellar) approach=Vector3.right;
                Vector3 start=t.transform.position+approach*1.58f;
                start.y=1.65f;
                var hits=Physics.RaycastAll(start,t.transform.position-start,3.35f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide);
                Array.Sort(hits,(a,b)=>a.distance.CompareTo(b.distance));
                var first=Array.Find(hits,h=>!h.collider.TryGetComponent<Target>(out var item) || item.kind!=Kind.Potato);
                Require(first.collider && first.collider.GetComponent<Target>()==t,"Nie można wskazać "+t.name);
            }
            var path=new NavMeshPath();
            Require(NavMesh.CalculatePath(new Vector3(-2.4f,0,-5.09f),new Vector3(-5.95f,0,4.35f),NavMesh.AllAreas,path)
                && path.status==NavMeshPathStatus.PathComplete,"Brak drogi z pola do garażu");
            Require(NavMesh.CalculatePath(new Vector3(-2.4f,0,-5.09f),new Vector3(-6.55f,0,Handling.CellarZ(0)),
                NavMesh.AllAreas,path) && path.status==NavMeshPathStatus.PathComplete,"Brak drogi do magazynu przy polu");
            int last=Farm.MaxBeds-1;
            var approachLast=new Vector3(FieldLayout.X(last),0,FieldLayout.Z(last)-1.44f);
            Require(NavMesh.CalculatePath(approachLast,new Vector3(-6.55f,0,Handling.CellarZ(0)),
                NavMesh.AllAreas,path) && path.status==NavMeshPathStatus.PathComplete,"Brak drogi z ostatniej działki do magazynu");
            foreach(string clip in new[]{"Pail","Chop","Rustle","Snap","Wood","Oil","Water"})
                Require(Resources.Load<AudioClip>("Foley/"+clip),"Brak dźwięku "+clip);
            var sign=Resources.Load<Shader>("Sign");
            Require(sign && sign.isSupported,"Brak shadera napisów na tablicach");
            foreach(string picture in new[]{"Icons","Shop","Menu"})
                Require(Resources.Load<Texture2D>("Ui/"+picture),"Brak grafiki interfejsu "+picture);
            foreach(string face in new[]{"Baloo2-Regular","Baloo2-Bold"})
            {
                var font=Resources.Load<Font>("Ui/"+face);
                Require(font && font.HasCharacter('ż') && font.HasCharacter('Ł'),"Brak czcionki z polskimi znakami "+face);
            }
            var sample=new Farm {version=1,cash=37,hand=new Batch(4),workerLoad=new Batch(5)};
            Array.Resize(ref sample.plots,6);
            Array.Resize(ref sample.owns,9);
            sample.owns[0]=true;
            sample.rack=new Batch(5,90,Stage.Packed);
            sample.slots=Array.ConvertAll(new int[6],_=>new Slot());
            sample.slots[0].batch=new Batch(5);
            Require(sample.Upgrade(),"Błąd migracji poprzedniego zapisu");
            sample.owns[5]=true;
            sample.autoPack=true;
            sample.workshop=true;
            sample.steps=Farm.Machines;
            sample.hopper=4;
            sample.hopperGrades=360;
            sample.line.Add(new Row {count=2,quality=90,stage=Stage.Fried,at=Farm.Gate(4),prize=true});
            sample.outCount=3;
            sample.outGrades=270;
            sample.rawStock=new Batch(100){items=new Tuber[100]};
            for(int j=0;j<100;j++)
                sample.rawStock.items[j]=new Tuber {id=sample.nextId++,grade=90};
            sample.grip=new Tuber {id=sample.nextId++,grade=90};
            sample.loose.Add(new Loose {item=new Tuber {id=sample.nextId++,grade=100},y=1.1f,vz=3});
            var restored=JsonUtility.FromJson<Farm>(JsonUtility.ToJson(sample));
            Require(restored.Valid() && restored.version==Farm.SaveVersion && restored.autoPack &&
                restored.CellarCount==100 && restored.CellarLimit==100 && restored.Stock(0).stage==Stage.Packed && restored.Stock(0).count==5 && restored.cash==sample.cash && restored.hand.count==4 &&
                restored.grip.id==sample.grip.id && restored.loose.Count==1 && restored.loose[0].vz==3 &&
                restored.hopper==4 && restored.line.Count==1 && restored.line[0].stage==Stage.Fried && restored.line[0].prize &&
                restored.Outbox.count==3 && restored.workerLoad.count==5,"Uszkodzony zapis");
            var old=new Farm {version=4,owns=new bool[18],shelves=new Batch[4]};
            Array.Resize(ref old.plots,6);
            old.owns[0]=true;
            old.shelves[2]=new Batch(8,97,Stage.Packed);
            old.rawStock=sample.rawStock;
            old.nextId=sample.nextId;
            var migrated=JsonUtility.FromJson<Farm>(JsonUtility.ToJson(old));
            Require(migrated.Upgrade() && migrated.owns.Length==Farm.EquipmentCount &&
                migrated.owns[0] && migrated.plots.Length==Farm.MaxBeds && migrated.CellarCount==100 &&
                migrated.Stock(2).stage==Stage.Packed && migrated.Stock(2).count==8,"Migracja 0.1.3");
            migrated.owns[Farm.Drone]=true;
            migrated.owns[Farm.Digger]=true;
            migrated.disabled[Farm.Digger]=true;
            migrated.digCycle=.75f;
            migrated.land=14;
            migrated.extra[Farm.Drone]=4;
            migrated.plots[13].soil=Soil.Wet;
            var modules=JsonUtility.FromJson<Farm>(JsonUtility.ToJson(migrated));
            Require(modules.Valid() && modules.Active(Farm.Drone) && !modules.Active(Farm.Digger) &&
                modules.digCycle==.75f && modules.land==14 && modules.Rank(Farm.Drone)==5 && modules.plots[13].soil==Soil.Wet &&
                modules.mission==migrated.mission,"Ustawienia automatów, ziemia i poziomy");
            modules.earned=1234.5;
            modules.savedAt=1800000000;
            modules.recipes[2]=true;
            modules.flavor=2;
            modules.levels[Farm.Brand]=3;
            modules.bins[0]=new Batch(4,90,Stage.Packed) {flavor=2};
            var grown=JsonUtility.FromJson<Farm>(JsonUtility.ToJson(modules));
            Require(grown.Valid() && grown.earned==1234.5 && grown.savedAt==1800000000 && grown.flavor==2 &&
                grown.levels[Farm.Brand]==3 && grown.Stock(0).flavor==2,"Rozwój i smaki w zapisie");
            int flightCount=ThrowCheck.Run(actors);
            Debug.Log("Potato Empire • URP, FPP, interakcje, NavMesh, zapis JSON i rzuty do skrzyń i magazynu ("+flightCount+") działają.");
        }
    }
}
