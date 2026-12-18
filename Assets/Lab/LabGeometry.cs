using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Lab26110 {
// Mesh dimensions in metres. Radial profiles are shared by each vessel and its liquid.
public sealed class LabGeometry {
    readonly List<Object> objects=new List<Object>();
    public void Release(){ foreach(var obj in objects) Object.Destroy(obj);objects.Clear(); }
    public static Vector3 P(float x,float y,float z=0)=>new Vector3(x,y,z)*.001f;
    public static Transform Node(Transform parent,string name,Vector3 pos){
        var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=pos;return t;
    }
    public Material Surface(string color,float alpha=1,float shine=0,int order=3000){
        var mat=new Material(Resources.Load<Shader>("Glass"));
        ColorUtility.TryParseHtmlString("#"+color,out var c); c.a=alpha;
        mat.SetColor("_BaseColor",c);mat.SetFloat("_Shine",shine);mat.renderQueue=order;objects.Add(mat);return mat;
    }
    public void Shadow(Transform parent,float diameter){
        var shadow = new Material(Resources.Load<Shader>("Contact"));
        shadow.SetColor("_Tint",new Color(.001f,.009f,.012f,.77f));
        objects.Add(shadow);
        var disk = Solid(parent,PrimitiveType.Quad,P(0,0,-2),P(diameter,diameter,1),shadow);
        disk.localRotation=Quaternion.Euler(90,0,0);
    }
    public Material Opaque(string color,float shine=.12f){
        var mat=new Material(Resources.Load<Shader>("StudioSolid"));
        ColorUtility.TryParseHtmlString("#"+color,out var c);
        mat.SetColor("_BaseColor",c);mat.SetFloat("_Shine",shine);objects.Add(mat);
        return mat;
    }
    public void Print(Transform parent,string words,Vector3 pos,float width,string hex,float radius=0){
        var t=Node(parent,words,pos);
        var label=t.gameObject.AddComponent<TextMesh>();
        label.font=Resources.Load<Font>("Art/BeVietnamPro-Bold");
        label.fontSize=72;label.characterSize=.00065f;label.anchor=TextAnchor.MiddleCenter;
        label.alignment=TextAlignment.Center;
        label.text=words;
        ColorUtility.TryParseHtmlString("#"+hex,out var color);label.color=color;
        var renderer=t.GetComponent<MeshRenderer>();
        var ink=new Material(Resources.Load<Shader>("StudioInk"));
        ink.mainTexture=label.font.material.mainTexture;
        objects.Add(ink);
        renderer.sharedMaterial=ink;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        float size=renderer.localBounds.size.x;
        if(size>.000001f)t.localScale=Vector3.one*(width*.001f/size);
        ink.SetFloat("_Radius",radius*.001f/t.localScale.x);
    }
    public Material Liquid(Shader shader){
        var mat=new Material(shader);mat.renderQueue=2990;objects.Add(mat);return mat;
    }
    public Transform Shape(Transform root,string name,Mesh mesh,Material mat,Vector3 pos){
        var t=Node(root,name,pos);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=t.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
        r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        return t;
    }
    static readonly Dictionary<PrimitiveType,Mesh> shared=new Dictionary<PrimitiveType,Mesh>();
    public Transform Solid(Transform root,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat){
        if(!shared.TryGetValue(type,out var m)||!m){
            var temp=GameObject.CreatePrimitive(type);m=temp.GetComponent<MeshFilter>().sharedMesh;
            shared[type]=m; temp.SetActive(false); Object.Destroy(temp);
        }
        var t=Shape(root,type.ToString(),m,mat,pos);t.localScale=scale;return t;
    }
    public Transform Box(Transform root,Vector3 pos,Vector3 scale,Material mat)=>Solid(root,PrimitiveType.Cube,pos,scale,mat);
    public Transform Ball(Transform root,Vector3 pos,float diameter,Material mat)=>Solid(root,PrimitiveType.Sphere,pos,Vector3.one*diameter*.001f,mat);
    Mesh Grid(string name,Vector3[] points,int n){
        int[] indices=new int[(points.Length/n-1)*n*6];int k=0;
        for(int i=0;i<points.Length-n;i++){
            int next=i%n==n-1?i-n+1:i+1;
            indices[k++]=i;indices[k++]=i+n;indices[k++]=next;
            indices[k++]=next;indices[k++]=i+n;indices[k++]=next+n;
        }
        var mesh=new Mesh{name=name,vertices=points,triangles=indices};
        mesh.RecalculateNormals(); mesh.RecalculateBounds();objects.Add(mesh);return mesh;
    }
    public Mesh Pouch(params float[] profile){
        const int n=48;
        var points=new Vector3[profile.Length/3*n];
        for(int row=0;row<profile.Length/3;row++)for(int i=0;i<n;i++){
            float a=2*Mathf.PI*i/n;
            float x=Mathf.Cos(a),z=Mathf.Sin(a);
            float halfWidth=profile[row*3],h=profile[row*3+1],thickness=profile[row*3+2];
            points[row*n+i]=P(halfWidth*Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.45f),h,
                thickness*Mathf.Sign(z)*Mathf.Pow(Mathf.Abs(z),.64f));
        }
        return Grid("Gói bột",points,n);
    }
    public Mesh Spin(params float[] profile){
        const int n=96;
        var points=new Vector3[profile.Length/2*n];
        for(int row=0;row<profile.Length/2;row++)for(int i=0;i<n;i++){
            float a=2*Mathf.PI*i/n,r=profile[row*2];
            points[row*n+i]=P(r*Mathf.Cos(a),profile[2*row+1],r*Mathf.Sin(a));
        }
        return Grid("Glass profile",points,n);
    }
    public Transform Ring(Transform root,float radius,float y,float width,Material mat){
        var p=new float[18];
        for(int i=0;i<=8;i++){ p[2*i]=radius+width*Mathf.Cos(i*Mathf.PI/4);p[2*i+1]=y+width*Mathf.Sin(i*Mathf.PI/4);}
        return Shape(root,"Rim",Spin(p),mat,Vector3.zero);
    }
    public Transform Hose(Transform root,List<Vector3> path,float radius,Material mat){
        const int n=24;
        var pts=new Vector3[path.Count*n];
        for(int j=0;j<path.Count;j++){
            Vector3 tangent=(path[Mathf.Min(j+1,path.Count-1)]-path[Mathf.Max(0,j-1)]).normalized;
            var side=Vector3.Cross(tangent,Vector3.forward);
            for(int i=0;i<n;i++){
                float a=2*Mathf.PI*i/n;
                pts[j*n+i]=path[j]+radius*.001f*(Mathf.Cos(a)*side+Mathf.Sin(a)*Vector3.forward);
            }
        }
        return Shape(root,"Ống thủy tinh",Grid("Gas hose",pts,n),mat,Vector3.zero);
    }
}
}
