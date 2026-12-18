using UnityEngine;
using UnityEngine.EventSystems;
namespace Lab26110 {
// This surface survives HUD rebuilds while a finger owns a tool. Only one pointer
// can move a physical prop. A second touch is reserved for the camera.
public sealed class TouchSurface:MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IDragHandler {
    LabManager m;
    const int Idle=int.MinValue;
    int owner=Idle;
    Transform vessel;
    ToolType tool;
    Vector3 offset;
    Vector2 origin,point;
    bool dragging,pouring;
    float dwell;
    LabRun Run=>m.Run;
    LabBench Bench=>m.Bench;
    BenchProps Props=>Bench.Props;
    bool Available=>m && !m.Paused && Run.Tracked;
    public void Bind(LabManager manager){m=manager;}
    public void OnPointerDown(PointerEventData e){
        if(!Available || owner!=Idle || e.button!=PointerEventData.InputButton.Left || m.Studio.Pinching)return;
        owner=e.pointerId;
        point=origin=e.position;dragging=pouring=false;dwell=0;
        tool=Run.Accepts ? Props.Pick(m.View,point) : ToolType.None;
        if(tool!=ToolType.None){
            if(!m.HasStarted)Run.BeginLog(m.TestFolder);
            Props.Focus=tool;return;
        }
        var z=DropZone.At(m.View,point);
        if(z && Run.Accepts){
            vessel=z.zone==ZoneType.Cup?Bench.Right:Bench.Left;
            offset=vessel.localPosition-TablePoint(point);
        }
        else if(!m.Ar)m.Studio.BeginDrag(point);
    }
    Vector3 TablePoint(Vector2 pt){
        var ray=m.View.ScreenPointToRay(pt);
        var plane=new Plane(Bench.Root.up,vessel.TransformPoint(Pivot));
        if(plane.Raycast(ray,out var d))return Bench.Root.InverseTransformPoint(ray.GetPoint(d));
        return vessel.localPosition-offset;
    }
    static readonly Vector3 Pivot=Vector3.up*.023f;
    public void OnDrag(PointerEventData e){
        if(e.pointerId!=owner || !Available)return;
        if(m.Studio.Pinching){Cancel();return;}
        point=e.position;
        if(!dragging){
            if((point-origin).sqrMagnitude<Mathf.Pow(Mathf.Max(5,Screen.height*.008f),2))return;
            dragging=true;
            if(tool!=ToolType.None)Run.Select(tool);
        }
        if(tool!=ToolType.None)Follow();
        else if(vessel && Run.Accepts){
            if(!Run.Chem.Tube)Bench.Place(vessel,TablePoint(point)+offset,Props.Compact||m.Ar);
        }
        else if(!m.Ar)m.Studio.Drag(point);
    }
    ZoneType? Target()=>Bench.Destination(m.View,point,tool);
    void Follow(){
        var z=Target();
        if(pouring){
            if(Run.Motion==tool && (!z.HasValue || (z==ZoneType.Cup)!=(Run.Target==ZoneType.Cup))){
                if(Run.StopPour()>=0){
                    pouring=false;dwell=0;
                    Run.Select(tool);
                }else return;
            }else return;
        }
        if(!Run.Accepts || Run.Selected!=tool)return;
        if(z!=Props.Hover)dwell=0;
        Props.Hold(tool,m.View,point,z);
    }
    void Update(){
        if(!Available || m.Studio.Pinching){Cancel();return;}
        if(owner==Idle){
#if UNITY_STANDALONE || UNITY_EDITOR
            if(UnityEngine.InputSystem.Mouse.current!=null && Run.Accepts)
                Props.Focus=Props.Pick(m.View,UnityEngine.InputSystem.Mouse.current.position.ReadValue());
#endif
            return;
        }
        if(!dragging || tool==ToolType.None)return;
        if(pouring){
            if(Run.Motion!=tool){Clear();return;}
            var receiver=Run.Target==ZoneType.Cup?Bench.Right:Bench.Left;
            Vector2 foot=m.View.WorldToScreenPoint(receiver.position);
            Vector2 rim=m.View.WorldToScreenPoint(receiver.TransformPoint(Vector3.up*(receiver==Bench.Left?.083f:.058f)));
            var axis=rim-foot;
            Run.Tilt(axis.sqrMagnitude<100?.75f:Vector2.Dot(point-foot,axis)/axis.sqrMagnitude);
            return;
        }
        Follow();
        var zone=Props.Hover;
        if(!zone.HasValue || !LabRun.IsBottle(tool) || !Run.MayApply(tool,zone.Value))return;
        dwell+=Time.unscaledDeltaTime;
        if(dwell<.24f)return;
        pouring=true;
        m.Apply(zone.Value);
    }
    public void OnPointerUp(PointerEventData e){
        if(e.pointerId!=owner)return;
        if(!Available || m.Studio.Pinching){Cancel();return;}
        point=e.position;
        if(pouring){
            // A quick drop is a full pour. Holding through the start of the stream
            // grants continuous control, including stopping mid-dose.
            if(Run.Motion==tool && Run.Progress>.22f && Run.Progress<.84f){
                float ml=Run.StopPour();
                if(ml>=0)m.Toast("Đã rót "+ml.ToString("0.#")+" mL");
            }
        }else if(dragging && tool!=ToolType.None && Run.Selected==tool){
            var z=Target();
            if(z.HasValue)m.Apply(z.Value);else Run.Deselect();
        }else if(!dragging && Run.Accepts){
            if(tool!=ToolType.None){
                if(tool==Run.Selected)Run.Deselect();else Run.Select(tool);
            }else if(Run.Selected!=ToolType.None){
                var z=Bench.Destination(m.View,point,Run.Selected);
                if(z.HasValue)m.Apply(z.Value);else Run.Deselect();
            }else if(vessel){
                if(!Run.Guided)m.OpenVessel(vessel==Bench.Right);
                else m.Toast((vessel==Bench.Left?"Bình tam giác":"Cốc thủy tinh")+"  ·  Kéo để di chuyển");
            }
        }
        Clear();
    }
    void Clear(){
        owner=Idle;tool=ToolType.None;vessel=null;
        pouring=dragging=false;
        if(m && m.Bench!=null){Props.Release();m.Studio.EndDrag();}
    }
    public void Cancel(){
        if(owner==Idle)return;
        if(m && m.Run!=null){
            if(pouring && Run.Motion==tool)Run.StopPour();
            if(dragging)Run.Deselect();
        }
        Clear();
    }
    void OnDisable(){Cancel();}
    void OnApplicationFocus(bool focus){if(!focus)Cancel();}
}
}
