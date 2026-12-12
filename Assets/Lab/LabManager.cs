using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace Lab26110 {
public sealed class LabManager : MonoBehaviour {
    public StepContent content;
    public TargetStatusRelay relay;
    public Camera preview;
    public Shader liquid;
    public GameObject[] prefabs;
    public Texture2D targetImage;
    public LabBench Bench {get; private set;}
    public LabRun Run {get; private set;}
    public HUDController Ui {get; private set;}
    public ScreenId Page {get;private set;}
    public Overlay Sheet {get;private set;}
    public LabMode Mode {get;private set;}
    public bool Ar {get; private set;}
    public int QuizIndex,Score,Chosen=-1;
    public string Feedback="";
    public Camera View=>Ar?relay.engine.GetComponent<Camera>():preview;
    public bool Paused=>Sheet!=Overlay.None||background||Page!=ScreenId.Lab;
    bool background;
    int revision=-1;
    float toastUntil;
    public void Toast(string message){Feedback=message;toastUntil=Time.unscaledTime+2.6f;Ui.Message(message);}
    void Start(){
        Application.targetFrameRate=60;
        UnityEngine.Screen.sleepTimeout=SleepTimeout.NeverSleep;
        Ar=Application.platform==RuntimePlatform.Android || Application.isEditor;
        relay.Changed=OnTrack;
        Ui=Instantiate(prefabs[3]).GetComponent<HUDController>();
        Ui.Init(this);
        Go(ScreenId.Library);
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-labTest")>=0)gameObject.AddComponent<LabPlayback>().Init(this);
#endif
    }
    public void Go(ScreenId to){
        if(Page==ScreenId.Lab && to!=ScreenId.Lab){
            if(Run.Step!=LabStep.Result)Run.Log?.Write(Run,"exit");
            if(Ar)relay.Close();
            if(Bench!=null){ Bench.Dispose();Bench=null; }
            preview.gameObject.SetActive(true);
        }
        Page=to; Sheet=Overlay.None;Feedback="";
        Ui.Render();
    }
    public void Choose(LabMode mode){Mode=mode;Ui.Render();}
    public void Device(bool ar){Ar=ar;Ui.Render();}
    public void Begin(){
        if(Bench!=null){
            Run.Log?.Write(Run,"restart");Bench.Dispose();
            if(Run.Ar)relay.Close();
        }
        Page=ScreenId.Lab;Sheet=Overlay.None;Feedback="";
        var log=new SessionLogger(Mode,Ar,TestFolder);
        Run=new LabRun(content,Mode,Ar,log);
        Bench=new LabBench(Ar?relay.marker.transform:null,liquid,prefabs);
        Bench.Root.gameObject.SetActive(!Ar);
        preview.gameObject.SetActive(!Ar);
        if(Ar)relay.Open();
        else FrameCamera();
        revision=-1;
        Refresh();
    }
    public string TestFolder{get;set;}
    void FrameCamera(){
        float aspect=Screen.width/(float)Screen.height;
        preview.orthographic=true;
        preview.orthographicSize=.112f/Mathf.Min(.68f,aspect);
        preview.transform.position=new Vector3(0,.193f,-.36f);
        preview.transform.LookAt(new Vector3(0,.047f,0));
    }
    public void OnTrack(bool found){
        if(Page!=ScreenId.Lab||Run==null)return;
        if(found!=Run.Tracked){
            Run.Track(found);
            Bench.Root.gameObject.SetActive(found);
            Refresh();
        }
    }
    public void SetSheet(Overlay next){Sheet=next;Ui.Render();}
    public void Select(ToolType tool,bool drag=false){
        if(Paused||!Run.Accepts)return;
        Run.Select(tool);
        if(!drag)Refresh();else revision=Run.Revision;
    }
    public void Hit(Vector2 position){
        if(Paused||!Run.Accepts)return;
        var z=DropZone.At(View,position);
        if(z==null){
            if(Run.Selected!=ToolType.None){Run.Miss("outside");Toast("Chạm đúng vào dụng cụ trên bàn.");}
            Refresh();return;
        }
        bool none=Run.Selected==ToolType.None;
        int count=Run.Errors;
        Run.Apply(z.zone);
        Refresh();
        if(none)Toast("Chọn một ô bên dưới trước.");
        else if(Run.Guided&&Run.Errors>count)Toast(Run.Expected==ToolType.Tube?"Chạm vào miệng bình bên trái.":"Chạm vào vùng viền xanh.");
    }
    public void Reply(int n){if(!Paused){Run.Answer(n);Refresh();}}
    public void Again(){Run.Retry();Refresh();}
    public void Proceed(){Run.Continue();Refresh();}
    public void Quiz(){QuizIndex=0;Score=0;Chosen=-1;Go(ScreenId.Quiz);}
    public void Pick(int n){
        if(Chosen>=0 || Page!=ScreenId.Quiz)return;
        Chosen=n; bool ok=content.quiz[QuizIndex].correct==n;
        if(ok)Score++;
        Run.Log?.Write(Run,"quiz",(QuizIndex+1)+"_"+(n+1)+"_"+ok);
        Ui.Render();
    }
    public void NextQuestion(){
        if(Chosen<0)return;
        if(++QuizIndex>=content.quiz.Length){
            Run.Log?.Write(Run,"score",Score+"/"+content.quiz.Length);
            Go(ScreenId.Score);
        }else{Chosen=-1;Ui.Render();}
    }
    void Update(){
        if(Ui==null)return;
        if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame)Back();
        if(Feedback!=""&&Time.unscaledTime>=toastUntil){Feedback="";Ui.Message("");}
        if(Ui.Reflow()){
            if(!Ar && Page==ScreenId.Lab)FrameCamera();
            Ui.Render();
        }
        if(Page!=ScreenId.Lab)return;
        if(!Paused)Run.Tick(Time.unscaledDeltaTime);
        Refresh();
    }
    void LateUpdate(){
        if(Page!=ScreenId.Lab||Bench==null)return;
        if(Run.Tracked)Bench.Draw(Run,Paused);
        Ui.Sync();
    }
    void Refresh(){
        if(Run.Step==LabStep.Result){Go(ScreenId.Results);return;}
        if(revision!=Run.Revision){revision=Run.Revision; Ui.Render();}
    }
    public void Back(){
        if(Sheet!=Overlay.None){SetSheet(Overlay.None);return;}
        switch(Page){
            case ScreenId.Lab:SetSheet(Overlay.Leave);break;
            case ScreenId.Library:Application.Quit();break;
            case ScreenId.Mode:Go(ScreenId.Equipment);break;
            case ScreenId.Equipment:Go(ScreenId.Lesson);break;
            case ScreenId.Quiz:Go(ScreenId.Results);break;
            default:Go(ScreenId.Library);break;
        }
    }
    void OnApplicationPause(bool pause){
        background=pause;
        if(Run!=null&&Page==ScreenId.Lab){
            Run.Log?.Write(Run,pause?"background":"resume");
            if(Ar && pause)OnTrack(false);
            if(Ar&&!pause&&relay.Wanted&&relay.marker.isActiveAndEnabled)OnTrack(relay.marker.TargetStatus.Status==Vuforia.Status.TRACKED);
        }
    }
    void OnDestroy(){if(Bench!=null)Bench.Dispose();}
}
}
