using System.Collections;
using UnityEngine;

public class LabLiquidController : MonoBehaviour
{
    public enum TrucBinh { TrucX_Do, TrucY_XanhLa, TrucZ_XanhDuong }

    [Header("Đối tượng nước")]
    public Renderer liquidRenderer;      // Kéo object Water vào đây
    public Transform flaskTransform;     // Kéo Binh_Tam_Giac vào đây
    public TrucBinh huongMiengBinh = TrucBinh.TrucX_Do; // Hướng từ đáy lên miệng bình

    [Header("Mức nước (Đo trên Mat_Liquid)")]
    public float minFill = -0.005f;
    public float maxFill = 0.08f;
    public float fillDuration = 2.2f;

    [Header("Thông số sóng sánh khi nghiêng")]
    public float maxWobble = 0.35f;
    public float wobbleSpeed = 6.0f;
    public float recoverySpeed = 2.5f;

    [Header("Màu 3 dung dịch")]
    public Color colorH2O = new Color(0.25f, 0.75f, 1.0f, 0.65f);
    public Color colorHCl = new Color(0.65f, 0.98f, 0.75f, 0.68f);
    public Color colorCH3COOH = new Color(0.90f, 0.94f, 1.0f, 0.72f);

    private Material liquidMat;
    private float currentFill;
    private Coroutine pourCoroutine;

    private Vector3 lastPos;
    private Vector3 lastRot;
    private float wobbleAmountX;
    private float wobbleAmountZ;
    private float wobbleAmountToAddX;
    private float wobbleAmountToAddZ;
    private float timeCounter;

    void Start()
    {
        if (flaskTransform == null) flaskTransform = transform;

        if (liquidRenderer != null)
        {
            liquidMat = liquidRenderer.material;
            currentFill = minFill;
            UpdateShaderAxes();
            liquidMat.SetFloat("_FillAmount", currentFill);
        }

        lastPos = flaskTransform.position;
        lastRot = flaskTransform.rotation.eulerAngles;
    }

    void Update()
    {
        if (liquidMat == null || flaskTransform == null) return;

        UpdateShaderAxes();
        timeCounter += Time.deltaTime;

        wobbleAmountToAddX = Mathf.Lerp(wobbleAmountToAddX, 0, Time.deltaTime * recoverySpeed);
        wobbleAmountToAddZ = Mathf.Lerp(wobbleAmountToAddZ, 0, Time.deltaTime * recoverySpeed);

        float pulse = 2f * Mathf.PI * wobbleSpeed;
        wobbleAmountX = wobbleAmountToAddX * Mathf.Sin(pulse * timeCounter);
        wobbleAmountZ = wobbleAmountToAddZ * Mathf.Sin(pulse * timeCounter);

        liquidMat.SetFloat("_WobbleX", wobbleAmountX);
        liquidMat.SetFloat("_WobbleZ", wobbleAmountZ);

        Vector3 velocity = (lastPos - flaskTransform.position) / Mathf.Max(Time.deltaTime, 0.0001f);
        Vector3 angularVelocity = flaskTransform.rotation.eulerAngles - lastRot;

        if (angularVelocity.x > 180f) angularVelocity.x -= 360f;
        if (angularVelocity.x < -180f) angularVelocity.x += 360f;
        if (angularVelocity.y > 180f) angularVelocity.y -= 360f;
        if (angularVelocity.y < -180f) angularVelocity.y += 360f;
        if (angularVelocity.z > 180f) angularVelocity.z -= 360f;
        if (angularVelocity.z < -180f) angularVelocity.z += 360f;

        float rotDelta = (angularVelocity.x + angularVelocity.y + angularVelocity.z) * 0.015f;
        wobbleAmountToAddX += Mathf.Clamp((velocity.x + velocity.y + rotDelta) * maxWobble, -maxWobble, maxWobble);
        wobbleAmountToAddZ += Mathf.Clamp((velocity.z + rotDelta) * maxWobble, -maxWobble, maxWobble);

        lastPos = flaskTransform.position;
        lastRot = flaskTransform.rotation.eulerAngles;
    }

    private void UpdateShaderAxes()
    {
        Vector3 fillAxis, wobble1, wobble2;

        if (huongMiengBinh == TrucBinh.TrucX_Do)
        {
            fillAxis = flaskTransform.right;
            wobble1 = flaskTransform.up;
            wobble2 = flaskTransform.forward;
        }
        else if (huongMiengBinh == TrucBinh.TrucY_XanhLa)
        {
            fillAxis = flaskTransform.up;
            wobble1 = flaskTransform.right;
            wobble2 = flaskTransform.forward;
        }
        else
        {
            fillAxis = flaskTransform.forward;
            wobble1 = flaskTransform.right;
            wobble2 = flaskTransform.up;
        }

        liquidMat.SetVector("_FillAxis", fillAxis);
        liquidMat.SetVector("_WobbleAxis1", wobble1);
        liquidMat.SetVector("_WobbleAxis2", wobble2);
    }

    public void PourH2O() { StartPouring(colorH2O); }
    public void PourHCl() { StartPouring(colorHCl); }
    public void PourCH3COOH() { StartPouring(colorCH3COOH); }

    private void StartPouring(Color bodyColor)
    {
        if (liquidMat == null) return;

        liquidMat.SetColor("_BaseColor", bodyColor);
        Color topColor = Color.Lerp(bodyColor, Color.white, 0.35f);
        topColor.a = Mathf.Clamp01(bodyColor.a + 0.15f);
        liquidMat.SetColor("_TopColor", topColor);

        if (pourCoroutine != null) StopCoroutine(pourCoroutine);
        pourCoroutine = StartCoroutine(FillRoutine());
    }

    private IEnumerator FillRoutine()
    {
        float elapsed = 0f;
        wobbleAmountToAddX += maxWobble * 0.5f;

        while (elapsed < fillDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fillDuration);
            float smoothT = Mathf.Pow(t, 1.3f);

            currentFill = Mathf.Lerp(minFill, maxFill, smoothT);
            liquidMat.SetFloat("_FillAmount", currentFill);

            yield return null;
        }

        currentFill = maxFill;
        liquidMat.SetFloat("_FillAmount", currentFill);
    }
}