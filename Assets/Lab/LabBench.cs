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
        var edge=geo.Surface("DDF8FF",.78f,.7f,3018);
        edge.SetColor("_BaseColor",Left.GetComponent<Apparatus>().edge);
        var ticks=geo.Surface("FAFFFF",.98f,.1f,3020);
        var tray=geo.Surface("142F46",.89f,.03f,2950);
        var strip=geo.Surface("69DAD3",.84f,.3f,2955);
        geo.Box(Root,P(0,-3,0),P(184,5,85),tray);
        geo.Box(Root,P(0,-.4f,-41),P(182,.6f,1.3f),strip);
        for(int i=-8;i<=8;i++)geo.Box(Root,P(i*10,-.4f,-37),P(.65f,.6f,i%2==0?4:2),strip);
        var pad=geo.Surface("35596E",1,.15f,2960);
        foreach(var t in new[]{Left,Right}){
            geo.Solid(t,PrimitiveType.Cylinder,Vector3.zero,P(73,.6f,73),pad);
            geo.Ring(t,35,1,.48f,strip);
        }
        geo.Shape(Left,"Bình tam giác",geo.Spin(0,1,29,1,31,2,32,4,32,7,30,12,12,53,10,59,10,80,11,82,10,84,9,83,8,81,8,59),glass,Vector3.zero);
        geo.Ring(Left,10,82,1.4f,edge);geo.Ring(Left,31,4,.95f,edge);
        geo.Shape(Right,"Cốc nhận khí",geo.Spin(0,1,23,1,26,3,26,56,27,58,25,58,24,56,24,4),glass,Vector3.zero);
        geo.Ring(Right,26,58,1.23f,edge);geo.Ring(Right,25,3,1,edge);
        for(int i=0;i<8;i++){
            float h=10+i*5.8f, len=i%2==0?9:5;
            geo.Box(Right,P(7+len*.5f,h,-23.8f),P(len,.86f,1.1f),ticks).localRotation=Quaternion.Euler(0,-24,0);
            float z=-(30-(h-10)*.435f);
            geo.Box(Left,P(0,h,z-.6f),P(len,.88f,1),ticks);
        }
        flask=new LiquidController(geo,Left,liquid,geo.Spin(0,2,28,2,30,4,30,7,28,12,10,53,8,59,8,79,0,79),false);
        cup=new LiquidController(geo,Right,liquid,geo.Spin(0,3,24,3,24.6f,5,24.6f,56,0,56),true);
        glow=geo.Surface("64FFCA",1,0,3030);
        rings[0]=geo.Ring(Left,36,2,1.92f,glow);
        rings[1]=geo.Ring(Right,36,2,1.92f,glow);
        rings[2]=geo.Ring(Left,15,82,2,glow);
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
        for(int i=0;i<rings.Length;i++)rings[i].gameObject.SetActive(r.Accepts&&r.Guided&&i==which);
        glow.SetColor("_BaseColor",Color.Lerp(new Color(.1f,1,.72f),Color.white,.4f+.35f*Mathf.Sin(r.Elapsed*5)));
        fx.Draw(r,paused||r.Check>=0||!r.Tracked);
    }
}
}
