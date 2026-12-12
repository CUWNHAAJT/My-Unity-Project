using UnityEngine;
namespace Lab26110 {
public sealed class LiquidController {
    readonly Transform body;
    readonly Material mat;
    readonly bool lime;
    public LiquidController(LabGeometry geo,Transform vessel,Shader shader,Mesh volume,bool cup){
        mat=geo.Liquid(shader);lime=cup;
        body=geo.Shape(vessel,"LiquidPivot",volume,mat,Vector3.zero);
        // Bubbles, the powder packet and the submerged hose render after the liquid.
        mat.SetFloat("_DepthWrite",0);
        mat.SetVector("_FillAxis",Vector3.up);
        mat.SetVector("_WobbleAxis1",Vector3.right);mat.SetVector("_WobbleAxis2",Vector3.forward);
    }
    public void Display(float fill,float cloud,float clock,bool pouring,bool water){
        body.gameObject.SetActive(fill>.005f);
        Color color=lime?Color.Lerp(new Color(.40f,.91f,.95f,.20f),new Color(1,1,.99f,.94f),cloud):
            (water?new Color(.34f,.73f,.99f,.56f):new Color(1,.72f,.28f,.60f));
        mat.SetColor("_BaseColor",color);
        var top=Color.Lerp(color,Color.white,lime?.52f:.27f); top.a=lime?.53f+.46f*cloud:.82f;
        mat.SetColor("_TopColor",top);
        mat.SetFloat("_FillAmount",(.002f+(lime?.0415f:.038f)*fill)*body.lossyScale.y);
        mat.SetFloat("_WobbleX",Mathf.Sin(15*clock)*(pouring?.055f:.004f));
        mat.SetFloat("_WobbleZ",Mathf.Cos(13*clock)*(pouring?.04f:.003f));
    }
}
}
