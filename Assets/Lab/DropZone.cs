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
    public static DropZone At(Camera cam, Vector2 screen){
        Physics.SyncTransforms();
        var ray=cam.ScreenPointToRay(screen);
        return Physics.Raycast(ray,out RaycastHit hit,4)?hit.collider.GetComponent<DropZone>():null;
    }
}
}
