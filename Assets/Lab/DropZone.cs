using UnityEngine;
namespace Lab26110 {
public sealed class DropZone : MonoBehaviour {
    public ZoneType zone;
    public static DropZone Create(Transform root, ZoneType type, Vector3 position,Vector3 size){
        var g=new GameObject(type.ToString());
        g.transform.SetParent(root,false);g.transform.localPosition=position;
        g.AddComponent<BoxCollider>().size=size;
        var z=g.AddComponent<DropZone>();z.zone=type;return z;
    }
    static readonly RaycastHit[] hits=new RaycastHit[16];
    public static DropZone At(Camera cam, Vector2 screen){
        Physics.SyncTransforms();
        var ray=cam.ScreenPointToRay(screen);
        var count=Physics.RaycastNonAlloc(ray,hits,5);
        float best=5;
        DropZone result=null;
        for(int i=0;i<count;i++){
            if(hits[i].distance>=best || !hits[i].collider.TryGetComponent<DropZone>(out var z))continue;
            best=hits[i].distance;result=z;
        }
        return result;
    }
}
}
