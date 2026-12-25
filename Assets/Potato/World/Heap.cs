using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Potato
{
    // A whole heap of potatoes in one mesh. The lowest ones come first, so a smaller heap is the
    // same mesh with a shorter list of triangles and costs nothing to show.
    public sealed class Heap
    {
        readonly Mesh mesh;
        readonly MeshRenderer skin;
        readonly Bounds bounds;
        readonly int each, points;
        int shown=-1;
        public readonly int Size;
        public readonly Transform shape;

        public Heap(Models m,Transform parent,Vector3 at,Mesh thing,List<Vector3> places,float size,Material paint,bool upright=false)
        {
            Size=places.Count;
            var one=new Sculpt(thing);
            var all=new Sculpt();
            for(int i=0;i<places.Count;i++)
            {
                var turn=upright?Quaternion.Euler(-6+i*37%13,i*67%50-25,i*29%11-5):Quaternion.Euler(i*47%360,i*131%360,i*89%360);
                all.Append(one,Matrix4x4.TRS(places[i],turn,Vector3.one*(size*(.88f+.03f*(i*5%9)))),.86f+.035f*(i*7%9),Vector2.zero,false);
            }
            mesh=m.Own(all.Build("Stos"));
            bounds=mesh.bounds;
            points=mesh.vertexCount;
            each=places.Count>0?(int)mesh.GetIndexCount(0)/places.Count:0;
            shape=m.Piece(parent,mesh,paint,at);
            skin=shape.GetComponent<MeshRenderer>();
            Show(0);
        }
        public void Show(int count)
        {
            count=Mathf.Clamp(count,0,Size);
            if(count==shown) return;
            shown=count;
            if(skin.enabled!=(count>0)) skin.enabled=count>0;
            if(count==0) return;
            var part=new SubMeshDescriptor(0,count*each) {vertexCount=points,bounds=bounds};
            mesh.SetSubMesh(0,part,MeshUpdateFlags.DontRecalculateBounds|MeshUpdateFlags.DontValidateIndices);
        }
        // The first few one to one, then as much of the heap as the container is full.
        public void Fill(int count,int limit)
        {
            int few=Mathf.Min(8,Size);
            Show(count<=few?count:few+Mathf.CeilToInt((Size-few)*Mathf.Clamp01((count-few)/(float)Mathf.Max(1,limit-few))));
        }
        public void Dye(Material paint) { if(skin.sharedMaterial!=paint) skin.sharedMaterial=paint; }

        // Places for things of the given radius, layer by layer from the bottom.
        public static List<Vector3> Pack(Vector3 low,Vector3 high,float r,System.Func<Vector3,bool> inside,int seed=0)
        {
            var places=new List<Vector3>();
            var dice=new System.Random(seed+7);
            float Jitter() => ((float)dice.NextDouble()-.5f)*.55f*r;
            int layer=0;
            for(float y=low.y+r*.8f;y<=high.y;y+=r*1.5f,layer++)
            {
                var row=new List<Vector3>();
                int line=0;
                for(float z=low.z+(layer%2)*r*.58f;z<=high.z;z+=r*1.73f,line++)
                    for(float x=low.x+((line+layer)%2)*r;x<=high.x;x+=r*2)
                    {
                        var p=new Vector3(x+Jitter(),y+Jitter()*.6f,z+Jitter());
                        if(inside(p)) row.Add(p);
                    }
                // Within a layer the middle fills first and makes a small hill.
                Vector3 middle=(low+high)*.5f;
                row.Sort((a,b)=>(new Vector2(a.x-middle.x,a.z-middle.z).sqrMagnitude).CompareTo(new Vector2(b.x-middle.x,b.z-middle.z).sqrMagnitude));
                places.AddRange(row);
            }
            return places;
        }
    }
}
