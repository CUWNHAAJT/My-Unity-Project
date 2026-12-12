using UnityEngine;
namespace Lab26110 {
public sealed class Apparatus : MonoBehaviour {
    [Tooltip("Vị trí gốc tính bằng mét so với tâm thẻ")]
    public Vector3 offset;
    [Tooltip("Màu thủy tinh ở cạnh")]
    public Color edge=new Color(.84f,.97f,1,.78f);
}
}
