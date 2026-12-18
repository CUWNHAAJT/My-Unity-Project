using System;
using UnityEngine;

namespace Lab26110 {
public static class LabChecks {
    public static int Run(StepContent content) {
        int checks = 0;
        void Expect(bool ok, string name) {
            if (!ok) throw new Exception("LabCheck " + name);
            checks++;
        }
        CheckChemistry(content.chem, Expect);
        CheckRun(content, Expect);
        Expect(content.checks.Length + content.quiz.Length == 6, "guided quiz size");
        Expect(content.practiceQuiz.Length == 3, "additional practice questions");
        foreach (var bank in new[] {content.checks, content.quiz, content.practiceQuiz}) {
            foreach (var question in bank)
                Expect(question.choices.Length == 3 && question.correct >= 0 && question.correct < 3
                       && question.why.Length > 5, "review answer and explanation");
        }
        return checks;
    }

    static void CheckChemistry(ChemConfig config, Action<bool, string> expect) {
        BenchChem bench = null;
        void Start() { bench = new BenchChem(config); }
        void Vinegar(float ml = 30) => bench.Pour(false, Src.Vinegar, ml);
        void Lime(float ml = 70) => bench.Pour(true, Src.Lime, ml);
        void Packet() => bench.AddPacket(false);
        void Connect() { bench.Tube = true; }
        void Advance(float seconds, float dt = 1f / 60) {
            int frames = Mathf.RoundToInt(seconds / dt);
            for (int i = 0; i < frames; i++) bench.Tick(dt);
        }
        void Standard(float acid = 30, float lime = 70) {
            Start();
            Vinegar(acid);
            Lime(lime);
            Packet();
            Connect();
        }
        bool Has(string code) => Evaluator.Run(bench).Exists(f => f.code == code);
        void Near(float actual, float target, float tolerance, string name) {
            expect(Mathf.Abs(actual - target) < tolerance, name + " got " + actual + ", expected " + target);
        }
        float Carbon(Vessel v) => v.soda + v.pendingSoda + v.caco3 + 2 * v.cahco3;
        void CheckBalance() {
            var t = bench.T;
            float carbon = Carbon(bench.Flask) + Carbon(bench.Cup) + t.lostFlask + t.lostCup;
            Near(carbon, (t.packets + t.packetsCup) * config.packet, .001f, "inorganic carbon balance");
        }

        Standard();
        Advance(30);
        var reference = bench;
        expect(reference.T.peakCloud >= .6f && Evaluator.Run(reference).Count == 0, "standard result");
        expect(Evaluator.Verdict(reference) == "Nhận biết được CO₂", "positive identification");
        CheckBalance();

        Start();
        bench.Pour(false, Src.Water, 30);
        Packet();
        Advance(10);
        expect(bench.T.co2Made < .1f && bench.Flask.soda > 17 && bench.Flask.Cloud(config) == 0, "water control");
        expect(Evaluator.Run(bench).Exists(f => f.code == "NO_GAS" && f.level == Level.Control), "control classification");
        Vinegar();
        Advance(3);
        expect(bench.T.co2Made > 0 && Has("DILUTED"), "adding vinegar to dissolved soda starts reaction");

        Start();
        bench.Pour(false, Src.Water, 30);
        Vinegar();
        Packet();
        Advance(3);
        Near(bench.T.co2Made, 2, .1f, "dilute initial gas");
        Advance(87);
        expect(bench.T.co2Made >= 17 && Has("DILUTED"), "dilution slows reaction");
        Start();
        Vinegar();
        Packet();
        Advance(3);
        Near(bench.T.co2Made, 3.7f, .1f, "undiluted initial gas");
        Advance(87);
        expect(bench.T.co2Made >= 17, "undiluted final yield");

        Start();
        Lime();
        Packet();
        Advance(5);
        expect(bench.Flask.pendingSoda == config.packet && bench.T.co2Made == 0, "packet stays dry");
        Vinegar();
        Advance(3);
        Connect();
        Advance(30);
        Near(bench.T.lostFlask, 3.7f, .1f, "powder first");
        expect(!Has("GAS_LOST") && bench.T.peakCloud >= .6f, "early tube still works");

        Start();
        Lime();
        bench.Pour(true, Src.Vinegar, 10);
        Advance(.1f);
        Near(bench.T.limeNeutralized, 1.47f, .001f, "lime neutralization");
        expect(bench.Cup.caoh2 == 0 && bench.T.spilled == 0, "neutralized without overflow");
        Vinegar();
        Packet();
        Connect();
        Advance(30);
        expect(bench.Cup.Cloud(config) == 0 && Has("LIME_SPOILED"), "vinegar spoils lime test");

        Start();
        Vinegar();
        bench.Pour(false, Src.Lime, 20);
        Advance(.1f);
        Near(bench.Flask.acid, 24.06f, .001f, "acid after neutralization");
        expect(bench.Flask.caoh2 == 0 && Has("LIME_IN_FLASK"), "lime in flask");
        Start();
        bench.Pour(false, Src.Water, 30);
        Packet();
        Advance(2);
        bench.Pour(false, Src.Lime, 20);
        Advance(.1f);
        expect(bench.Flask.Cloud(config) > 0 && bench.T.co2Made < .1f, "precipitate in flask");

        Start();
        Vinegar();
        Packet();
        Connect();
        Advance(5);
        Lime();
        Advance(30);
        expect(bench.T.tipDry > 0 && bench.T.absorbed < reference.T.absorbed, "late limewater");

        Standard(10);
        Advance(60);
        Near(bench.T.co2Made, 8.3f, .05f, "limited acid yield");
        Near(bench.Flask.soda, 9.6f, .05f, "soda left over");
        expect(Has("ACID_SHORT"), "short acid diagnosis");
        Start();
        Vinegar(60);
        Packet();
        Advance(60);
        Near(bench.T.co2Made, 17.9f, .1f, "excess acid yield");

        Standard();
        Packet();
        Advance(60);
        Near(bench.T.co2Made, 24.9f, .15f, "excess soda yield");
        expect(Has("OVER_CO2"), "dissolution by excess gas");
        CheckBalance();
        float clear = bench.Cup.Cloud(config);
        Lime(20);
        Advance(.1f);
        expect(bench.Cup.Cloud(config) > clear, "more lime restores cloudiness");
        CheckBalance();

        Standard(30, 20);
        Advance(30);
        expect(bench.T.absorbed == 0 && Has("TIP_DRY"), "tip above liquid");
        Start();
        Lime();
        Lime();
        Near(bench.Cup.Volume, 90, .001f, "cup limit");
        Near(bench.T.spilled, 50, .001f, "overflow quantity");
        expect(Has("SPILL"), "overflow diagnosis");
        Start();
        Vinegar(12);
        Vinegar(18);
        Near(bench.Flask.acid, 30 * config.acidPerMl, .001f, "split dose");

        float firstPeak = 0;
        foreach (float dt in new[] {.01f, .04f, .125f}) {
            Start();
            Vinegar();
            Lime();
            Packet();
            Advance(8, dt);
            Connect();
            Advance(30, dt);
            expect(Has("GAS_LOST") && bench.T.peakCloud < reference.T.peakCloud, "gas lost with late tube");
            Near(bench.T.peakCloud, .61f, .02f, "late cloudiness");
            if (firstPeak > 0) Near(bench.T.peakCloud, firstPeak, .02f, "frame independence");
            firstPeak = bench.T.peakCloud;
        }
        Start();
        Vinegar();
        Lime();
        Packet();
        Advance(30);
        expect(bench.Cup.Cloud(config) == 0 && Has("NO_TUBE"), "no tube");

        Standard(30, 35);
        bench.Pour(true, Src.Water, 35);
        Advance(30);
        expect(bench.T.peakCloud < reference.T.peakCloud && bench.Cup.Cloud(config) < reference.Cup.Cloud(config),
            "dilute limewater");
        expect(Has("LIME_DILUTED"), "dilute lime diagnosis");

        Start();
        bench.Pour(true, Src.Vinegar, 30);
        float originalAcid = bench.Cup.acid;
        bench.Empty(true);
        Near(bench.Cup.acid, originalAcid * .03f, .001f, "film after emptying");
        bench.Rinse(true);
        expect(bench.Cup.acid < originalAcid * .001f, "rinsing removes residues");

        Start();
        Lime();
        bench.AddPacket(true);
        Advance(3);
        expect(bench.Cup.Cloud(config) >= .9f && bench.T.co2Made < .1f, "powder causes cloudiness without gas");
        expect(Has("FALSE_POSITIVE") && Has("NO_PACKET") && Evaluator.Verdict(bench) == "Kết quả không hợp lệ",
               "false positive");
        CheckBalance();
        bench.Empty(true);
        expect(!Has("OVER_CO2"), "emptying is not dissolution");
        Standard();
        Advance(10);
        expect(!Has("ACID_SHORT"), "no false shortage at early finish");

        Start();
        Vinegar(5);
        Packet();
        Advance(1);
        Packet();
        Advance(.8f);
        expect(bench.Flask.pendingSoda == config.packet && bench.Flask.Undissolved(config) > 0, "independent wetting and residue");
        CheckBalance();
        Start();
        Lime();
        bench.AddPacket(true);
        Advance(2);
        bench.Pour(true, Src.Vinegar, 10);
        Advance(2);
        expect(bench.Cup.Cloud(config) == 0 && bench.T.lostCup > 0, "acid dissolves carbonate in cup");
        expect(!Has("NO_TUBE") && !Has("OVER_CO2"), "cup gas cannot be routed through tube");
        CheckBalance();
    }

