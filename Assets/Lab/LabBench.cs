using UnityEngine;
using static Lab26110.LabGeometry;
namespace Lab26110 {
public sealed class LabBench {
    readonly LabGeometry geo=new LabGeometry();
    // The printed target is 200 x 149.3 mm. Keep the foreground row inside its lower edge.
    public const float CardScale=.88f, CardOffset=.032f;
    public readonly Transform Root,Left,Right,Mouth;
    readonly Transform bridge;
    public readonly BenchProps Props;
    readonly Transform[] rings=new Transform[3];
    readonly Material glow;
    readonly ReactionEffects fx;
    readonly LiquidController flask,cup;
    readonly Transform flaskPowder,cupPowder;
    static readonly Color VinegarTint=new Color(1,.74f,.26f,.48f);
    static readonly Color WaterTint=new Color(.34f,.73f,.99f,.56f);
    static readonly Color LimeTint=new Color(.35f,.90f,.89f,.14f);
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
        var powder=geo.Surface("F7F4E9",.97f,.06f,2994);
        flaskPowder=geo.Solid(Left,PrimitiveType.Cylinder,P(0,4),P(52,.5f,52),powder);
        cupPowder=geo.Solid(Right,PrimitiveType.Cylinder,P(0,4),P(44,.5f,44),powder);
        flaskPowder.name="Cặn baking soda trong bình";
        cupPowder.name="Cặn baking soda trong cốc";
        glow=geo.Surface("C8FF7B",1,0,3030);
        rings[0]=geo.Ring(Left,35,1,.67f,glow);
        rings[1]=geo.Ring(Right,35,1,.67f,glow);
        rings[2]=geo.Ring(Left,14,82,.82f,glow);
        DropZone.Create(Left,ZoneType.Flask,P(0,29),P(74,58,62));
        DropZone.Create(Right,ZoneType.Cup,P(0,31),P(72,65,62));
        Mouth=DropZone.Create(Left,ZoneType.FlaskMouth,P(0,79),P(38,42,38)).transform;
        fx=new ReactionEffects(geo,Left,Right,bridge);
        Props=new BenchProps(geo,this,bridge,liquid,glow);
    }
    public void FitCard(){
        Root.localPosition=Vector3.forward*CardOffset;
        Root.localScale=Vector3.one*CardScale;
    }
    public ZoneType? Destination(Camera view,Vector2 pos,ToolType tool){
        var zone=DropZone.At(view,pos);
        if(zone){
            if(tool==ToolType.Tube && zone.zone==ZoneType.Flask)return ZoneType.FlaskMouth;
            return zone.zone;
        }
        // A little tolerance above a lip makes it possible to pour without covering it with a finger.
        for(int i=0;i<2;i++){
            var vessel=i==0?Left:Right;
            var rim=vessel.TransformPoint(P(0,vessel==Left?83:58));
            Vector3 px=view.WorldToScreenPoint(rim);
            float r=Vector2.Distance(px,view.WorldToScreenPoint(rim+view.transform.right*.029f*Root.lossyScale.x));
            if(px.z>0 && Vector2.Distance(pos,px)<Mathf.Max(r,.034f*Mathf.Min(Screen.width,Screen.height)))
                return vessel==Left?ZoneType.FlaskMouth:ZoneType.Cup;
        }
        return null;
    }
    public void Place(Transform target,Vector3 position,bool compact){
        var left=target==Left;
        var other=left?Right:Left;
        float x=Mathf.Clamp(left?-position.x:position.x,.028f,compact?.069f:.053f);
        x=Mathf.Max(x,.069f-Mathf.Abs(other.localPosition.x));
        var next=new Vector3(left?-x:x,0,Mathf.Clamp(position.z,compact?-.026f:-.051f,.044f));
        (left?flask:cup).Nudge(next-target.localPosition);
        target.localPosition=next;
    }
    static Color Tint(Vessel v){
        if(v.Volume<=0)return Color.clear;
        return (VinegarTint*v.vinegar+WaterTint*v.water+LimeTint*v.lime)/v.Volume;
    }
    static void Powder(Transform disk,Vessel v,ChemConfig c){
        float fraction=v.Undissolved(c)/c.packet;
        disk.gameObject.SetActive(fraction>.001f);
        if(fraction<=.001f)return;
        var scale=disk.localScale;
        scale.y=Mathf.Lerp(.0005f,.002f,Mathf.Clamp01(fraction));
        disk.localScale=scale;
        disk.localPosition=P(0,3)+Vector3.up*scale.y;
    }
    public void Draw(LabRun r,bool paused){
        var chem=r.Chem;
        var f=chem.Flask;var c=chem.Cup;
        bool pouring=LabRun.IsBottle(r.Motion);
        bool toCup=r.Target==ZoneType.Cup;
        flask.Display(f.Volume/chem.C.vinegarDose,Tint(f),f.Cloud(chem.C),r.Elapsed,pouring&&!toCup);
        cup.Display(c.Volume/chem.C.limeDose,Tint(c),c.Cloud(chem.C),r.Elapsed,pouring&&toCup);
        Powder(flaskPowder,f,chem.C);
        Powder(cupPowder,c,chem.C);
        Props.Draw(r);
        bool holding=r.Selected!=ToolType.None;
        int which=r.Selected==ToolType.Tube?2:r.Selected==ToolType.Limewater?1:0;
        if(Props.Hover.HasValue)which=Props.Hover==ZoneType.Cup?1:r.Selected==ToolType.Tube?2:0;
        for(int i=0;i<rings.Length;i++)
            rings[i].gameObject.SetActive(r.Accepts && i==which && holding && (r.Guided||Props.Hover.HasValue));
        Color light=Color.Lerp(new Color(.55f,1,.12f,.69f),new Color(.78f,1,.45f,1),.5f+.5f*Mathf.Sin(Time.unscaledTime*3));
        if(Props.Hover.HasValue){
            bool ok=r.MayApply(r.Selected,Props.Hover.Value);
            light=ok?new Color(.56f,1,.93f):new Color(1,.4f,.25f);
        }
        glow.SetColor("_BaseColor",r.Shake>0?new Color(1,.46f,.29f):light);
        fx.Draw(r,paused||!r.Tracked);
    }
}
}
