#if UNITY_STANDALONE_WIN || UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace Lab26110 {
public sealed class LabPlayback : MonoBehaviour {
    LabManager m;string path;int count;
    public void Init(LabManager manager){
        m=manager;path=Path.GetFullPath(Path.Combine(Application.dataPath,"..","QA"));
        Directory.CreateDirectory(path);m.TestFolder=path;
        var passFile=Path.Combine(path,"pass.txt");
        if(File.Exists(passFile) && File.ReadAllText(passFile).EndsWith(" player assertions passed")) File.Delete(passFile);
        Application.runInBackground=true;StartCoroutine(Test());
    }
    void Assert(bool ok,string check){
        if(!ok){Debug.LogError("FAILED "+check);Application.Quit(2);throw new Exception(check);}
        count++;Debug.Log("PASS "+check);
    }
    IEnumerator Shot(string name){
        yield return null;Canvas.ForceUpdateCanvases();yield return null;yield return new WaitForEndOfFrame();
        var img=ScreenCapture.CaptureScreenshotAsTexture();
        // Hidden Windows swap chains can be black. Capture the same canvas through a temporary
        // render target as well, so automated visual checks do not depend on window visibility.
        if(img.GetPixel(img.width/2,img.height/2).maxColorComponent<.01f && m.Page!=ScreenId.Lab ||
           img.GetPixel(15,15).maxColorComponent<.01f && img.GetPixel(150,120).maxColorComponent<.01f){
            var canvas=m.Ui.GetComponent<Canvas>();var cam=m.View;
            var rt=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
            var old=RenderTexture.active;
            try {
                canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;canvas.planeDistance=.015f;
                cam.targetTexture=rt; Canvas.ForceUpdateCanvases();cam.Render();
                RenderTexture.active=rt;img.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);img.Apply();
            } finally{
                cam.targetTexture=null;canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.worldCamera=null;
                RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);Canvas.ForceUpdateCanvases();
            }
        }
        File.WriteAllBytes(Path.Combine(path,name+".png"),img.EncodeToPNG());Destroy(img);
        foreach(var t in m.Ui.GetComponentsInChildren<Text>()){
            if(t.text.Length>0&&t.cachedTextGenerator.characterCountVisible<t.text.Length-3)
                Debug.LogWarning("Inspect text "+name+" : "+t.text+" "+t.cachedTextGenerator.characterCountVisible);
        }
    }
    Vector2 Center(string control){
        foreach(var r in m.Ui.GetComponentsInChildren<RectTransform>()){
            if(r.name==control)return RectTransformUtility.WorldToScreenPoint(null,r.TransformPoint(r.rect.center));
        }
        throw new Exception("Unknown control "+control);
    }
    PointerEventData Data(Vector2 pt)=>new PointerEventData(EventSystem.current){position=pt,button=PointerEventData.InputButton.Left};
    GameObject Ray(Vector2 p){
        Canvas.ForceUpdateCanvases();
        var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(Data(p),hits);
        if(hits.Count==0)foreach(var g in m.Ui.GetComponentsInChildren<Graphic>())if(g.raycastTarget)
            Debug.Log("No hit "+g.name+" depth "+g.depth+" cull "+g.canvasRenderer.cull+" inside "+RectTransformUtility.RectangleContainsScreenPoint(g.rectTransform,p)+" anchor "+g.rectTransform.position);
        Assert(hits.Count>0,"UI ray "+p);
        return hits[0].gameObject;
    }
    void Tap(string control){
        var p=Center(control);var hit=Ray(p);
        Assert(hit.name==control,"button "+control+" got "+hit.name);
        ExecuteEvents.ExecuteHierarchy(hit,Data(p),ExecuteEvents.pointerClickHandler);
    }
    Vector2 Point(ZoneType zone){
        var t=zone==ZoneType.Cup?m.Bench.Right:zone==ZoneType.FlaskMouth?m.Bench.Mouth:m.Bench.Left;
        return m.View.WorldToScreenPoint(t.TransformPoint(Vector3.up*(zone==ZoneType.FlaskMouth?0:.022f)));
    }
    void Apply(ZoneType z){
        var pt=Point(z);var hit=Ray(pt);
        Assert(hit.name=="Chạm dụng cụ","touch layer "+z);
        Assert(DropZone.At(m.View,pt)?.zone==z,"3D ray "+z);
        ExecuteEvents.ExecuteHierarchy(hit,Data(pt),ExecuteEvents.pointerClickHandler);
    }
    void Drag(ToolType tool,ZoneType zone){
        var start=Center("Tool "+tool);var g=Ray(start);
        var data=Data(start);data.dragging=true;
        ExecuteEvents.Execute(g,data,ExecuteEvents.beginDragHandler);
        data.position=Point(zone);
        ExecuteEvents.Execute(g,data,ExecuteEvents.dragHandler);
        ExecuteEvents.Execute(g,data,ExecuteEvents.endDragHandler);
    }
    // Clicks may arrive at the end of a frame, after the old canvas was drawn.
    // Wait for the new controls to have a render depth before asking the raycaster to hit them.
    IEnumerator Ready(){
        yield return null;
        for(int i=0;i<120;i++){
            yield return new WaitForEndOfFrame();
            bool rendered=true;
            foreach(var g in m.Ui.GetComponentsInChildren<Graphic>())
                if(g.raycastTarget && g.depth<0){rendered=false;break;}
            if(rendered)yield break;
            yield return null;
        }
        Assert(false,"canvas ready on "+m.Page);
    }
    IEnumerator Test(){
        yield return new WaitForSeconds(.8f);
        yield return Shot("01-library");Tap("Bắt đầu bài học");
        yield return Shot("02-lesson");Tap("Xem dụng cụ");
        yield return Shot("03-equipment");Tap("Chọn chế độ");
        yield return Shot("04-mode");Tap("Camera AR");yield return Shot("04-marker");
        Tap("Bàn 3D");yield return Ready();Tap("Mở bàn 3D");
        yield return Shot("05-empty");
        Tap("Tool Vinegar");yield return Ready(); Apply(ZoneType.Flask);
        yield return new WaitForSeconds(1.0f);yield return Shot("06-pour");
        yield return new WaitForSeconds(1.6f);Assert(m.Run.Step==LabStep.AddLimewater,"pour complete");
        yield return Ready();Drag(ToolType.Limewater,ZoneType.Cup);yield return new WaitForSeconds(2.5f);yield return Ready();
        Assert(m.Run.Check==0,"drag checkpoint");Tap("Check 0");yield return Shot("07-check");
        Tap("Check 1");yield return Ready();Tap("Tool Soda");yield return Ready(); Apply(ZoneType.Flask);
        yield return new WaitForSeconds(.85f);yield return Shot("08-tube");
        m.OnTrack(false);float t=m.Run.Seconds;yield return Shot("09-lost");Assert(m.Run.Seconds==t,"frozen");
        m.OnTrack(true);yield return Ready();Tap("Tool Tube");yield return Ready();Apply(ZoneType.FlaskMouth);
        yield return new WaitForSeconds(.9f);yield return Ready();Assert(m.Run.Check==1,"tube attached");Tap("Check 0");
        yield return new WaitForSeconds(3.7f);yield return Shot("10-observe");
        int bubbling=0;
        foreach(var ps in m.Bench.Root.GetComponentsInChildren<ParticleSystem>())if(ps.particleCount>0)bubbling++;
        Assert(bubbling>=2,"gas bubbles in flask and beaker");
        yield return new WaitForSeconds(2.8f);yield return Ready();Assert(m.Run.Check==2,"observation checkpoint");Tap("Check 2");
        yield return Shot("11-results");Tap("Ôn tập 3 câu");yield return Ready();
        foreach(int i in new[]{1,0,2}){Tap("Quiz "+i);yield return Shot("12-quiz"+i);Tap(i==2?"Xem điểm":"Câu tiếp theo");yield return Ready();}
        Assert(m.Page==ScreenId.Score&&m.Score==3,"all quiz");yield return Shot("13-score");
        string csv=File.ReadAllText(m.Run.Log.PathName);
        Assert(csv.Contains(",complete,Result")&&csv.Contains("3/3")&&csv.Contains("lost")&&csv.Contains("False"),"CSV");
        Tap("Thử chế độ Tự làm");yield return Ready();Tap("Mở bàn 3D");yield return Shot("14-practice");
        Tap("Tool Vinegar");yield return Ready();Apply(ZoneType.Cup);yield return Shot("15-error");
        Assert(m.Run.Fault=="L1","invalid destination");Tap("Làm lại bước này");yield return Ready();
        Tap("book");yield return Shot("16-theory");Tap("close");yield return Ready();
        Assert(m.Run.Accepts&&m.Run.Errors==1,"retry");
        Tap("reset");yield return Ready();Tap("Làm lại");yield return Ready();
        Assert(m.Run.Errors==0&&m.Run.Step==LabStep.AddVinegar,"new trial");
        Tap("back");yield return Ready();Tap("Rời bàn");yield return Ready();
        Assert(m.Page==ScreenId.Mode&&m.Bench==null,"exit lab");
        Tap("home");yield return Ready();Assert(m.Page==ScreenId.Library,"home");
        File.WriteAllText(Path.Combine(path,"pass.txt"),count+" player assertions passed");
        Debug.Log("QA COMPLETE "+count); Application.Quit(0);
    }
}
}
#endif
