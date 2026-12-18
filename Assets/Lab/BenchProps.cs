using UnityEngine;
using static Lab26110.LabGeometry;
namespace Lab26110 {
// One transform for each tool, from its place on the table to the point of use.
public sealed class BenchProps {
    sealed class Prop {
        public Transform item,basePoint,cap,halo;
        public BoxCollider hit;
        public Material fluid;
        public Vector3 home;
        public Quaternion rotation;
        public float size;
        public bool active;
        public Vector3 start;
        public Quaternion orientation;
        public float startSize;
    }
    readonly Prop[] props=new Prop[6];
    readonly Transform root,stand,stream,parcel,cupParcel;
    readonly LabGeometry geo;
    readonly Material glow,flow;
    readonly Shader liquid;
    readonly LabBench bench;
    public ToolType Held {get;private set;}
    public ToolType Focus {get;set;}
    public ZoneType? Hover {get;private set;}
    Vector3 localGrab;
    bool first=true;
    public bool Compact=>Screen.width<1.32f*Screen.height;
    public BenchProps(LabGeometry g,LabBench bench,Transform bridge,Shader liquid,Material glow) {
        this.bench=bench;root=bench.Root;geo=g;this.liquid=liquid;this.glow=glow;
        Bottle(ToolType.Vinegar,"GIẤM","CH₃COOH","FFAD37","C76408","FFF2D5");
        Bottle(ToolType.Limewater,"NƯỚC VÔI","Ca(OH)₂","4AE1CD","087568","DCFFF4");
        Bottle(ToolType.Water,"NƯỚC CẤT","H₂O","6BB9F6","2B66BE","D6EFFF");
        Packet();
        Add(ToolType.Tube,bridge,P(0,65),P(115,115,33),32);
        stand=Node(root,"Giá đỡ ống dẫn",Vector3.zero);
        var metal=g.Opaque("69898F",.92f);
        var rubber=g.Opaque("17363D",.38f);
        g.Solid(stand,PrimitiveType.Cylinder,P(0,2),P(64,2,33),rubber);
        g.Solid(stand,PrimitiveType.Cylinder,P(0,4),P(64,.5f,33),metal);
        foreach(float x in new[]{-15f,15f}){
            g.Solid(stand,PrimitiveType.Cylinder,P(x,28,5),P(2.1f,24,2.1f),metal);
            g.Box(stand,P(x,51,1),P(4,3,12),rubber);
            g.Box(stand,P(x,53,-4),P(4,6,2),rubber);
        }
        flow=g.Surface("FFF4D3",.74f,.91f,3011);
        stream=geo.Solid(root,PrimitiveType.Cylinder,Vector3.zero,Vector3.one,flow);
        var paper=geo.Surface("EDE4FF",1,.08f,2994);
        var ink=geo.Surface("9166E9",1,0,2995);
        Transform Parcel(Transform vessel){
            var packet=geo.Box(vessel,P(0,11),P(11,14,6),paper);
            geo.Box(packet,Vector3.zero,new Vector3(1.04f,.29f,1.08f),ink);
            packet.localRotation=Quaternion.Euler(12,22,30);
            return packet;
        }
        parcel=Parcel(bench.Left);
        cupParcel=Parcel(bench.Right);
    }
    Prop Add(ToolType kind,Transform item,Vector3 handle,Vector3 box,float footprint){
        var p=new Prop{item=item,basePoint=Node(root,"Vị trí "+kind,Vector3.zero)};
        p.hit=item.gameObject.AddComponent<BoxCollider>();
        p.hit.center=handle;p.hit.size=box;
        geo.Shadow(p.basePoint,footprint*4);
        p.halo=geo.Ring(p.basePoint,footprint+4,1,.76f,glow);
        props[(int)kind]=p;return p;
    }
    void Bottle(ToolType kind,string title,string formula,string tint,string accent,string label){
        var t=Node(root,title,Vector3.zero);
        var p=Add(kind,t,P(0,36),P(41,78,41),19);
        var glass=geo.Surface("E3F8FD",.22f,1,3014);
        glass.SetFloat("_Wall",1);
        var edge=geo.Surface("C9F8FF",.43f,.96f,3016);
        var rubber=geo.Opaque(accent,.28f);
        var band=geo.Opaque(tint,.26f);
        geo.Shape(t,"Chai thủy tinh",geo.Spin(0,1,15,1,18,2,19,4,19,49,18.7f,52,17,55,10,59,8,61,8,69,9,70,9,72,7,73,6,72,6,63),glass,Vector3.zero);
        geo.Ring(t,17.7f,3,1.1f,edge);geo.Ring(t,8,71,1.05f,edge);
        p.fluid=geo.Liquid(liquid);
        p.fluid.SetFloat("_DepthWrite",0);p.fluid.SetFloat("_Studio",1);
        ColorUtility.TryParseHtmlString("#"+tint,out var c);c.a=.74f;
        p.fluid.SetColor("_BaseColor",c);
        p.fluid.SetColor("_TopColor",Color.Lerp(c,Color.white,.32f));
        geo.Shape(t,"Dung dịch",geo.Spin(0,3,15,3,17.5f,5,17.5f,49,16,54,7,59,6,62,6,72,0,72),p.fluid,Vector3.zero);
        geo.Shape(t,"Nhãn",geo.Spin(19.1f,15,19.1f,40),geo.Opaque(label,.08f),Vector3.zero);
        geo.Shape(t,"Dải màu",geo.Spin(19.23f,14,19.23f,17),band,Vector3.zero);
        geo.Ring(t,19.13f,40,.45f,rubber);
        geo.Print(t,title,P(0,31,-19.68f),title=="GIẤM"?19:30,"103036",19.68f);
        geo.Print(t,formula,P(0,22.5f,-19.68f),formula=="H₂O"?9:19,"234047",19.68f);
        geo.Ring(t,8.1f,64,.9f,rubber);
        p.cap=Node(t,"Nắp vặn",P(0,65));
        geo.Shape(p.cap,"Nắp",geo.Spin(0,0,10.5f,0,11,1,11,10,10,11,0,11),rubber,Vector3.zero);
        geo.Ring(p.cap,10.7f,1,.5f,band);
        geo.Ring(p.cap,10.3f,10.3f,.48f,band);
        for(int i=0;i<28;i++){
            float a=i*2*Mathf.PI/28;
            var rib=geo.Box(p.cap,P(11*Mathf.Sin(a),5.8f,11*Mathf.Cos(a)),P(.68f,7.3f,.38f),band);
            rib.localRotation=Quaternion.Euler(0,i*360f/28,0);
        }
    }
    void Packet(){
        var t=Node(root,"Gói baking soda",Vector3.zero);
        Add(ToolType.Soda,t,P(0,25),P(38,54,17),17);
        var paper=geo.Opaque("E8E1FF",.2f);
        var ink=geo.Opaque("7957DC",.27f);
        geo.Shape(t,"Túi giấy",geo.Pouch(17,4,1,16,8,3.4f,15,15,5.6f,15,26,6,15,37,5.6f,16,42,3.4f,17,44,1),paper,Vector3.zero);
        geo.Shape(t,"Mực tím",geo.Pouch(15.7f,12,5,15.3f,15,5.78f,15.3f,26,6.24f,15.3f,37,5.78f,15.7f,39,5),ink,Vector3.zero);
        var seam=geo.Opaque("AD9DE6",.18f);
        foreach(float y in new[]{3f,46f}){
            geo.Box(t,P(0,y),P(35,5,2.3f),paper);
            for(int i=-8;i<=8;i++)geo.Box(t,P(i*2,y,-1.2f),P(.48f,4,.22f),seam);
        }
        geo.Print(t,"BAKING",P(0,29,-6.7f),23,"FFFFFF");
        geo.Print(t,"SODA",P(0,20,-6.7f),18,"FFFFFF");
    }
    public Vector3 Handle(ToolType kind){
        var p=props[(int)kind];return p.item.TransformPoint(p.hit.center);
    }
    public Transform Model(ToolType kind)=>props[(int)kind].item;
    public ToolType Pick(Camera camera,Vector2 point){
        var ray=camera.ScreenPointToRay(point);
        Physics.SyncTransforms();
        float distance=5;
        ToolType result=ToolType.None;
        for(int i=1;i<props.Length;i++){
            var p=props[i];
            if(p.hit.enabled && p.item.gameObject.activeInHierarchy && p.hit.Raycast(ray,out var hit,distance)){
                result=(ToolType)i;distance=hit.distance;
            }
        }
        if(result==ToolType.None)return result;
        var z=DropZone.At(camera,point);
        if(z && z.GetComponent<Collider>().Raycast(ray,out _,distance))return ToolType.None;
        return result;
    }
    public void Hold(ToolType t,Camera view,Vector2 pt,ZoneType? zone){
        Held=t;Hover=zone;
        var ray=view.ScreenPointToRay(pt);
        var plane=new Plane(view.transform.forward,root.TransformPoint(P(0,42,Compact? -112:-54)));
        if(plane.Raycast(ray,out float d)){
            localGrab=root.InverseTransformPoint(ray.GetPoint(d));
            localGrab.y=Mathf.Clamp(localGrab.y,.024f,.128f);
        }
    }
    public void Release(){Held=Focus=ToolType.None;Hover=null;}
    void Layout(ToolType t,Prop p,bool compact,bool practice){
        float x=0,z=0,scale=1,y=0;
        float yaw=0;
        if(compact){
            x=t==ToolType.Vinegar?-76:t==ToolType.Limewater?-26:t==ToolType.Soda?22:74;
            if(practice)x=t==ToolType.Vinegar?-82:t==ToolType.Water?-44:t==ToolType.Limewater?-6:t==ToolType.Soda?30:73;
            scale=practice?.71f:.82f;z=-94;
        }else {
            x=t==ToolType.Vinegar?-157:t==ToolType.Limewater?-109:t==ToolType.Soda?95:155;
            if(practice && LabRun.IsBottle(t)){scale=.79f;x=t==ToolType.Vinegar?-174:t==ToolType.Water?-136:-98;}
            if(t==ToolType.Soda)z=-10;
            if(t==ToolType.Limewater)z=9;
            if(t==ToolType.Tube)z=2;
        }
        if(t==ToolType.Tube){
            stand.localPosition=P(x,0,z);
            stand.localScale=Vector3.one*scale;
            y=-6*scale;scale*=.52f;
        }else yaw=Mathf.Atan2(x-18,compact?226:340)*Mathf.Rad2Deg;
        p.home=P(x,y,z);p.size=scale;
        p.rotation=Quaternion.Euler(0,yaw,0);
        p.basePoint.localPosition=P(x,0,z);
        p.basePoint.localScale=Vector3.one*((t==ToolType.Tube?scale/.52f:scale));
    }
    public void Draw(LabRun r){
        bool compact=Compact || r.Ar && r.Step!=LabStep.Result;
        float u=r.Progress;
        stream.gameObject.SetActive(false);
        parcel.gameObject.SetActive(r.Chem.Flask.pendingSoda>0);
        cupParcel.gameObject.SetActive(r.Chem.Cup.pendingSoda>0);
        for(int i=1;i<props.Length;i++){
            var t=(ToolType)i;
            var p=props[i];
            bool moving=r.Motion==t;
            bool connected=t==ToolType.Tube && r.Chem.Tube;
            bool used=t==ToolType.Soda && r.Guided && r.Chem.Flask.Packets>0 && !moving;
            bool visible=!(t==ToolType.Water && r.Guided) && !used;
            p.item.gameObject.SetActive(visible);
            p.basePoint.gameObject.SetActive(visible && (t==ToolType.Tube || !moving && Held!=t));
            if(!visible){p.active=false;continue;}
            Layout(t,p,compact,!r.Guided);
            bool held=Held==t && !moving;
            bool selected=r.Selected==t;
            bool lit=r.Accepts && (r.Selected==ToolType.None ? (r.Guided ? r.Expected==t : Focus==t) : selected);
            p.halo.gameObject.SetActive(lit);
            p.hit.enabled=!moving && !connected;
            float size=p.size;
            Vector3 pos=p.home;
            Quaternion rot=p.rotation;
            if(moving && !p.active){
                p.start=p.item.localPosition;p.orientation=p.item.localRotation;
                p.startSize=p.item.localScale.y;
            }
            p.active=moving;
            if(moving && u<.4f){
                pos=p.start;rot=p.orientation;size=p.startSize;
            }
            if(held){
                size=Mathf.Lerp(size,1,.42f);
                pos=localGrab-p.hit.center*size;
                pos.y=Mathf.Max(.009f,pos.y);
                rot=Quaternion.Euler(0,0,LabRun.IsBottle(t)?-10:6);
            }else if(selected || Focus==t && r.Accepts){
                pos.y+=selected?.011f:.003f;
            }
            float tilt=0;
            if(LabRun.IsBottle(t)){
                bool aiming=held && Hover.HasValue && r.MayApply(t,Hover.Value);
                bool toCup=moving?r.Target==ZoneType.Cup:Hover==ZoneType.Cup;
                var dest=toCup?bench.Right:bench.Left;
                float top=toCup?58:84;
                float amount=moving?r.Dispensed:0;
                if(aiming || moving){
                    float reach=aiming?1:Mathf.SmoothStep(0,1,Mathf.Min(u/.21f,(1-u)/.15f));
                    float sign=toCup?1:-1;
                    size=Mathf.Lerp(size,compact?.88f:1,reach);
                    float angle=aiming?70:Mathf.Lerp(70,Mathf.Lerp(92,109,(r.Flow-.4f)/.82f),Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.21f,u)))+7*amount;
                    var targetRot=Quaternion.Euler(0,0,sign*angle);
                    var nozzle=dest.localPosition+P(sign*2,top+19);
                    var tip=targetRot*P(0,72)*size;
                    pos=Vector3.Lerp(pos,nozzle-tip,reach);
                    rot=Quaternion.Slerp(rot,targetRot,reach);
                    if(moving && u>.21f && u<.845f){
                        var vessel=r.Chem.Of(toCup);
                        float liquidHeight=toCup?3+41.5f*vessel.Volume/r.Chem.C.limeDose:2+38*vessel.Volume/r.Chem.C.vinegarDose;
                        float bottom=Mathf.Lerp(top,Mathf.Min(top-2,liquidHeight),Mathf.Clamp01((u-.21f)*12));
                        stream.gameObject.SetActive(true);
                        stream.localPosition=dest.localPosition+P(0,(top+18+bottom)*.5f);
                        float w=3.1f*Mathf.Sqrt(r.Flow)+.2f*Mathf.Sin(r.Elapsed*24);
                        stream.localScale=P(w,(top+18-bottom)*.5f,w);
                        flow.SetColor("_BaseColor",p.fluid.GetColor("_BaseColor"));
                    }
                }
                p.cap.gameObject.SetActive(!(held || moving));
                tilt=amount;
            }else if(t==ToolType.Soda && (moving || held && Hover.HasValue && r.MayApply(t,Hover.Value))){
                float drop=moving?Mathf.SmoothStep(0,1,Mathf.InverseLerp(.36f,.94f,u)):0;
                float approach=moving?Mathf.SmoothStep(0,1,u/.32f):1;
                bool toCup=moving?r.Target==ZoneType.Cup:Hover==ZoneType.Cup;
                var dest=toCup?bench.Right:bench.Left;
                size=Mathf.Lerp(size,.31f,approach);
                pos=Vector3.Lerp(pos,dest.localPosition+P(0,Mathf.Lerp(toCup?68:94,6,drop*drop)),approach);
                rot=Quaternion.Euler(0,0,drop*15);
            }else if(t==ToolType.Tube && (moving || connected || held && Hover.HasValue && Hover.Value!=ZoneType.Cup)){
                var span=bench.Right.localPosition-bench.Left.localPosition;
                var center=(bench.Left.localPosition+bench.Right.localPosition)*.5f;
                float lift=connected&&!moving?0:moving?Mathf.Pow(1-u,2)*.035f:.022f;
                float approach=moving?Mathf.SmoothStep(0,1,u/.35f):1;
                pos=Vector3.Lerp(pos,center+Vector3.up*lift,approach);
                rot=Quaternion.Slerp(rot,Quaternion.FromToRotation(Vector3.right,span.normalized),approach);
                size=Mathf.Lerp(size,1,approach);
                Vector3 ratio=new Vector3(Mathf.Lerp(size,span.magnitude/.092f,approach),size,size);
                p.item.localScale=ratio;
            }
            bool tubeInUse=t==ToolType.Tube && (moving || connected || held && Hover.HasValue && Hover.Value!=ZoneType.Cup);
            float damping=first || connected&&!moving?1:1-Mathf.Exp(-Time.unscaledDeltaTime*(held || moving?32:18));
            p.item.localPosition=Vector3.Lerp(p.item.localPosition,pos,damping);
            p.item.localRotation=Quaternion.Slerp(p.item.localRotation,rot,damping);
            if(!tubeInUse)p.item.localScale=Vector3.Lerp(p.item.localScale,Vector3.one*size,damping);
            if(p.fluid){
                float cosine=Vector3.Dot(p.item.up,root.up);
                float height=Mathf.Lerp(49,19,tilt);
                float level=36*cosine+(height-36)*Mathf.Lerp(.43f,1,Mathf.Abs(cosine));
                p.fluid.SetVector("_FillAxis",root.up);
                p.fluid.SetVector("_WobbleAxis1",root.right);
                p.fluid.SetVector("_WobbleAxis2",root.forward);
                p.fluid.SetFloat("_WobbleX",Mathf.Sin(r.Elapsed*14)*(moving||held?.047f:.003f));
                p.fluid.SetFloat("_FillAmount",level*.001f*p.item.lossyScale.y);
            }
        }
        first=false;
    }
}
}