    static void CheckRun(StepContent content, Action<bool,string> expect) {
        LabRun run = null;
        void Start(bool guided = false, bool ar = false) {
            run = new LabRun(content, guided ? LabMode.Guided : LabMode.Practice, ar);
        }
        void Select(ToolType tool, ZoneType zone = ZoneType.Flask) {
            run.Select(tool);
            run.Apply(zone);
        }
        void Use(ToolType tool, ZoneType zone = ZoneType.Flask) {
            Select(tool, zone);
            if (run.HasMotion) run.Tick(run.Duration + .03f);
        }
        void Acid() => Use(ToolType.Vinegar);
        void Lime() => Use(ToolType.Limewater, ZoneType.Cup);
        void Tube() => Use(ToolType.Tube, ZoneType.FlaskMouth);

        Start(true, true);
        expect(!run.Accepts && run.Step == LabStep.Scanning, "scan gate");
        run.Track(true);
        expect(run.Accepts, "unlock");
        Select(ToolType.Vinegar);
        run.Tick(1);
        run.Track(false);
        float paused = run.Seconds, volume = run.Chem.Flask.Volume;
        run.Tick(12);
        expect(run.Seconds == paused && run.Chem.Flask.Volume == volume && run.HasMotion, "tracking pauses pour");
        run.Track(true);
        run.Tick(2);
        expect(run.Step == LabStep.AddLimewater, "tracking resumes");
        Start(true);
        Select(ToolType.Vinegar);
        run.Tick(.6f);
        run.Tilt(0);
        float initial = run.Dispensed;
        run.Tick(.2f);
        float slow = run.Dispensed - initial;
        run.Tilt(1);
        initial = run.Dispensed;
        run.Tick(.2f);
        expect(slow > 0 && run.Dispensed - initial > 2 * slow, "tilt controls flow");

        Start(true);
        expect(run.Step == LabStep.AddVinegar, "guided step 1");
        run.Select(ToolType.Soda);
        expect(run.Selected == ToolType.Soda && !run.MayUse(ToolType.Soda), "can pick up wrong tool");
        run.Apply(ZoneType.Flask);
        expect(run.Chem.T.packets == 0 && run.Errors == 1, "guided order");
        Use(ToolType.Vinegar, ZoneType.Cup);
        expect(run.Chem.Cup.Volume == 0 && run.Errors == 2 && run.Accepts, "wrong zone leaves cup empty");
        Acid();
        expect(run.Step == LabStep.AddLimewater, "guided step 2");
        Select(ToolType.Limewater, ZoneType.Cup);
        run.Tick(1.1f);
        run.StopPour();
        expect(run.Chem.Cup.lime > 30 && run.Chem.Cup.lime < 40 && !run.HasMotion, "manual stop");
        expect(run.Accepts && !run.MayUse(ToolType.Soda), "guide requires enough lime");
        Lime();
        expect(Mathf.Abs(run.Chem.Cup.lime - 70) < .001f && run.Step == LabStep.AddSoda, "guided step 3 and top-up");
        Use(ToolType.Soda);
        run.Tick(1);
        expect(run.Chem.T.lostFlask == 0 && run.Expected == ToolType.Tube, "guided step 4 and delay");
        run.Tick(16);
        expect(run.Waiting && run.Chem.T.lostFlask < content.chem.packet * .26f, "guided protection");
        Tube();
        expect(run.Step == LabStep.Observe && run.Chem.Tube, "guided step 5");
        run.Tick(2);
        expect(run.Step == LabStep.Observe && run.Chem.T.absorbed > 0, "observing");
        run.Tick(11);
        expect(run.Chem.T.peakCloud >= .6f && run.Step == LabStep.Result, "guided completion after slow connection");
        float elapsed = run.Seconds;
        run.Tick(30);
        expect(run.Seconds == elapsed && !run.Accepts, "freeze after completion");

        Start(true);
        Select(ToolType.Vinegar);
        run.Tick(content.pourSeconds * .76f);
        run.StopPour();
        expect(run.Chem.Flask.vinegar >= 25 && run.Chem.Flask.vinegar < 30 && run.Step == LabStep.AddLimewater,
               "forgiving vinegar threshold");
        Select(ToolType.Limewater, ZoneType.Cup);
        run.Tick(content.pourSeconds * .76f);
        run.StopPour();
        expect(run.Chem.Cup.lime >= 60 && run.Chem.Cup.lime < 70 && run.Step == LabStep.AddSoda,
               "forgiving lime threshold");
        Use(ToolType.Soda);
        Tube();
        run.Tick(12.5f);
        expect(run.Step == LabStep.Result && run.Chem.T.peakCloud >= .6f, "forgiving guided completion");

        Start();
        Lime();
        expect(run.Chem.Cup.lime > 0 && run.Expected == ToolType.None && run.CanChangeMode, "practice free order");
        run.ChangeMode(LabMode.Guided);
        expect(run.Guided && run.Chem.Cup.lime > 0, "preserve clean progress");
        Acid();
        expect(run.Expected == ToolType.Soda, "skip filled cup");
        Start();
        Acid();
        Lime();
        Use(ToolType.Soda);
        run.Tick(3);
        expect(run.CanChangeMode, "enough reagent left to resume guided");
        run.Tick(90);
        expect(!run.CanChangeMode, "exhausted practice flask requires a fresh guided trial");
        Start();
        Use(ToolType.Vinegar, ZoneType.Cup);
        expect(run.Chem.Cup.vinegar > 0 && run.Accepts && !run.CanChangeMode, "practice accepts vinegar in cup");
        run.EmptyVessel(true);
        run.RinseVessel(true);
        expect(run.Chem.Cup.vinegar < .03f && run.Accepts, "practice recovers in place");
        Start();
        Tube();
        expect(run.Chem.Tube && !run.CanChangeMode, "early stopper");
        Use(ToolType.Soda);
        expect(run.Chem.T.packets == 0 && run.Errors == 1, "stopper blocks packet");
        Lime();
        expect(run.Chem.Cup.lime >= 60, "cup stays accessible");
        run.Detach();
        Use(ToolType.Soda);
        expect(!run.Chem.Tube && run.Chem.T.packets == 1, "remove stopper and add packet");
        Acid();
        Tube();
        run.Tick(30);
        expect(run.Step == LabStep.Observe && run.Accepts && run.Verdict == "", "manual finish only");
        run.Finish();
        expect(run.Step == LabStep.Result && run.Findings.Count <= 3 && run.Verdict.Length > 0, "manual result");
        Start();
        Select(ToolType.Water);
        run.Tick(1);
        run.StopPour();
        float water = run.Chem.Flask.water;
        Acid();
        expect(water > 0 && run.Chem.Flask.water == water && run.Chem.Flask.vinegar > 29,
               "change source during a partial dose");
        Use(ToolType.Soda);
        run.SetSpace(true);
        paused = run.Seconds;
        float gas = run.Chem.T.co2Made;
        run.Tick(10);
        expect(run.Chem.T.co2Made == gas && run.Seconds == paused, "tracking pauses chemistry");
        run.Track(true);
        run.Tick(3);
        expect(run.Chem.T.co2Made > gas, "reaction resumes after tracking");
        run.SetSpace(false);
        Tube();
        run.EmptyVessel(false);
        expect(!run.Chem.Tube && run.Chem.Flask.Packets == 0, "empty detaches and clears active packet");
    }
}
}
