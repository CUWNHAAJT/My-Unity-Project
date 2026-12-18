using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Lab26110 {
// Owns the procedural state. Chemistry runs only while the experiment is active.
public sealed class LabRun {
    public readonly StepContent D;
    public readonly BenchChem Chem;
    public LabMode Mode { get; private set; }
    public SessionLogger Log { get; private set; }
    public bool Ar { get; private set; }
    public bool Tracked { get; private set; }
    public LabStep Step { get; private set; }
    public ToolType Selected { get; private set; }
    public ToolType Motion { get; private set; }
    public ZoneType Target { get; private set; }
    public float Flow { get; private set; } = 1;
    public int Errors, WrongChecks, Touches, Revision;
    public float Seconds, StepStart, Elapsed, MotionTime, Duration, Shake;
    public float Observed { get; private set; }
    public bool Waiting { get; private set; }
    public List<Finding> Findings { get; private set; } = new List<Finding>();
    public string Verdict { get; private set; } = "";
    float pourMl, pouredMl;

    ChemConfig C => Chem.C;
    public bool Guided => Mode == LabMode.Guided;
    public bool HasMotion => Motion != ToolType.None;
    public float Progress => Duration > 0 ? Mathf.Clamp01(MotionTime / Duration) : 0;
    public float Dispensed => HasMotion && IsBottle(Motion) ? Mathf.InverseLerp(.22f, .84f, Progress) : 0;
    public float PouredMl => pouredMl;
    public ToolType Expected => Guided && (int)Step >= 1 && (int)Step <= 4
        ? (ToolType)(int)Step : ToolType.None;
    public bool Accepts => Tracked && !HasMotion && Step != LabStep.Scanning && Step != LabStep.Result
        && (!Guided || Expected != ToolType.None);

    public LabRun(StepContent content, LabMode mode, bool ar, SessionLogger log = null) {
        D = content;
        Chem = new BenchChem(D.chem);
        Mode = mode;
        Ar = ar;
        Log = log;
        Log?.Write(this, "start");
        if (!Ar) Track(true);
    }

    public void BeginLog(string folder) {
        if (Log != null) return;
        Log = new SessionLogger(folder);
        Log.Write(this, "start");
        if (Tracked) Log.Write(this, "found");
        Log.Write(this, "step_start");
    }

    public bool CanChangeMode => !HasMotion && (Guided || CleanForGuided());

    bool CleanForGuided() {
        var f = Chem.Flask;
        var c = Chem.Cup;
        bool liquidsReady = f.vinegar >= C.vinegarDone && c.lime >= C.limeDone;
        if (Chem.Tube && (f.Packets == 0 || !liquidsReady)) return false;
        if (f.Packets > 0 && !liquidsReady) return false;
        // A late switch cannot restore gas already lost during free practice.
        if (f.Packets > 0 && Chem.T.peakGasCloud < .6f) {
            float remaining = Mathf.Min(f.acid, f.soda + f.pendingSoda) * C.eta;
            if (c.caco3 + Mathf.Min(c.caoh2, remaining) < .6f * c.Volume * C.cloudConc) return false;
        }
        return f.water < .5f && f.lime < .5f && c.vinegar < .5f && c.water < .5f
            && c.soda + c.pendingSoda < .01f
            && Chem.T.packetsCup == 0 && Chem.T.packets <= 1 && Chem.T.spilled < .5f
            && Chem.T.emptyCount == 0 && Chem.T.rinseCount == 0
            && f.vinegar <= C.vinegarDose + .5f && c.lime <= C.limeDose + .5f;
    }

    public void ChangeMode(LabMode mode) {
        if (!CanChangeMode || Mode == mode || Step == LabStep.Result) return;
        Mode = mode;
        Selected = ToolType.None;
        Observed = 0;
        Log?.Write(this, "mode", mode.ToString());
        UpdateStep();
        Revision++;
    }

    public void SetSpace(bool ar) {
        Ar = ar;
        Selected = ToolType.None;
        Log?.Write(this, "space", ar ? "AR" : "3D");
        Track(!ar);
        Revision++;
    }

    public void Track(bool seen) {
        if (Tracked == seen || Step == LabStep.Result) return;
        if (!seen) Selected = ToolType.None;
        Tracked = seen;
        Log?.Write(this, seen ? "found" : "lost");
        if (seen && Step == LabStep.Scanning) Move(Derive());
        Revision++;
    }

    LabStep Derive() {
        if (Chem.Flask.vinegar < C.vinegarDone) return LabStep.AddVinegar;
        if (Chem.Cup.lime < C.limeDone) return LabStep.AddLimewater;
        if (Chem.Flask.Packets == 0) return LabStep.AddSoda;
        if (!Chem.Tube) return LabStep.ConnectTube;
        return LabStep.Observe;
    }

    void UpdateStep() {
        if (!Tracked || HasMotion || Step == LabStep.Scanning || Step == LabStep.Result) return;
        var next = Derive();
        if (next != Step) Move(next);
    }

    void Move(LabStep step) {
        Log?.Write(this, "step_end");
        StepStart = Seconds;
        Step = step;
        Selected = ToolType.None;
        if (step != LabStep.Observe && step != LabStep.Result) Observed = 0;
        Log?.Write(this, step == LabStep.Result ? "complete" : "step_start");
        Revision++;
    }

    public void Select(ToolType tool) {
        if (!Accepts || tool == ToolType.None) return;
        Selected = tool;
        Revision++;
    }

    public void Deselect() {
        if (Selected == ToolType.None) return;
        Selected = ToolType.None;
        Revision++;
    }

    public static bool IsBottle(ToolType tool) {
        return tool == ToolType.Vinegar || tool == ToolType.Limewater || tool == ToolType.Water;
    }

    public void Tilt(float elevation) {
        if (IsBottle(Motion)) Flow = Mathf.Lerp(.4f, 1.22f, Mathf.Clamp01(elevation));
    }

    public bool MayUse(ToolType tool) {
        return Accepts && tool != ToolType.None && (!Guided || tool == Expected);
    }

    public bool MayApply(ToolType tool, ZoneType zone) {
        if (!MayUse(tool)) return false;
        bool cup = zone == ZoneType.Cup;
        if (tool == ToolType.Tube) return !cup;
        if (!cup && Chem.Tube) return false;
        return !Guided || cup == (tool == ToolType.Limewater);
    }

    public void Miss(string detail) {
        Touches++;
        Errors++;
        Log?.Write(this, "touch", detail);
        Revision++;
    }

    float Dose(ToolType tool) {
        if (tool == ToolType.Vinegar) return C.vinegarDose;
        if (tool == ToolType.Limewater) return C.limeDose;
        return C.waterDose;
    }

    float GuidedCurrent(ToolType tool) {
        return tool == ToolType.Vinegar ? Chem.Flask.vinegar : Chem.Cup.lime;
    }

    static Src Source(ToolType tool) {
        if (tool == ToolType.Vinegar) return Src.Vinegar;
        return tool == ToolType.Limewater ? Src.Lime : Src.Water;
    }

    public void Apply(ZoneType zone) {
        if (!Accepts) return;
        var tool = Selected;
        if (tool == ToolType.None) { Miss("no_tool"); return; }
        if (!MayUse(tool)) {
            Miss("order_" + tool);
            Deselect();
            return;
        }
        if (!MayApply(tool, zone)) {
            Miss(!Guided && Chem.Tube && zone != ZoneType.Cup && tool != ToolType.Tube
                ? "stopper" : "zone_" + zone);
            Shake = .32f;
            Deselect();
            return;
        }
        if (tool == ToolType.Tube && Chem.Tube) {
            Deselect();
            return;
        }

        Target = zone;
        Motion = tool;
        MotionTime = 0;
        Selected = ToolType.None;
        Flow = 1;
        pouredMl = pourMl = 0;
        if (IsBottle(tool)) {
            float dose = Dose(tool);
            pourMl = Guided ? Mathf.Max(0, dose - GuidedCurrent(tool)) : dose;
            Duration = D.pourSeconds * Mathf.Lerp(.53f, 1, pourMl / dose);
        } else {
            Duration = tool == ToolType.Soda ? .94f : .82f;
        }
        Log?.Write(this, "apply", tool + "_" + zone);
        Revision++;
    }

    void AddPoured(float target) {
        float add = target - pouredMl;
        if (add <= 0) return;
        Chem.Pour(Target == ZoneType.Cup, Source(Motion), add);
        pouredMl = target;
    }

    string Destination => Target == ZoneType.Cup ? "Cup" : "Flask";
    string PourDetail() => Motion + ">" + Destination + "_" + pouredMl.ToString("0.0", CultureInfo.InvariantCulture) + "ml";

    void ClearMotion() {
        Motion = ToolType.None;
        MotionTime = Duration = 0;
        Flow = 1;
        Revision++;
        UpdateStep();
    }

    void EndMotion() {
        if (IsBottle(Motion)) {
            AddPoured(pourMl);
            Log?.Write(this, "pour", PourDetail());
        } else if (Motion == ToolType.Soda) {
            Chem.AddPacket(Target == ZoneType.Cup);
            Log?.Write(this, "packet", Destination);
        } else if (Motion == ToolType.Tube) {
            Chem.Tube = true;
            Log?.Write(this, "tube_on");
        }
        ClearMotion();
    }

    // A stopped pour has already changed the recipient's composition.
    // A later pour is an additional dose in Practice and a top-up in Guided.
    public float StopPour() {
        if (!IsBottle(Motion) || Progress >= .84f) return -1;
        AddPoured(pourMl * Dispensed);
        float actual = pouredMl;
        Log?.Write(this, "pour_stop", PourDetail());
        ClearMotion();
        return actual;
    }

    bool CanHandleVessel => !Guided && Accepts;

    public void EmptyVessel(bool cup) {
        if (!CanHandleVessel) return;
        if (!cup && Chem.Tube) Detach();
        Chem.Empty(cup);
        Log?.Write(this, "empty", cup ? "Cup" : "Flask");
        Revision++;
        UpdateStep();
    }

    public void RinseVessel(bool cup) {
        if (!CanHandleVessel) return;
        if (!cup && Chem.Tube) Detach();
        Chem.Rinse(cup);
        Log?.Write(this, "rinse", cup ? "Cup" : "Flask");
        Revision++;
        UpdateStep();
    }

    public void Detach() {
        if (!CanHandleVessel || !Chem.Tube) return;
        Chem.Tube = false;
        Log?.Write(this, "tube_off");
        Revision++;
        UpdateStep();
    }

    public void Finish() {
        if (!Tracked || HasMotion || Step == LabStep.Scanning || Step == LabStep.Result) return;
        Verdict = Evaluator.Verdict(Chem);
        Findings = Evaluator.Run(Chem);
        Chem.Hold();
        Log?.Write(this, "finish", Verdict + "|" + string.Join(";", Findings.ConvertAll(f => f.code)));
        Move(LabStep.Result);
    }

    public void Tick(float dt) {
        if (!Tracked || Step == LabStep.Result || dt <= 0) return;
        int count = Mathf.Max(1, Mathf.CeilToInt(dt / .02f));
        float h = dt / count;
        for (int i = 0; i < count && Step != LabStep.Result; i++) {
            Seconds += h;
            Elapsed += h;
            Shake = Mathf.Max(0, Shake - h);
            Waiting = Guided && !Chem.Tube && Chem.T.lostFlask >= .25f * C.packet;
            if (Waiting) Chem.Hold();
            else Chem.Tick(h);

            if (HasMotion) {
                MotionTime += h * (Progress >= .22f && Progress <= .84f ? Flow : 1);
                if (IsBottle(Motion)) AddPoured(pourMl * Dispensed);
                if (MotionTime >= Duration) EndMotion();
            }
            UpdateStep();
            if (Guided && Step == LabStep.Observe) {
                Observed += h;
                if (Observed >= 6f && (Chem.T.peakGasCloud >= .6f || Observed >= 12f)) Finish();
            }
        }
    }
}
}
