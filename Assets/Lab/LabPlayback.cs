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
    Vector2 Tool(ToolType kind)=>m.View.WorldToScreenPoint(m.Bench.Props.Handle(kind));
    GameObject gesture;
    PointerEventData pointer;
    void Down(Vector2 pt){
        gesture=Ray(pt);pointer=Data(pt);
        Assert(gesture.name=="Chạm dụng cụ","touch surface "+pt);
        ExecuteEvents.Execute(gesture,pointer,ExecuteEvents.pointerDownHandler);
    }
    void Move(Vector2 pt){
        pointer.position=pt;pointer.dragging=true;
        ExecuteEvents.Execute(gesture,pointer,ExecuteEvents.dragHandler);
    }
    void Up(){
        ExecuteEvents.Execute(gesture,pointer,ExecuteEvents.pointerUpHandler);
    }
    void Touch(Vector2 pt){Down(pt);Up();}
    void Drag(ToolType tool,ZoneType zone){
        Down(Tool(tool));Move(Point(zone));Up();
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
    IEnumerator WaitForMotion(){
        float timeout=Time.realtimeSinceStartup+6;
        while(m.Run.HasMotion && Time.realtimeSinceStartup<timeout)yield return null;
        Assert(!m.Run.HasMotion,"complete tool motion");
        yield return new WaitForSeconds(.22f);
        yield return Ready();
    }
    IEnumerator TapTool(ToolType tool,ZoneType zone,string screenshot=null){
        Touch(Tool(tool));yield return Ready();
        Assert(m.Run.Selected==tool,"tap to select "+tool);
        if(screenshot!=null)yield return Shot(screenshot);
        Touch(Point(zone));
        // A tap anywhere on the flask automatically seats the tube at its mouth.
        var target=tool==ToolType.Tube?ZoneType.FlaskMouth:zone;
        Assert(m.Run.Motion==tool && m.Run.Target==target,"tap destination "+zone+" for "+tool);
        yield return WaitForMotion();
    }
    IEnumerator TapExperiment(){
        yield return TapTool(ToolType.Vinegar,ZoneType.Flask,m.Run.Guided?"16-guide-tap":null);
        yield return TapTool(ToolType.Limewater,ZoneType.Cup);
        yield return TapTool(ToolType.Soda,ZoneType.Flask);
        yield return TapTool(ToolType.Tube,ZoneType.Flask);
        Assert(m.Run.Step==LabStep.Observe && m.Run.Errors==0,"tap-only experiment");
        yield return new WaitForSeconds(8);
        yield return Ready();
    }
    IEnumerator Test(){
        yield return new WaitForSeconds(.8f);
        yield return Shot("01-bench");
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        var target=m.targetImage;
        var matcher=new CardMatcher(target);
        var pixels=target.GetPixels32();
        Assert(matcher.Find(pixels,target.width,target.height,false),"marker reference");
        var frame=new Color32[800*600];
        for(int yy=0;yy<215;yy++)for(int xx=0;xx<326;xx++){
            int k=(yy*target.height/215)*target.width+xx*target.width/326;
            frame[(130+yy)*800+80+xx+yy/12]=pixels[k];
        }
        Assert(matcher.Find(frame,800,600,false) && matcher.BL.x<.2f && matcher.TR.x>.46f,"scaled off-centre marker");
        Array.Fill(frame,new Color32(220,172,62,255));
        Assert(!matcher.Find(frame,800,600,false),"reject blank yellow");
#endif
        Assert(m.Run.Seconds==0 && m.Run.Log==null,"idle until first interaction");
        Tap("Âm thanh");yield return Ready();Assert(m.Sounds.Muted,"mute");
        Tap("Âm thanh");yield return Ready();Assert(!m.Sounds.Muted,"unmute");
        Tap("Phóng to");yield return new WaitForSeconds(.25f);
        Assert(m.Studio.Zoom>1,"zoom");
        Tap("Đặt lại góc nhìn");yield return Ready();
        Assert(m.Studio.Zoom==1,"zoom reset");
        Tap("Quét AR");yield return Shot("02-scan");
        Assert(m.Ar && !m.Run.Tracked && !m.Bench.Root.gameObject.activeSelf,"scan mode hides props");
        Tap("Bàn 3D");yield return new WaitForSeconds(.4f);yield return Ready();
        Assert(m.Run.Step==LabStep.AddVinegar && m.Run.Accepts,"3D ready");
        m.Go(ScreenId.Lesson);m.Quiz();Assert(m.Page==ScreenId.Lab,"no early lesson or quiz");
        Touch(Point(ZoneType.Flask));yield return Ready();
        Assert(!m.Run.HasMotion && m.Run.Selected==ToolType.None,"no auto-solve");
        var home=m.Bench.Right.localPosition;
        Down(Point(ZoneType.Cup));Move(Point(ZoneType.Cup)+new Vector2(-Screen.width*.024f,Screen.height*.012f));Up();yield return Ready();
        Assert(Vector3.Distance(home,m.Bench.Right.localPosition)>.001f,"move beaker");
        Down(Tool(ToolType.Vinegar));
        Move(Vector2.Lerp(Tool(ToolType.Vinegar),Point(ZoneType.FlaskMouth),.42f));
        yield return new WaitForSeconds(.19f);yield return Shot("02-grab");
        Assert(m.Bench.Props.Held==ToolType.Vinegar,"grip model");
        Move(Point(ZoneType.FlaskMouth));yield return new WaitForSeconds(1.14f);
        yield return Shot("03-pour");
        Assert(m.Run.Motion==ToolType.Vinegar && m.Run.Dispensed>.06f,"hold to pour");
        Up();yield return new WaitForSeconds(.32f);
        Assert(!m.Run.HasMotion && m.Run.Chem.Flask.vinegar>0 && m.Run.Chem.Flask.vinegar<30,"release pauses");
        Drag(ToolType.Vinegar,ZoneType.Flask);
        yield return new WaitForSeconds(2.45f);Assert(m.Run.Step==LabStep.AddLimewater,"resume and finish");
        yield return Shot("04-second");yield return Ready();
        Tap("Chế độ");yield return Ready();Tap("Tự làm");yield return Ready();
        Assert(!m.Run.Guided && m.Run.Chem.Flask.vinegar>=m.content.chem.vinegarDone,"hide guide mid-run");
        Tap("Chế độ");yield return Ready();Tap("Hướng dẫn");yield return Ready();
        Assert(m.Run.Guided && m.Run.Chem.Flask.vinegar>=m.content.chem.vinegarDone,"restore guide mid-run");
        Tap("Quét AR");yield return Ready();float t=m.Run.Seconds;
        yield return new WaitForSeconds(.2f);Assert(m.Run.Seconds==t,"lost pauses timer");
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        // Feed a known card through the same matcher, pose and rendering path as the webcam.
        int width=Screen.width,height=Screen.height;
        int cardW=Mathf.RoundToInt(Mathf.Min(width*.68f,height*.72f)),cardH=Mathf.RoundToInt(cardW*.62f);
        var desk=new Color32[width*height];
        Array.Fill(desk,new Color32(43,60,61,255));
        for(int y=0;y<cardH;y++)for(int x=0;x<cardW;x++)
            desk[((height-cardH)/2+y)*width+(width-cardW)/2+x]=pixels[(y*target.height/cardH)*target.width+x*target.width/cardW];
        var feed=new Texture2D(width,height,TextureFormat.RGBA32,false);feed.SetPixels32(desk);feed.Apply();
        var simulated=new DesktopScanner(m.Studio,m.preview,m.Bench.Root,m.targetImage,m.OnTrack);
        m.Studio.ShowCamera(feed,false);
        simulated.TrackFrame(desk,width,height,false,Time.realtimeSinceStartup);
#else
        m.OnTrack(true);
#endif
        yield return new WaitForSeconds(.4f);yield return Ready();yield return Shot("04-tracked");
        Assert(m.Bench.Root.gameObject.activeSelf,"acquired");
        foreach(var k in new[]{ToolType.Vinegar,ToolType.Limewater,ToolType.Soda,ToolType.Tube}){
            var pt=Tool(k);
            Assert(pt.x>0 && pt.x<Screen.width && pt.y>0 && pt.y<Screen.height && m.Bench.Props.Pick(m.View,pt)==k,"AR pick "+k);
        }
        Down(Tool(ToolType.Limewater));Move(Point(ZoneType.Cup));
        m.OnTrack(false);yield return Ready();
        Assert(m.Bench.Props.Held==ToolType.None && !m.Run.Tracked && m.Run.Chem.Cup.lime==0,"loss cancels grab");
        m.OnTrack(true);yield return new WaitForSeconds(.3f);yield return Ready();
        Drag(ToolType.Limewater,ZoneType.Cup);yield return new WaitForSeconds(1.02f);
        Assert(m.Run.Motion==ToolType.Limewater,"direct drag while tracked");
        m.OnTrack(false);t=m.Run.Progress;yield return new WaitForSeconds(.22f);
        Assert(t==m.Run.Progress,"lost marker freezes auto pour");
        Tap("Bàn 3D");yield return new WaitForSeconds(1.55f);yield return Ready();
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        Destroy(feed);
#endif
        Assert(m.Run.Chem.Flask.vinegar>=m.content.chem.vinegarDone && m.Run.Chem.Cup.lime>=m.content.chem.limeDone && m.Run.Step==LabStep.AddSoda && m.Run.Accepts,"continue without quiz");
        Touch(Tool(ToolType.Soda));yield return Ready();
        Assert(m.Run.Selected==ToolType.Soda,"tap alternative");
        Touch(Point(ZoneType.Flask));yield return new WaitForSeconds(1.1f);yield return Shot("05-tube");
        Assert(m.Run.Step==LabStep.ConnectTube,"packet added");
        Drag(ToolType.Tube,ZoneType.FlaskMouth);
        yield return new WaitForSeconds(1);Assert(m.Run.Step==LabStep.Observe && m.Run.Chem.Tube,"tube attached without quiz");
        yield return new WaitForSeconds(3.1f);yield return Shot("06-observe");
        int bubbling=0;
        foreach(var ps in m.Bench.Root.GetComponentsInChildren<ParticleSystem>())if(ps.particleCount>0)bubbling++;
        Assert(bubbling>=2,"gas bubbles in flask and beaker");
        yield return new WaitForSeconds(3);yield return Ready();
        Assert(m.Page==ScreenId.Results,"completion after observation");
        yield return Shot("07-results");Tap("Xem bài học");yield return Shot("08-lesson");
        Tap("Ôn tập");yield return Ready();
        Assert(m.Total==6 && m.Page==ScreenId.Quiz,"review bank at the end");
        for(int i=0;i<m.Total;i++){
            Tap("Quiz "+((m.Current.correct+(i==0?1:0))%3));
            if(i==0||i==4)yield return Shot("08-quiz"+i);
            yield return Ready();Tap(i==m.Total-1?"Xem kết quả":"Câu tiếp theo");yield return Ready();
        }
        Assert(m.Page==ScreenId.Score&&m.Score==5,"score mixed answers");yield return Shot("09-score");
        Tap("Xem câu 2");yield return Ready();Tap("Ôn câu sai");yield return Ready();
        Assert(m.Round.Length==1 && m.Round[0]==0,"retry only mistakes");
        Tap("Quiz "+m.Current.correct);yield return Ready();Tap("Xem kết quả");yield return Ready();
        Assert(m.Score==6 && m.Page==ScreenId.Score,"corrected review");
        string csv=File.ReadAllText(m.Run.Log.PathName);
        Assert(csv.Contains(",complete,Result")&&csv.Contains("6/6")&&csv.Contains("lost")&&csv.Contains("False"),"CSV");
        Tap("Khởi động lại");yield return Ready();Tap("Chế độ");yield return Shot("10-mode");Tap("Tự làm");yield return Shot("11-practice");
        yield return new WaitForSeconds(.45f);
        Drag(ToolType.Vinegar,ZoneType.Cup);
        yield return new WaitForSeconds(1.3f);
        yield return Shot("12-cross-pour");
        yield return WaitForMotion();
        Assert(m.Run.Chem.Cup.vinegar>29 && m.Run.Accepts,"vinegar in cup is allowed");
        Touch(Point(ZoneType.Cup));yield return Ready();
        Assert(m.Sheet==Overlay.Vessel && m.VesselCup,"open cup actions");
        float stop=m.Run.Seconds;
        yield return Shot("12-cup");
        Assert(m.Run.Seconds==stop,"vessel menu pauses run");
        Tap("Đổ bỏ");yield return Ready();
        Assert(m.Run.Chem.Cup.vinegar<1 && m.Run.Chem.Cup.vinegar>.8f,"cup film");
        Touch(Point(ZoneType.Cup));yield return Ready();Tap("Tráng");yield return Ready();
        Assert(m.Run.Chem.Cup.vinegar<.03f,"rinsed cup");
        Drag(ToolType.Tube,ZoneType.FlaskMouth);yield return WaitForMotion();
        Drag(ToolType.Soda,ZoneType.Flask);yield return Ready();
        Assert(m.Run.Chem.T.packets==0 && m.Feedback.Contains("Tháo nút"),"stopper hint");
        Touch(Point(ZoneType.Flask));yield return Ready();
        Assert(m.Sheet==Overlay.Vessel && !m.VesselCup,"tap sealed flask");
        yield return Shot("12-flask");
        Tap("Tháo nút");yield return Ready();
        Assert(!m.Run.Chem.Tube && m.Run.Accepts,"detach in place");
        Drag(ToolType.Limewater,ZoneType.Cup);yield return WaitForMotion();
        Drag(ToolType.Soda,ZoneType.Cup);yield return WaitForMotion();
        yield return new WaitForSeconds(1.7f);yield return Shot("12-precipitate");
        Assert(m.Run.Chem.Cup.Cloud(m.content.chem)>.9f && m.Run.Chem.T.co2Made<.1f,"precipitate from direct contact");
        Assert(m.Run.Accepts && m.Page==ScreenId.Lab,"practice waits for finish");
        Tap("Kết thúc");yield return Shot("13-summary");
        Assert(m.Page==ScreenId.Results && m.Run.Verdict=="Kết quả không hợp lệ" && m.Run.Findings.Count<=3,"interprets false positive");
        Tap("Xem bài học");yield return Shot("13-specific");
        Tap("Cơ bản");yield return Ready();
        Tap("Mở rộng");yield return Shot("13-more");
        Tap("Lượt vừa rồi");yield return Ready();
        Tap("Ôn tập");yield return Ready();
        Assert(m.Total==9 && m.Round.Length==9,"practice review size");
        for(int i=0;i<m.Total;i++){
            Tap("Quiz "+((m.Current.correct+(i==7?1:0))%3));
            if(i>=6)yield return Shot("13-review"+i);
            yield return Ready();
            Tap(i==m.Total-1?"Xem kết quả":"Câu tiếp theo");yield return Ready();
        }
        Assert(m.Page==ScreenId.Score && m.Score==8,"practice first score");
        Tap("Xem câu 8");yield return Shot("13-score");
        Tap("Ôn câu sai");yield return Ready();
        Assert(m.Round.Length==1 && m.Round[0]==7,"retry practice only mistake");
        Tap("Quiz "+m.Current.correct);yield return Ready();
        Tap("Xem kết quả");yield return Ready();
        Assert(m.Score==9,"practice corrected score");
        csv=File.ReadAllText(m.Run.Log.PathName);
        foreach(string evt in new[]{"pour","packet","tube_on","tube_off","empty","rinse","finish","complete"})
            Assert(csv.Contains(","+evt+","),"practice event "+evt);
        Assert(csv.Contains("9/9") && csv.Contains("FALSE_POSITIVE"),"practice CSV result");
        Tap("Khởi động lại");yield return new WaitForSeconds(.45f);yield return Ready();
        yield return TapTool(ToolType.Water,ZoneType.Flask,"13-water-tap");
        Drag(ToolType.Soda,ZoneType.Flask);yield return WaitForMotion();
        yield return new WaitForSeconds(1.8f);
        Assert(m.Run.Chem.Flask.soda>17 && m.Run.Chem.T.co2Made==0,"water first control");
        Drag(ToolType.Vinegar,ZoneType.Flask);yield return WaitForMotion();
        Assert(m.Run.Chem.Flask.water>29 && m.Run.Chem.T.co2Made>0,"recover by adding vinegar");
        yield return Shot("13-dilute");
        Tap("Kết thúc");yield return Shot("13-dilute-summary");
        Tap("Xem bài học");yield return Shot("13-dilute-lesson");
        Tap("Đóng");yield return Ready();
        Tap("Khởi động lại");yield return Ready();
        Tap("Làm lại");yield return Ready();Tap("Bắt đầu lại");yield return Ready();
        Assert(m.Run.Errors==0&&m.Run.Step==LabStep.AddVinegar,"new trial");
        yield return new WaitForSeconds(.45f);
        yield return TapExperiment();
        Assert(m.Page==ScreenId.Lab && m.Run.Accepts,"successful practice waits for user");
        Tap("Kết thúc");yield return Shot("13-success");
        Assert(m.Run.Verdict=="Nhận biết được CO₂" && m.Run.Findings.Count==0,"successful practice");
        Tap("Xem bài học");yield return Shot("13-success-lesson");
        Tap("Đóng");yield return Ready();Tap("Khởi động lại");yield return Ready();
        Tap("Chế độ");yield return Ready();Tap("Hướng dẫn");yield return Ready();
        Tap("Lịch sử");yield return Shot("14-history");Tap("Đóng");yield return Ready();
        Assert(m.Sheet==Overlay.None,"return to lab");
        m.Studio.BeginDrag(new Vector2(220,270));m.Studio.Drag(new Vector2(360,210));m.Studio.EndDrag();
        yield return new WaitForSeconds(.5f);yield return Shot("15-orbit");
        Assert(Mathf.Abs(m.View.transform.position.x)>.08f,"orbit");
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        // A clean Guided-AR session for the TeachingKit CSV importer. Use the
        // known marker frame, so this test does not require webcam permissions.
        Tap("Quét AR");yield return Ready();
        var card=new Texture2D(width,height,TextureFormat.RGBA32,false);card.SetPixels32(desk);card.Apply();
        var scene=new DesktopScanner(m.Studio,m.preview,m.Bench.Root,m.targetImage,m.OnTrack);
        m.Studio.ShowCamera(card,false);
        scene.TrackFrame(desk,width,height,false,Time.realtimeSinceStartup);
        yield return new WaitForSeconds(.45f);yield return Ready();
        Assert(m.Run.Tracked && m.Run.Ar && m.Run.Guided && !m.HasStarted,"fresh AR trial");
        yield return TapExperiment();
        Assert(m.Page==ScreenId.Results && m.Run.Chem.T.peakGasCloud>=.6f,"guided AR completion");
        Tap("Ôn tập");yield return Ready();
        for(int i=0;i<6;i++){
            Tap("Quiz "+m.Current.correct);yield return Ready();
            Tap(i==5?"Xem kết quả":"Câu tiếp theo");yield return Ready();
        }
        csv=File.ReadAllText(m.Run.Log.PathName);
        // "mode" is also a column heading. Inspect event rows only.
        string records=csv.Substring(csv.IndexOf('\n')+1);
        Assert(m.Score==6 && records.Contains(",Guided-AR,complete,Result") && records.Contains("6/6")
            && !records.Contains(",mode,") && !records.Contains(",space,")
            && !records.Contains(",Practice-") && !records.Contains(",Guided-3D,"),"unmixed teaching CSV");
        Destroy(card);
#endif
        File.WriteAllText(Path.Combine(path,"pass.txt"),count+" player assertions passed");
        Debug.Log("QA COMPLETE "+count); Application.Quit(0);
    }
}
}
#endif
