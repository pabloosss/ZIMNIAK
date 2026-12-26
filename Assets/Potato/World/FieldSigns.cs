using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // A board at every field: its number, the five levels as golden potatoes and the price of the next one.
    public sealed partial class Yard
    {
        public readonly Target[] fieldSigns=new Target[RowCount];
        readonly TextMesh[] fieldPrices=new TextMesh[RowCount];
        readonly Transform[,] fieldPips=new Transform[RowCount,Farm.FieldLevels];
        readonly int[] signLevel=System.Array.ConvertAll(new int[RowCount],_ => -1), signRich=System.Array.ConvertAll(new int[RowCount],_ => -1);

        // A place by the side of a field that faces the lane, and the way a board looks there.
        static Vector3 FieldSide(int field,float along)
        {
            float x=FieldLayout.FieldWidth/2+.55f;
            return new Vector3(FieldLayout.Middle(field)+(FieldLayout.East(field)?-x:x),0,FieldLayout.Centre(field)+along);
        }
        static Quaternion SideTurn(int field) => Quaternion.Euler(0,FieldLayout.East(field)?90:-90,0);

        void BuildFieldSigns()
        {
            for(int i=0;i<RowCount;i++)
            {
                var sign=fieldSigns[i]=Hit(Kind.Field,i,FieldSide(i,-2.8f),new Vector3(1.9f,1.9f,.34f));
                var box=sign.GetComponent<BoxCollider>();
                box.center=Vector3.up*.95f;
                box.isTrigger=true;
                var t=sign.transform;
                t.localRotation=SideTurn(i);
                var still=m.Group(t,"Tabliczka",Vector3.zero);
                for(int s=-1;s<=1;s+=2) m.Can(still,s*.66f,.5f,.04f,.08f,1,Wood);
                m.Box(still,0,1.08f,0,1.72f,.98f,.07f,rowColors[i]);
                m.Box(still,0,1.59f,0,1.82f,.07f,.12f,Gold);
                m.Box(still,0,1.09f,-.036f,1.56f,.3f,.02f,Wood);
                m.Weld(still);
                m.Sign(t,"POLE",-.2f,1.4f,-.05f,.25f);
                m.Sign(t,"",.38f,1.4f,-.05f,.3f,Gold).text=(i+1).ToString();
                for(int j=0;j<Farm.FieldLevels;j++) fieldPips[i,j]=m.Round(t,(j-2)*.29f,1.09f,-.06f,.2f,.17f,.07f,Dark);
                fieldPrices[i]=m.Sign(t,"",0,.76f,-.05f,.27f,Gold);
            }
        }
        void FieldSignsView()
        {
            for(int i=0;i<RowCount;i++)
            {
                bool mine=i<f.Fields;
                SetVisible(fieldSigns[i].transform,mine);
                if(!mine) continue;
                int level=f.fieldLevels[i], rich=game.FieldMaxed(i)?2:f.cash>=game.FieldPrice(i)?1:0;
                if(signLevel[i]==level && signRich[i]==rich) continue;
                if(signLevel[i]!=level)
                    for(int j=0;j<Farm.FieldLevels;j++) fieldPips[i,j].GetComponent<MeshRenderer>().sharedMaterial=m.Paint(j<level?Gold:Dark);
                signLevel[i]=level;
                signRich[i]=rich;
                Caption(fieldPrices[i],rich==2?"MAX":Thousands(game.FieldPrice(i))+" zł",.27f,1.5f);
                fieldPrices[i].color=Hex(rich>0?"B8FF7A":Gold);
            }
        }
    }
}
