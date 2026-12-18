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
        public BenchAudio Sounds {get; private set;}
        public ScreenId Page {get; private set;}
        public Overlay Sheet {get; private set;}
        public bool VesselCup {get; private set;}
        public LabMode Mode {get; private set;}
        public bool Ar {get; private set;}
        public int QuizIndex, Score, Chosen=-1;
        public string Feedback {get; private set;} = "";
        public string TestFolder {get;set;}
        public bool Testing {get; private set;}
        public bool HasStarted => Run != null && Run.Log != null;
        public bool Paused => Sheet!=Overlay.None || background || Page!=ScreenId.Lab;
        public Camera View => Ar && Page==ScreenId.Lab && !UsesWebcam ? relay.engine.GetComponent<Camera>() : preview;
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
            Sounds=new BenchAudio(gameObject,Testing);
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
            if(to!=ScreenId.Lab && Run.Step!=LabStep.Result)return;
            if(to==ScreenId.Lesson)Ui.ResetLesson();
            Page=to;
            Sheet=Overlay.None;
            Feedback="";
            Ui.Render();
        }

        public void Choose(LabMode mode)
        {
            if (mode==Mode && Page==ScreenId.Lab) { SetSheet(Overlay.None); return; }
            Mode=mode;
            if(Page==ScreenId.Lab && Run.CanChangeMode){
                Bench.Props.Release();
                Run.ChangeMode(mode);
                Sheet=Overlay.None;
                Refresh();
            }else Begin();
            if(mode==LabMode.Practice && Run.Tracked)
                Toast("Chạm bình hoặc cốc để đổ bỏ, tráng hay tháo nút");
        }

        public void Begin()
        {
            Ui.CancelInput();
            Answers=Round=null;Score=0;Chosen=-1;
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
            if (Ar==ar || Page!=ScreenId.Lab) return;
            Ui.CancelInput();
            if (Ar) CloseCamera();
            Ar=ar;
            Sheet=Overlay.None;
            Feedback="";
            Bench.Props.Release();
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
            Bench.FitCard();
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
            if(!found){
                Ui.CancelInput();
                Bench.Props.Release();
                if(Sheet==Overlay.Vessel)Sheet=Overlay.None;
            }
            Run.Track(found);
            Bench.Root.gameObject.SetActive(found);
            Refresh();
        }

        public void SetSheet(Overlay next)
        {
            if(next!=Overlay.None)Ui.CancelInput();
            Sheet=next;
            Feedback="";
            Ui.Render();
        }

        public void Apply(ZoneType target)
        {
            if(Paused || !Run.Accepts || Run.Selected==ToolType.None)return;
            int errors=Run.Errors;
            ToolType tool=Run.Selected;
            bool allowed=Run.MayUse(tool);
            ToolType expected=Run.Expected;
            bool closed=Run.Chem.Tube && target!=ZoneType.Cup && tool!=ToolType.Tube;
            Run.Apply(target);
            Feedback="";
            Refresh();
            if(Run.Errors>errors){
                Toast(!allowed && expected!=ToolType.None?"Dùng "+content.tools[(int)expected-1].ToLower()+" trước":
                    closed?"Tháo nút trước · Chạm vào bình":
                    tool==ToolType.Tube?"Lắp nút vào miệng bình tam giác":
                    tool==ToolType.Limewater?"Rót nước vôi vào cốc":"Đưa dụng cụ đến bình tam giác");
            }
        }

        public void FinishPractice()
        {
            if(Paused || Run.Guided || !Run.Tracked || !HasStarted)return;
            Ui.CancelInput();
            if(Run.HasMotion){Toast("Chờ thao tác đang thực hiện");return;}
            Run.Finish();
            Refresh();
        }

        public void OpenVessel(bool cup)
        {
            if(Paused || Run.Guided || !Run.Accepts)return;
            if(!HasStarted)Run.BeginLog(TestFolder);
            VesselCup=cup;
            SetSheet(Overlay.Vessel);
        }

        public void EmptyVessel()
        {
            if(Sheet!=Overlay.Vessel || Run.Guided || !Run.Accepts)return;
            Run.EmptyVessel(VesselCup);
            SetSheet(Overlay.None);
            Toast("Đã đổ bỏ");
        }

        public void RinseVessel()
        {
            if(Sheet!=Overlay.Vessel || Run.Guided || !Run.Accepts)return;
            Run.RinseVessel(VesselCup);
            SetSheet(Overlay.None);
            Toast("Đã tráng bằng nước cất");
        }

        public void DetachTube()
        {
            if(Sheet!=Overlay.Vessel || Run.Guided || VesselCup || !Run.Accepts)return;
            Run.Detach();
            SetSheet(Overlay.None);
            Toast("Đã tháo nút");
        }

        public int Total=>content.checks.Length+content.quiz.Length+(Run!=null && !Run.Guided?content.practiceQuiz.Length:0);
        public Question QuestionAt(int index)
        {
            if(index<content.checks.Length)return content.checks[index];
            index-=content.checks.Length;
            if(index<content.quiz.Length)return content.quiz[index];
            return content.practiceQuiz[index-content.quiz.Length];
        }
        public int[] Answers {get;private set;}
        public int[] Round {get;private set;}
        public Question Current=>QuestionAt(Round[QuizIndex]);
        public void Quiz()=>StartQuiz(false);
        public void RetryWrong()=>StartQuiz(true);
        void StartQuiz(bool missedOnly)
        {
            if(Run.Step!=LabStep.Result)return;
            var indices=new System.Collections.Generic.List<int>();
            if(!missedOnly || Answers==null){
                Answers=new int[Total];Array.Fill(Answers,-1);
            }
            for(int i=0;i<Total;i++)if(Answers[i]!=QuestionAt(i).correct)indices.Add(i);
            if(indices.Count==0)return;
            Round=indices.ToArray();
            QuizIndex=0;
            Score=Total-Round.Length;
            Chosen=-1;
            Go(ScreenId.Quiz);
        }
        public void Pick(int n)
        {
            if(Chosen>=0 || Page!=ScreenId.Quiz || n<0 || n>=Current.choices.Length)return;
            Chosen=n;
            Answers[Round[QuizIndex]]=n;
            bool ok=Current.correct==n;
            if(ok)Score++;else Run.WrongChecks++;
            Run.Log?.Write(Run,"quiz",(Round[QuizIndex]+1)+"_"+(n+1)+"_"+ok);
            Ui.Render();
        }
        public void NextQuestion()
        {
            if(Chosen<0 || Page!=ScreenId.Quiz)return;
            if(++QuizIndex>=Round.Length)
            {
                Run.Log?.Write(Run,"score",Score+"/"+Total);
                Go(ScreenId.Score);
            }
            else { Chosen=-1; Ui.Render(); }
        }
        void Update()
        {
            if (!Ui) return;
            if (Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame) Back();
            if (Feedback.Length>0 && (Run.Selected!=ToolType.None || Time.unscaledTime>=toastUntil))
            {
                Feedback="";
                Ui.Message("");
            }
            if (Ui.Reflow()) { Ui.CancelInput(); Studio.Frame(); Ui.Render(); }
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if (Ar && !background) scanner?.Tick();
#else
            if (Ar && Page==ScreenId.Lab && !Testing && preview.gameObject.activeSelf==relay.engine.isActiveAndEnabled)
                preview.gameObject.SetActive(!relay.engine.isActiveAndEnabled);
#endif
            if (!Ar) Studio.Tick(!Paused);
            if (Page!=ScreenId.Lab) return;
            if (!Paused && HasStarted) Run.Tick(Time.unscaledDeltaTime);
            Refresh();
        }

        void LateUpdate()
        {
            if (Bench==null || Run==null) return;
            if (Run.Tracked) Bench.Draw(Run,Paused);
            Sounds.Tick(Run,Paused);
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
            if (Page==ScreenId.Quiz || Page==ScreenId.Score || Page==ScreenId.Lesson) { Go(ScreenId.Results); return; }
            if (Page==ScreenId.Results) { Begin(); return; }
            if (Ar && !Run.Tracked) { Device(false); return; }
            SetSheet(Overlay.Leave);
        }

        void OnApplicationPause(bool paused)
        {
            if(paused && Ui)Ui.CancelInput();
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
            Sounds?.Dispose();
            Studio?.Dispose();
        }
    }
}
