using System;
using UnityEngine;
using UnityEngine.EventSystems;
namespace Lab26110 {
public sealed class TouchSurface:MonoBehaviour,IPointerClickHandler,IBeginDragHandler,IDragHandler,IEndDragHandler {
    public Action<Vector2> tap,begin,move,end;
    public void OnPointerClick(PointerEventData e){ if(!e.dragging && e.button==PointerEventData.InputButton.Left)tap?.Invoke(e.position); }
    public void OnBeginDrag(PointerEventData e){begin?.Invoke(e.position);}
    public void OnDrag(PointerEventData e){move?.Invoke(e.position);}
    public void OnEndDrag(PointerEventData e){end?.Invoke(e.position);}
}
}
