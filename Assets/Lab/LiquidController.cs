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
        mat.SetFloat("_Studio",1);

    }
    public void Display(float fill,float cloud,float clock,bool pouring,bool water){
        body.gameObject.SetActive(fill>.005f);
        if(fill<=.005f)return;
        mat.SetVector("_FillAxis",body.up);
        mat.SetVector("_WobbleAxis1",body.right);
        mat.SetVector("_WobbleAxis2",body.forward);
        Color color=lime?Color.Lerp(new Color(.35f,.90f,.89f,.14f),new Color(1,1,.99f,.98f),cloud):
            (water?new Color(.34f,.73f,.99f,.56f):new Color(1,.74f,.26f,.48f));
        mat.SetColor("_BaseColor",color);
        var top=Color.Lerp(color,Color.white,lime?.36f:.21f); top.a=lime?.30f+.66f*cloud:.53f;
        mat.SetColor("_TopColor",top);
        mat.SetFloat("_FillAmount",(.002f+(lime?.0415f:.038f)*fill)*body.lossyScale.y);
        mat.SetFloat("_WobbleX",Mathf.Sin(15*clock)*(pouring?.055f:.004f));
        mat.SetFloat("_WobbleZ",Mathf.Cos(13*clock)*(pouring?.04f:.003f));
    }
}
}
