using System;
using UnityEngine;
namespace Lab26110 {
public enum LabStep { Scanning, AddVinegar, AddLimewater, AddSoda, ConnectTube, Observe, Result }
public enum ToolType { None, Vinegar, Limewater, Soda, Tube, Water }
public enum ZoneType { Flask, Cup, FlaskMouth }
public enum LabMode { Guided, Practice }
public enum ScreenId { Library, Lesson, Equipment, Mode, Lab, Results, Quiz, Score, History }
public enum Overlay { None, Theory, Reset, Leave, Phenomena }
public struct VesselState {
    public bool acid, lime, soda, tube, water;
    public ReactionSimulator gas;
    public float observed;
}
public struct ReactionSimulator {
    public float remaining, absorbed, escaped, delay, rate;
    public static ReactionSimulator New(StepContent d) => new ReactionSimulator{remaining=d.total,delay=d.delay};
    // Integral of dg/dt = -g/tau. Handles frames straddling the end of the paper delay.
    public void Tick(float dt,bool collecting,StepContent d) {
        rate=0;
        if (delay>0) {float hold=Mathf.Min(delay,dt); delay-=hold; dt-=hold;}
        if(dt<=0 || remaining<=0)return;
        float released=remaining*(1-Mathf.Exp(-dt/d.tau));
        remaining-=released;
        if(collecting) absorbed+=released; else escaped+=released;
        rate=released/dt;
    }
    public float Cloud(StepContent d)=>Mathf.Clamp01(absorbed/d.threshold);
}
}
