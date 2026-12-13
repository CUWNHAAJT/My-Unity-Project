using UnityEngine;
using static Lab26110.LabGeometry;
namespace Lab26110 {
public sealed class LabBench {
    readonly LabGeometry geo=new LabGeometry();
    public readonly Transform Root,Left,Right,Mouth;
    readonly Transform bridge,package,pourer,stream;
    readonly Transform[] rings=new Transform[3];
    readonly Material streamMat,band,glow;
    readonly ReactionEffects fx;
    readonly LiquidController flask,cup;
    public void Dispose(){geo.Release();if(Root)Object.Destroy(Root.gameObject);}
    public LabBench(Transform anchor,Shader liquid,GameObject[] parts){
        Root=Node(anchor,"Bàn thí nghiệm",Vector3.zero);
        Transform Part(int n,Vector3 pos){
            var obj=Object.Instantiate(parts[n],Root,false);obj.transform.localPosition=obj.GetComponent<Apparatus>().offset;return obj.transform;
        }
        Left=Part(0,P(-46,0)); Right=Part(1,P(46,0)); bridge=Part(2,Vector3.zero);
        var glass=geo.Surface("BFE9FD",.16f,1,3010);
        glass.SetFloat("_Wall",1);
        var edge=geo.Surface("CBF2F6",.52f,.88f,3018);
        edge.SetColor("_BaseColor",Left.GetComponent<Apparatus>().edge);
        var ticks=geo.Surface("FAFFFF",.98f,.1f,3020);
        geo.Shadow(Left,134);
        geo.Shadow(Right,112);
        var foot=geo.Surface("477884",.55f,.84f,3008);
        geo.Ring(Left,30.5f,2.4f,1.6f,foot);
        geo.Ring(Right,24.8f,2.4f,1.6f,foot);
        geo.Shape(Left,"Bình tam giác",geo.Spin(0,1,29,1,31,2,32,4,32,7,30,12,12,53,10,59,10,80,11,82,10,84,9,83,8,81,8,59),glass,Vector3.zero);
        geo.Ring(Left,10,82,1.18f,edge);geo.Ring(Left,31,4,.66f,edge);
        geo.Shape(Right,"Cốc nhận khí",geo.Spin(0,1,23,1,26,3,26,56,27,58,25,58,24,56,24,4),glass,Vector3.zero);
        geo.Ring(Right,26,58,.93f,edge);geo.Ring(Right,25,3,.78f,edge);
        for(int i=0;i<8;i++){
            float h=10+i*5.8f, len=i%2==0?9:5;
            geo.Box(Right,P(5+len*.5f,h,-24.05f),P(len,.56f,.52f),ticks).localRotation=Quaternion.Euler(0,-24,0);
            float z=-(30-(h-10)*.435f);
            geo.Box(Left,P(-4,h,z-.16f),P(len,.56f,.55f),ticks);
        }
        flask=new LiquidController(geo,Left,liquid,geo.Spin(0,2,28,2,30,4,30,7,28,12,10,53,8,59,8,79,0,79),false);
        cup=new LiquidController(geo,Right,liquid,geo.Spin(0,3,24,3,24.6f,5,24.6f,56,0,56),true);
        glow=geo.Surface("C8FF7B",1,0,3030);
        rings[0]=geo.Ring(Left,35,1,.67f,glow);
        rings[1]=geo.Ring(Right,35,1,.67f,glow);
        rings[2]=geo.Ring(Left,14,82,.82f,glow);
        DropZone.Create(Left,ZoneType.Flask,P(0,29),P(74,58,62));
        DropZone.Create(Right,ZoneType.Cup,P(0,31),P(72,65,62));
        Mouth=DropZone.Create(Left,ZoneType.FlaskMouth,P(0,79),P(49,42,47)).transform;
        fx=new ReactionEffects(geo,Left,Right,bridge);
        package=geo.Box(Left,P(0,122),P(12,16,7),geo.Surface("F1E8FF",1,.05f,2994));
        geo.Box(package,Vector3.zero,new Vector3(1.04f,.34f,1.05f),geo.Surface("9166E9",1,0,2995));
        pourer=Node(Root,"Ca rót",Vector3.zero);
        var jug=Node(pourer,"Thân ca",P(-13,-32));
        geo.Shape(jug,"Ca",geo.Spin(0,0,13,0,13,32,12,32,12,1),glass,Vector3.zero);
        geo.Ring(jug,13,32,1,edge);
        band=geo.Surface("FFB94F",.92f,.35f,3014);
        geo.Solid(jug,PrimitiveType.Cylinder,P(0,14),P(26.5f,6,26.5f),band);
        streamMat=geo.Surface("FFF5BD",.73f,.74f,3011);
        stream=geo.Solid(Root,PrimitiveType.Cylinder,Vector3.zero,Vector3.one,streamMat);
    }
    public void Draw(LabRun r,bool paused){
        var v=r.V;float u=r.Progress;
        float poured=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.20f,.85f,u));
        bool acid=r.Motion==ToolType.Vinegar||r.Motion==ToolType.Water;
        bool lime=r.Motion==ToolType.Limewater;
        bool water=v.water||r.Motion==ToolType.Water;
        float jolt=r.Shake*6*Mathf.Sin(r.Shake*58);
        Left.localPosition=P(-46+(r.Shaken==ZoneType.Cup?0:jolt),0);
        Right.localPosition=P(46+(r.Shaken==ZoneType.Cup?jolt:0),0);
        flask.Display(v.acid||v.water?1:acid?poured:0,0,r.Elapsed,acid,water);
        cup.Display(v.lime?1:lime?poured:0,v.gas.Cloud(r.D),r.Elapsed,lime,false);
        pourer.gameObject.SetActive(acid||lime);
        stream.gameObject.SetActive((acid||lime)&&u>.19f&&u<.85f);
        if(acid||lime){
            float x=acid?-46:46,y=acid?114:98, start=acid?81:55;
            var c=water?new Color(.37f,.70f,1):acid?new Color(1,.74f,.28f):new Color(.35f,1,.87f);
            band.SetColor("_BaseColor",c);c.a=.72f;streamMat.SetColor("_BaseColor",c);
            float lift=Mathf.Clamp01(Mathf.Min(u*5,(1-u)*6));
            pourer.localPosition=P(x,y+25*(1-lift));
            pourer.localScale=Vector3.one*lift;
            pourer.localRotation=Quaternion.Euler(0,0,-65*lift);
            float h=start*(1-Mathf.Clamp01((u-.19f)*12))+poured*38;
            stream.localPosition=P(x,(y+h)*.5f);
            stream.localScale=P(3.3f,(y-h)*.5f,3.3f);
        }
        bool falling=r.Motion==ToolType.Soda;
        bool dry=v.soda&&!v.acid&&!v.water;
        package.gameObject.SetActive(falling||dry||(v.soda&&v.acid&&v.gas.delay>0));
        package.localPosition=P(0,falling?Mathf.Lerp(125,11,u*u):11);
        package.localRotation=Quaternion.Euler(14,22,falling?14+10*u:26);
        bridge.gameObject.SetActive(v.tube||r.Motion==ToolType.Tube);
        bridge.localPosition=P(0,r.Motion==ToolType.Tube?64*Mathf.Pow(1-u,2):0);
        var which=r.Expected==ToolType.Tube?2:r.Expected==ToolType.Limewater?1:0;
        for(int i=0;i<rings.Length;i++)rings[i].gameObject.SetActive(r.Accepts && i==which && r.Guided);
        glow.SetColor("_BaseColor",Color.Lerp(new Color(.55f,1,.12f,.63f),new Color(.78f,1,.45f,1),.5f+.5f*Mathf.Sin(Time.unscaledTime*3)));
        fx.Draw(r,paused||r.Check>=0||!r.Tracked);
    }
}
}
