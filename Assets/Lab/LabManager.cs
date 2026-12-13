using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab26110
{
    public sealed class LabManager : MonoBehaviour
    {
        public StepContent content;
        public TargetStatusRelay relay;
        public Camera preview;
        public Shader liquid;
        public GameObject[] prefabs;
        public Texture2D targetImage;
        public LabBench Bench {get; private set;}
        public LabRun Run {get; private set;}
        public HUDController Ui {get; private set;}
        public StudioView Studio {get; private set;}
        public ScreenId Page {get; private set;}
        public Overlay Sheet {get; private set;}
        public LabMode Mode {get; private set;}
        public bool Ar {get; private set;}
        public int QuizIndex, Score, Chosen=-1;
        public string Feedback {get; private set;} = "";
        public string TestFolder {get;set;}
        public bool Testing {get; private set;}
        public bool HasStarted => Run != null && Run.Log != null;
        public bool Paused => Sheet!=Overlay.None || background || Page!=ScreenId.Lab;
        public Camera View => Ar && !UsesWebcam ? relay.engine.GetComponent<Camera>() : preview;
        bool background;
        int revision=-1;
        float toastUntil;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        DesktopScanner scanner;
        const bool UsesWebcam=true;
        public string ScanNote => scanner?.Note ?? "";
#else
        const bool UsesWebcam=false;
        public string ScanNote => relay.Note;
#endif

        void Start()
        {
            Application.targetFrameRate=60;
            Screen.sleepTimeout=SleepTimeout.NeverSleep;
            relay.Changed=OnTrack;
            Studio = new StudioView(preview);
            Ui = Instantiate(prefabs[3]).GetComponent<HUDController>();
            Ui.Init(this);
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
            Testing = Array.IndexOf(Environment.GetCommandLineArgs(),"-labTest")>=0;
            if (Testing) gameObject.AddComponent<LabPlayback>().Init(this);
#endif
            Begin();
        }

        public void Toast(string message)
        {
            Feedback=message;
            toastUntil=Time.unscaledTime+2.5f;
            Ui.Message(message);
        }

        public void Go(ScreenId to)
        {
            Page=to;
            Sheet=Overlay.None;
            Feedback="";
            Ui.Render();
        }

        public void Choose(LabMode mode)
        {
            if (mode==Mode && Page==ScreenId.Lab) { SetSheet(Overlay.None); return; }
            Mode=mode;
            Begin();
        }

        public void Begin()
        {
            if (Run != null && Run.Step!=LabStep.Result) Run.Log?.Write(Run,"restart");
            if (Ar) CloseCamera();
            Bench?.Dispose();
            Page=ScreenId.Lab;
            Sheet=Overlay.None;
            Feedback="";
            Run=new LabRun(content,Mode,Ar);
            Bench=new LabBench(Ar && !UsesWebcam ? relay.marker.transform : null,liquid,prefabs);
            Studio.Reset(true);
            Bench.Root.gameObject.SetActive(!Ar);
            revision=-1;
            if (Ar) OpenCamera();
            else Studio.ShowRoom();
            Refresh();
        }

        public void Device(bool ar)
        {
            if (Ar==ar) return;
            if (Ar) CloseCamera();
            Ar=ar;
            Sheet=Overlay.None;
            Feedback="";
            Run.SetSpace(ar);
            Bench.Root.SetParent(Ar && !UsesWebcam ? relay.marker.transform : null,false);
            Bench.Root.localPosition=Vector3.zero;
            Bench.Root.localRotation=Quaternion.identity;
            Bench.Root.localScale=Vector3.one;
            Bench.Root.gameObject.SetActive(!Ar);
            if (Ar) OpenCamera();
            else Studio.ShowRoom();
            revision=-1;
            Refresh();
        }

        void OpenCamera()
        {
            if (Testing) return;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            scanner = new DesktopScanner(Studio,preview,Bench.Root,targetImage,OnTrack);
            scanner.Open();
#else
            relay.Open();
            preview.gameObject.SetActive(!relay.engine.isActiveAndEnabled);
#endif
        }

        void CloseCamera()
        {
            if (Testing) return;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            scanner?.Close();
            scanner=null;
#else
            relay.Close();
#endif
        }

        public void RetryCamera()
        {
            CloseCamera();
            OnTrack(false);
            OpenCamera();
        }

        public void OnTrack(bool found)
        {
            if (Run==null || Bench==null || !Ar || Run.Step==LabStep.Result) return;
            if (Run.Tracked==found) return;
            Run.Track(found);
            Bench.Root.gameObject.SetActive(found);
            Refresh();
        }

        public void SetSheet(Overlay next)
        {
            Sheet=next;
            Feedback="";
            Ui.Render();
        }

        public void Select(ToolType tool, bool drag=false)
        {
            if (Paused || !Run.Accepts) return;
            if (!HasStarted) Run.BeginLog(TestFolder);
            Run.Select(tool);
            if (drag) revision=Run.Revision;
            else Refresh();
        }

        public void GuidedAction()
        {
            if (Paused || !Run.Guided || !Run.Accepts) return;
            var target=Run.Expected==ToolType.Tube?ZoneType.FlaskMouth:
                Run.Expected==ToolType.Limewater?ZoneType.Cup:ZoneType.Flask;
            Select(Run.Expected,true);
            Run.Apply(target);
            Feedback="";
            Refresh();
        }

        public void Hit(Vector2 position)
        {
            if (Paused || !Run.Accepts || Studio.Pinching) return;
            DropZone zone = DropZone.At(View,position);
            if (!zone)
            {
                if (Run.Selected!=ToolType.None) {
                    Run.Miss("outside");
                    Toast("Chạm vào bình hoặc cốc");
                }
                return;
            }
            if (Run.Selected==ToolType.None)
            {
                if (!Run.Guided) { Toast("Chọn một dụng cụ"); return; }
                Select(Run.Expected,true);
            }
            int errors=Run.Errors;
            Run.Apply(zone.zone);
            Feedback="";
            Refresh();
            if (Run.Guided && Run.Errors>errors)
                Toast(Run.Expected==ToolType.Tube ? "Gắn ống ở miệng bình" : "Chạm vào vòng sáng");
        }

        public void Reply(int index)
        {
            if (Paused) return;
            Run.Answer(index);
            Refresh();
        }

        public void Again() { Run.Retry(); Refresh(); }
        public void Proceed() { Run.Continue(); Refresh(); }

        public void Quiz()
        {
            QuizIndex=0;
            Score=0;
            Chosen=-1;
            Go(ScreenId.Quiz);
        }

        public void Pick(int n)
        {
            if (Chosen>=0 || Page!=ScreenId.Quiz) return;
            Chosen=n;
            bool ok=content.quiz[QuizIndex].correct==n;
            if (ok) Score++;
            Run.Log?.Write(Run,"quiz",(QuizIndex+1)+"_"+(n+1)+"_"+ok);
            Ui.Render();
        }

        public void NextQuestion()
        {
            if (Chosen<0) return;
            if (++QuizIndex>=content.quiz.Length)
            {
                Run.Log?.Write(Run,"score",Score+"/"+content.quiz.Length);
                Go(ScreenId.Score);
            }
            else { Chosen=-1; Ui.Render(); }
        }

        void Update()
        {
            if (!Ui) return;
            if (Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame) Back();
            if (Feedback.Length>0 && Time.unscaledTime>=toastUntil)
            {
                Feedback="";
                Ui.Message("");
            }
            if (Ui.Reflow()) { Studio.Frame(); Ui.Render(); }
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if (Ar && !background) scanner?.Tick();
#else
            if (Ar && Page==ScreenId.Lab && !Testing && preview.gameObject.activeSelf==relay.engine.isActiveAndEnabled)
                preview.gameObject.SetActive(!relay.engine.isActiveAndEnabled);
#endif
            if (!Ar) Studio.Tick(!Paused && Run.Check<0 && Run.Fault.Length==0);
            if (Page!=ScreenId.Lab) return;
            if (!Paused && HasStarted) Run.Tick(Time.unscaledDeltaTime);
            Refresh();
        }

        void LateUpdate()
        {
            if (Bench==null || Run==null) return;
            if (Run.Tracked) Bench.Draw(Run,Paused);
            Ui.Sync();
        }

        void Refresh()
        {
            if (Run.Step==LabStep.Result && Page==ScreenId.Lab)
            {
                if (Ar)
                {
                    CloseCamera();
                    Bench.Root.SetParent(null,false);
                    Bench.Root.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
                    Bench.Root.localScale=Vector3.one;
                    Bench.Root.gameObject.SetActive(true);
                    Studio.ShowRoom();
                }
                Go(ScreenId.Results);
                return;
            }
            if (revision==Run.Revision) return;
            revision=Run.Revision;
            Ui.Render();
        }

        public void Back()
        {
            if (Sheet!=Overlay.None) { SetSheet(Overlay.None); return; }
            if (Page==ScreenId.Quiz || Page==ScreenId.Score) { Go(ScreenId.Results); return; }
            if (Page==ScreenId.Results) { Begin(); return; }
            if (Ar && !Run.Tracked) { Device(false); return; }
            SetSheet(Overlay.Leave);
        }

        void OnApplicationPause(bool paused)
        {
            background=paused;
            if (Run==null || Page!=ScreenId.Lab) return;
            Run.Log?.Write(Run,paused?"background":"resume");
            if (!Ar) return;
            if (paused) OnTrack(false);
            else if (!UsesWebcam && relay.Wanted && relay.marker.isActiveAndEnabled)
                OnTrack(relay.marker.TargetStatus.Status==Vuforia.Status.TRACKED);
        }

        void OnDestroy()
        {
            if (Ar) CloseCamera();
            Bench?.Dispose();
            Studio?.Dispose();
        }
    }
}
