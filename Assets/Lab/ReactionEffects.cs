using System.Collections.Generic;
using UnityEngine;
using static Lab26110.LabGeometry;
namespace Lab26110 {
public sealed class ReactionEffects {
    readonly ParticleSystem flask,cup,escape;
    readonly List<Vector3> path=new List<Vector3>();
    readonly Transform[] beads=new Transform[9];
    readonly float length;
    readonly Transform tube;
    public ReactionEffects(LabGeometry g,Transform left,Transform right,Transform bridge){
        tube=bridge;
        var white=g.Surface("F6FFFF",.94f,.7f,2998);
        var clear=g.Surface("76CCE4",.63f,.92f,3010);
        var cork=g.Surface("FF9253",1,.14f,2993);
        g.Shape(bridge,"Nút",g.Spin(0,75,9,75,11.5f,87,11.5f,90,0,90),cork,P(-46,0));
        g.Ring(Node(bridge,"Đai nút",P(-46,0)),11.7f,86,1.2f,g.Surface("703D39",1,.1f,3013));
        path.Add(P(-46,70));path.Add(P(-46,102));
        for(int i=1;i<=12;i++){
            float a=i*Mathf.PI/24;
            path.Add(P(-34-12*Mathf.Cos(a),102+12*Mathf.Sin(a)));
        }
        path.Add(P(34,114));
        for(int i=1;i<=12;i++){
            float a=i*Mathf.PI/24;
            path.Add(P(34+12*Mathf.Sin(a),102+12*Mathf.Cos(a)));
        }
        path.Add(P(46,14));g.Hose(bridge,path,3.6f,clear);
        Node(bridge,"TubeTip",path[path.Count-1]);
        for(int i=1;i<path.Count;i++)length+=Vector3.Distance(path[i],path[i-1]);
        for(int i=0;i<beads.Length;i++)beads[i]=g.Ball(tube,Vector3.zero,3.5f,white);
        flask=Emitter(left,P(0,4),.012f,.85f,.043f,.00345f,white);
        cup=Emitter(right,P(0,14),.0055f,.86f,.038f,.0042f,g.Surface("58B5D0",.93f,1,3012));
        escape=Emitter(left,P(0,84),.0045f,.83f,.064f,.005f,g.Surface("C1E9FC",.31f,.45f,3020));
    }
    static ParticleSystem Emitter(Transform parent,Vector3 pos,float radius,float life,float speed,float size,Material mat){
        var t=Node(parent,"CO₂",pos);
        t.localRotation=Quaternion.Euler(-90,0,0);
        var ps=t.gameObject.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=ps.main;main.playOnAwake=false;main.loop=true;main.duration=1;main.maxParticles=70;
        main.startLifetime=life;main.startSpeed=speed;main.startSize=new ParticleSystem.MinMaxCurve(.52f*size,size);
        main.simulationSpace=ParticleSystemSimulationSpace.Local;main.scalingMode=ParticleSystemScalingMode.Hierarchy;
        main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
        var emission=ps.emission;emission.rateOverTime=0;
        var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Cone;shape.angle=6;shape.radius=radius;
        var rend=ps.GetComponent<ParticleSystemRenderer>();rend.renderMode=ParticleSystemRenderMode.Mesh;
        var b=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rend.mesh=b.GetComponent<MeshFilter>().sharedMesh;b.SetActive(false);Object.Destroy(b);
        rend.sharedMaterial=mat;
        var scale=ps.sizeOverLifetime;scale.enabled=true;
        scale.size=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,.2f),new Keyframe(.25f,1),new Keyframe(.84f,.85f),new Keyframe(1,0)));
        return ps;
    }
    static void Emit(ParticleSystem p,float rate,bool paused,bool reset){
        if(reset){p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);return;}
        if(paused){if(p.isPlaying)p.Pause();return;}
        var e=p.emission;e.rateOverTime=rate;
        if(!p.isPlaying)p.Play();
    }
    public void Draw(LabRun r,bool paused){
        var v=r.V;
        float rate=v.gas.rate*r.D.tau/r.D.total;
        bool reacting=v.acid && v.soda;
        Emit(flask,rate*40,paused,!reacting);
        Emit(cup,v.tube&&v.lime?rate*30:0,paused,!reacting||!v.tube);
        Emit(escape,v.tube?0:rate*13,paused,!reacting||v.tube);
        for(int i=0;i<beads.Length;i++){
            beads[i].gameObject.SetActive(v.tube && rate>.015f && i<Mathf.Ceil(rate*9));
            float remaining=Mathf.Repeat(r.Elapsed*.145f+i*length/beads.Length,length);
            for(int j=1;j<path.Count;j++){
                float d=Vector3.Distance(path[j-1],path[j]);
                if(remaining<=d){beads[i].localPosition=Vector3.Lerp(path[j-1],path[j],remaining/d);break;}
                remaining-=d;
            }
        }
    }
}
}
