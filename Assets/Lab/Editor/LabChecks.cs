using System;
using UnityEngine;
namespace Lab26110 {
public static class LabChecks {
    public static int Run(StepContent d){
        int checks=0;
        void Expect(bool ok,string name){if(!ok)throw new Exception("LabCheck "+name);checks++;}
        LabRun r=null;
        void Init(bool guided=false){r=new LabRun(d,guided?LabMode.Guided:LabMode.Practice,false);}
        void Use(ToolType t,ZoneType z=ZoneType.Flask){ r.Select(t);r.Apply(z);r.Tick(2.4f); }
        void Acid()=>Use(ToolType.Vinegar);
        void Lime(){Use(ToolType.Limewater,ZoneType.Cup);}
        void Mix(){Acid();Lime();Use(ToolType.Soda);}
        void Fault(string code){Expect(r.Fault==code,"fault "+code);r.Retry();Expect(r.Accepts&&r.Fault==""&&r.Errors>0,"retry "+code);}
        var tracked=new LabRun(d,LabMode.Guided,true);
        Expect(!tracked.Accepts&&tracked.Step==LabStep.Scanning,"scan gate");
        tracked.Track(true);Expect(tracked.Accepts,"unlock");
        tracked.Select(ToolType.Vinegar);tracked.Apply(ZoneType.Flask);tracked.Tick(.5f);
        tracked.Track(false);tracked.Tick(12);Expect(tracked.MotionTime==.5f&&tracked.Seconds==.5f,"tracking pause");
        tracked.Track(true);tracked.Tick(2);Expect(tracked.Step==LabStep.AddLimewater,"resume");
        Init(true);r.Select(ToolType.Vinegar);r.Apply(ZoneType.Flask);
        r.Tick(.6f);r.Tilt(0);float initial=r.Dispensed;r.Tick(.2f);float slow=r.Dispensed-initial;
        r.Tilt(1);initial=r.Dispensed;r.Tick(.2f);
        Expect(slow>0 && r.Dispensed-initial>2*slow,"tilt controls flow");
        Init(true);r.Select(ToolType.Soda);Expect(r.Selected==ToolType.Soda && !r.MayUse(ToolType.Soda),"can pick up any prop");
        r.Apply(ZoneType.Flask);Expect(r.Selected==ToolType.None&&r.Errors==1,"guided order");
        Use(ToolType.Vinegar,ZoneType.Cup);Expect(!r.V.acid&&r.Errors==2,"bad zone");
        Acid();Expect(r.Step==LabStep.AddLimewater,"after acid");
        r.Select(ToolType.Limewater);r.Apply(ZoneType.Cup);r.Tick(1.1f);r.StopPour();
        Expect(r.Partial==ToolType.Limewater && r.Portion>.4f && !r.V.lime,"manual pause");
        Expect(r.Accepts && !r.MayUse(ToolType.Soda),"finish partial dose first");
        Use(ToolType.Limewater,ZoneType.Cup);Expect(r.Partial==ToolType.None && r.V.lime && r.Accepts && r.Step==LabStep.AddSoda,"uninterrupted after lime");
        Use(ToolType.Soda);r.Tick(1);Expect(r.V.gas.escaped==0&&r.Expected==ToolType.Tube,"delay");
        for(int i=0;i<900;i++)r.Tick(1f/60);
        Expect(r.Waiting&&r.V.gas.remaining>6,"guided protection");
        Use(ToolType.Tube,ZoneType.FlaskMouth);Expect(r.Step==LabStep.Observe && r.V.tube,"tube goes straight to observation");
        r.Tick(2);Expect(r.Step==LabStep.Observe && r.V.gas.absorbed>0,"observing");
        r.Tick(4.1f);Expect(r.V.gas.Cloud(d)>.70f && r.Step==LabStep.Result,"turbidity and finish");
        float seconds=r.Seconds;r.Tick(30);Expect(seconds==r.Seconds && !r.Accepts,"freeze after completion");
        foreach(var bank in new[]{d.checks,d.quiz})foreach(var q in bank)
            Expect(q.choices.Length==3 && q.correct>=0 && q.correct<3 && q.why.Length>5,"post-lab review");
        Init();Lime();Expect(r.V.lime && !r.V.acid && r.Expected==ToolType.Vinegar,"free order in practice");
        r.ChangeMode(LabMode.Guided);Expect(r.Guided && r.V.lime,"preserve when enabling guide");
        Acid();Expect(r.Expected==ToolType.Soda,"both liquids prepared");
        Init();Use(ToolType.Vinegar,ZoneType.Cup);Fault("L1");Expect(!r.V.acid,"empty");
        Use(ToolType.Soda);Expect(r.V.soda,"dry powder");Fault("L2");Expect(!r.V.soda,"clear powder");
        Use(ToolType.Soda);r.Continue();Acid();r.Tick(.8f);Expect(r.V.gas.escaped>0,"early reaction");
        Init();Acid();Use(ToolType.Soda);r.Tick(1);Expect(r.V.gas.escaped>0,"no lime");Fault("L3");Expect(r.V.acid&&!r.V.soda,"restore acid");
        Init();Mix();r.Tick(5.8f);Expect(r.V.gas.escaped>5,"late");Fault("L4");Expect(!r.V.soda&&r.V.acid&&r.V.lime,"restore both");
        Init();Use(ToolType.Tube,ZoneType.FlaskMouth);Expect(r.V.tube,"early cork");Fault("L5");Expect(!r.V.tube,"remove cork");
        Init();Use(ToolType.Water);Lime();Use(ToolType.Soda);r.Tick(8);
        Expect(r.V.water&&r.V.gas.absorbed==0&&r.V.gas.escaped==0,"control");Fault("L6");
        Expect(!r.V.water&&r.V.lime&&r.Step==LabStep.AddVinegar,"control retry");Acid();Expect(r.Step==LabStep.AddSoda,"skip filled beaker");
        Init();Mix();r.Tick(6);r.Continue();Use(ToolType.Tube,ZoneType.FlaskMouth);r.Tick(6.1f);
        Expect(r.V.gas.Cloud(d)<.6f&&r.Step==LabStep.Result,"less precipitate");
        foreach(float frame in new[]{.01f,.04f,.125f}){
            var gas=ReactionSimulator.New(d);for(int i=0;i<Mathf.RoundToInt(8/frame);i++)gas.Tick(frame,i*frame>4,d);
            Expect(Mathf.Abs(gas.remaining+gas.absorbed+gas.escaped-d.total)<.001f,"balance");
            Expect(Mathf.Abs(gas.remaining-d.total*Mathf.Exp(-6.5f/d.tau))<.001f,"analytic solution");
        }
        return checks;
    }
}
}
