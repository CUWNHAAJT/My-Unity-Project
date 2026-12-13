using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lab26110 {
public sealed class StudioHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    HUDController ui;
    RectTransform art;
    string hint;
    Vector2 home;
    float lift;
    bool hover;
    public void Bind(HUDController owner,RectTransform image,string note=null,float distance=2){
        ui=owner;art=image;hint=note;lift=distance;
        home=art.anchoredPosition;
    }
    public void OnPointerEnter(PointerEventData e){
        if(Mouse.current==null || e.dragging || Touchscreen.current?.primaryTouch.press.isPressed==true)return;
        hover=true;
        if(!string.IsNullOrEmpty(hint))ui.Tooltip(this,hint);
    }
    public void OnPointerExit(PointerEventData e){
        hover=false;
        if(ui)ui.ClearTooltip(this);
    }
    void Update(){
        if(!art || (!hover && art.anchoredPosition==home))return;
        Vector2 target=home+(hover?Vector2.up*lift:Vector2.zero);
        art.anchoredPosition=Vector2.Lerp(art.anchoredPosition,target,1-Mathf.Exp(-22*Time.unscaledDeltaTime));
        if((target-art.anchoredPosition).sqrMagnitude<.0025f)art.anchoredPosition=target;
    }
}
}
