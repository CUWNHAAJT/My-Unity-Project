using System;
using UnityEngine;

namespace Lab26110 {
// The only writer of procedural state. No coroutines own timers or advance steps.
public sealed class LabRun {
    public readonly StepContent D;
    public readonly LabMode Mode;
    public SessionLogger Log {get; private set;}
    public bool Ar {get; private set;}
    public LabStep Step {get; private set;}
    public ToolType Selected {get; private set;}
    public ToolType Motion {get; private set;}
    public VesselState V, before;
    public bool Tracked {get; private set;}
    public int Check {get; private set;}=-1;
    public int WrongChoice {get; private set;}=-1;
    public int Errors,WrongChecks,Touches, Revision;
    public float Seconds,StepStart,Elapsed,MotionTime,Duration;
    public string Fault="",Message="";
    public ZoneType Shaken;
    public float Shake;
    public bool HasMotion=>Motion!=ToolType.None;
    public float Progress=>Duration>0?Mathf.Clamp01(MotionTime/Duration):0;
    public bool Guided=>Mode==LabMode.Guided;
    public ToolType Expected=>(int)Step>=1 && (int)Step<=4?(ToolType)(int)Step:ToolType.None;
    public bool Accepts=>Tracked && Check<0 && !HasMotion && Fault=="" && Expected!=ToolType.None;
    public bool Late,Waiting;
    string pending="";
    VesselState beforeSoda;
    LabStep previous;
    public LabRun(StepContent content,LabMode mode,bool ar,SessionLogger log=null){
        D=content; Mode=mode; Ar=ar; Log=log;
        V.gas=ReactionSimulator.New(D); Log?.Write(this,"start");
        if(!Ar) Track(true);
    }
    public void BeginLog(string folder){
        if(Log!=null)return;
        Log = new SessionLogger(Mode,Ar,folder);
        Log.Write(this,"start");
        if(Tracked)Log.Write(this,"found");
        Log.Write(this,"step_start");
    }
    public void SetSpace(bool ar){
        Ar=ar;
        Selected=ToolType.None;
        Log?.Write(this,"space",ar?"AR":"3D");
        Track(!ar);
        Revision++;
    }
    public void Track(bool seen){
        if(Tracked==seen || Step==LabStep.Result)return;
        Tracked=seen; Log?.Write(this,seen?"found":"lost");
        if(seen && Step==LabStep.Scanning) Move(LabStep.AddVinegar);
        Revision++;
    }
    void Move(LabStep step){
        Log?.Write(this,"step_end");
        StepStart=Seconds; Step=step; Selected=ToolType.None;
        Log?.Write(this,step==LabStep.Result?"complete":"step_start"); Revision++;
    }
    public void Select(ToolType tool){
        if(!Accepts||tool==ToolType.None)return;
        if(Guided && tool!=Expected){ Miss("locked_"+tool);return; }
        Selected=tool; Revision++;
    }
    public void Miss(string detail){
        Touches++;Errors++;Log?.Write(this,"touch",detail);
    }
    void Error(string code,string msg){
        Fault=code;Message=msg;Errors++;Shake=.36f;
        Selected=ToolType.None; Log?.Write(this,"error",code);Revision++;
    }
    public bool CanContinue=>Fault=="L4"||Fault=="L2"||Fault=="L3";
    public void Retry(){
        if(Fault=="")return;
        Log?.Write(this,"retry_step",Fault);
        V=before; Fault=Message=pending=""; Late=false;Waiting=false;Shake=0;
        Selected=Motion=ToolType.None;
        if(Step!=previous)Move(previous); Revision++;
    }
    public void Continue(){
        if(!CanContinue)return;
        Log?.Write(this,"continue",Fault); Fault=Message="";Revision++;
        if(V.soda && !V.acid)Move(LabStep.AddVinegar);
        else if(!V.lime)Move(LabStep.AddLimewater);
        else Move(LabStep.ConnectTube);
    }
    public void Apply(ZoneType z){
        if(!Accepts)return;
        var t=Selected;
        if(t==ToolType.None){Miss("no_tool");return;}
        Shaken=z; before=V;previous=Step;
        bool match=t==ToolType.Limewater ? z==ZoneType.Cup :
                   t==ToolType.Tube ? z==ZoneType.FlaskMouth : z!=ZoneType.Cup;
        Log?.Write(this,"apply",t+"_"+z);
        if(!match){
            if(Guided){Miss("zone_"+z);Shake=.32f; Revision++;return;}
            Error("L1",t==ToolType.Limewater?"Rót nước vôi vào cốc.":t==ToolType.Tube?"Gắn nút vào miệng bình tam giác.":"Cho "+D.tools[(int)t-1].ToLower()+" vào bình tam giác.");return;
        }
        if((t==ToolType.Soda && V.soda)||(t==ToolType.Limewater && V.lime)||
           ((t==ToolType.Vinegar||t==ToolType.Water)&&(V.acid||V.water))){
            Error("L1","Dụng cụ đã chứa chất này. Hãy chọn thao tác khác.");return;
        }
        if(t==ToolType.Limewater && !V.acid && !V.water){
            Error("L1","Bắt đầu bằng cách chuẩn bị dung dịch trong bình tam giác.");return;
        }
        Duration=D.pourSeconds; MotionTime=0; Motion=t; Selected=ToolType.None;pending="";
        if(t==ToolType.Soda){
            beforeSoda=before;Duration=.62f;
            if(!V.acid&&!V.water)pending="L2";
            else if(V.water)pending="L6";
            else if(!V.lime)pending="L3";
        }
        if(t==ToolType.Tube){
            Duration=.66f;
            if(!V.soda)pending="L5";
            else if(!V.lime || !V.acid){Motion=ToolType.None;Error("L3","Chưa có đủ dung dịch để dẫn khí. Hãy chuẩn bị hai bình.");return;}
            else V.tube=true;
        }
        Revision++;
    }
    void Ask(int question){ Check=question; WrongChoice=-1; Revision++;Log?.Write(this,"check",(question+1).ToString()); }
    public void Answer(int index){
        if(Check<0||!Tracked)return;
        bool ok=index==D.checks[Check].correct;
        if(!ok){WrongChoice=index;WrongChecks++;}
        Log?.Write(this,"answer",(Check+1)+"_"+(index+1)+"_"+ok);
        Revision++;
        if(!ok)return;
        int q=Check; Check=WrongChoice=-1;
        if(q==0)Move(V.soda?LabStep.ConnectTube:LabStep.AddSoda);
        else if(q==1)Move(LabStep.Observe);
        else Move(LabStep.Result);
    }
    void Finish(){
        var t=Motion; Motion=ToolType.None;Revision++;
        if(t==ToolType.Vinegar||t==ToolType.Water){
            V.acid=t==ToolType.Vinegar; V.water=!V.acid;
            if(V.soda)V.gas.delay=0;
            if(V.water && V.soda){ Error("L6","Không có axit, bột tan trong nước mà không sinh CO₂.");return; }
            Move(V.lime ? LabStep.AddSoda : LabStep.AddLimewater);
        }
        if(t==ToolType.Limewater){V.lime=true;Ask(0);}
        if(t==ToolType.Soda){
            V.soda=true;
            if(pending=="L2"){Error("L2","Bột nằm khô dưới đáy. Nếu rót giấm lúc này, khí sẽ thoát sớm.");return;}
            if(pending=="L3"){V.gas.delay=0;Error("L3","Khí đang thoát ra vì chưa có nước vôi để nhận khí.");return;}
            if(pending=="L6"){
                before=new VesselState{gas=ReactionSimulator.New(D),lime=V.lime};
                previous=LabStep.AddVinegar;
                Error("L6","Bột tan nhưng không sủi bọt. Nước cất không thay được axit. Hãy thay dung dịch trong bình.");return;
            }
            Move(LabStep.ConnectTube);
        }
        if(t==ToolType.Tube){
            V.tube=true;
            if(pending=="L5"){Error("L5","Nút đã bịt kín miệng bình. Cần thả gói bột trước khi đậy.");return;}
            Ask(1);
        }
    }
    public void Tick(float dt){
        if(!Tracked||Step==LabStep.Result || dt<=0)return;
        Seconds+=dt;
        if(Check>=0)return;
        Shake=Mathf.Max(0,Shake-dt);
        if(Fault!="" && Fault!="L3" && Fault!="L4")return;
        Elapsed+=dt;
        if(V.acid && V.soda){
            // Guided mode preserves enough gas for first-time learners to locate the stopper.
            Waiting=Guided && !V.tube && V.gas.escaped>=D.total*.25f;
            if(!Waiting)V.gas.Tick(dt,V.tube&&V.lime,D); else V.gas.rate=0;
            if(!Guided && !V.tube && !Late && V.gas.escaped>D.total*D.lossLimit && Fault=="" && !HasMotion){
                Late=true;before=beforeSoda;previous=LabStep.AddSoda;
                if(!before.acid || !before.lime){
                    before=new VesselState{acid=true,lime=true,gas=ReactionSimulator.New(D)};
                }
                Error("L4","Hơn nửa lượng khí đã thoát. Nối muộn khiến nước vôi đục ít hơn.");return;
            }
        }
        if(Fault!="")return;
        if(HasMotion){MotionTime+=dt;if(MotionTime>=Duration)Finish();return;}
        if(Step==LabStep.Observe){
            V.observed+=dt;
            if(V.observed>=6f){
                if(V.gas.Cloud(D)<.16f){
                    before=new VesselState{acid=true,lime=true,gas=ReactionSimulator.New(D)};
                    previous=LabStep.AddSoda;
                    Error("L4","Quá ít khí vào cốc nên khó thấy kết tủa. Thử lại và nối ống sớm hơn.");
                } else Ask(2);
            }
        }
    }
}
}
