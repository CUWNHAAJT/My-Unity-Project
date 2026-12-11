using UnityEngine;
using UnityEngine.InputSystem;

public class MouseControlFlask : MonoBehaviour
{
    public float rotateSpeed = 0.4f; // Tốc độ nghiêng
    private Quaternion startRotation;

    void Start()
    {
        // Lưu lại tư thế đứng thẳng ban đầu của bình
        startRotation = transform.localRotation;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        // GIỮ CHUỘT TRÁI + KÉO NGANG (trên cửa sổ Game): Nghiêng đổ bình sang trái/phải
        if (Mouse.current.leftButton.isPressed)
        {
            float mouseDeltaX = Mouse.current.delta.ReadValue().x;

            // Xoay nghiêng quanh trục hướng về phía camera (trục Z của màn hình)
            // Giúp bình luôn nghiêng sang trái/phải bất kể hướng gốc từ Blender
            transform.Rotate(Vector3.forward, -mouseDeltaX * rotateSpeed, Space.World);
        }

        // BẤM CHUỘT PHẢI: Trả bình về tư thế đứng thẳng ban đầu
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            transform.localRotation = startRotation;
        }
    }
}