using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lab26110 {
public enum Src { Vinegar, Water, Lime }
public enum Level { Wrong, Reduced, Control }

// Volumes are in mL; reactive amounts and gas totals are in mmol.
// The kinetic and absorption constants are illustrative simulation parameters.
[Serializable]
public sealed class ChemConfig {
    public float acidPerMl = .83f;
    public float limePerMl = .021f;
    public float packet = 17.9f;
    public float sodaSolubility = 1.14f;
    public float k = .2f;
    public float eta = .1f;
    public float packetDelay = 1.5f;
    public float tipMl = 24f;
    public float flaskCap = 60f, cupCap = 90f;
    public float residue = .03f, rinseMl = 10f;
    public float cloudConc = .016f;
    public float vinegarDose = 30f, waterDose = 30f, limeDose = 70f;
    public float vinegarDone = 25f, limeDone = 60f;
}

public sealed class Vessel {
    public readonly float cap;
    public float vinegar, water, lime;
    public float acid, soda, caoh2, caco3, cahco3;
    public float rate;
    public int Packets { get; private set; }

    // Retain the origin of precipitate so direct contact with powder does not
    // masquerade as identification of gas delivered through the tube.
    internal float directCarbonate, directBicarbonate;
    readonly List<float> wetTimes = new List<float>();
    public float pendingSoda { get; private set; }
    public float Volume => vinegar + water + lime;

    public Vessel(float capacity) { cap = capacity; }

    public void Scale(float f) {
        vinegar *= f;
        water *= f;
        lime *= f;
        acid *= f;
        soda *= f;
        caoh2 *= f;
        caco3 *= f;
        cahco3 *= f;
        directCarbonate *= f;
        directBicarbonate *= f;
    }

    public float Undissolved(ChemConfig c) => Mathf.Max(0, soda - c.sodaSolubility * Volume);
    public float Cloud(ChemConfig c) => CloudOf(caco3, c);
    internal float GasCloud(ChemConfig c) => CloudOf(Mathf.Max(0, caco3 - directCarbonate), c);
    float CloudOf(float amount, ChemConfig c) {
        return Volume < 1 ? 0 : Mathf.Clamp01(amount / Volume / c.cloudConc);
    }

    internal void AddPacket(ChemConfig c) {
        Packets++;
        pendingSoda += c.packet;
        wetTimes.Add(0);
    }

    internal void WetPackets(float dt, ChemConfig c) {
        if (Volume <= 1 || wetTimes.Count == 0) return;
        for (int i = wetTimes.Count - 1; i >= 0; i--) {
            wetTimes[i] += dt;
            if (wetTimes[i] < c.packetDelay) continue;
            soda += c.packet;
            wetTimes.RemoveAt(i);
        }
        pendingSoda = wetTimes.Count * c.packet;
    }

    internal void Empty(float residue) {
        Scale(residue);
        wetTimes.Clear();
        pendingSoda = rate = 0;
        Packets = 0;
    }

    // Remove the corresponding fraction of the direct-contact carbon whenever
    // a carbonate phase is consumed or converted.
    internal float TakeCarbonate(float amount) {
        if (amount <= 0 || caco3 <= 0) return 0;
        float direct = directCarbonate * (amount / caco3);
        caco3 -= amount;
        directCarbonate = Mathf.Max(0, directCarbonate - direct);
        return direct;
    }

    internal float TakeBicarbonate(float amount) {
        if (amount <= 0 || cahco3 <= 0) return 0;
        float direct = directBicarbonate * (amount / cahco3);
        cahco3 -= amount;
        directBicarbonate = Mathf.Max(0, directBicarbonate - direct);
        return direct;
    }
}

public struct Tally {
    public int packets, packetsCup;
    public bool tubeEver, overCo2;
    public float co2Made, co2FlaskMade, absorbed, lostFlask, lostCup, tipDry;
    public float limeAdded, limeInFlask, limeNeutralized, caco3FromSoda;
    public float peakCloud, peakGasCloud, spilled, waterShare, cupWaterShare;
    public int emptyCount, rinseCount;
}

public sealed class BenchChem {
    public readonly ChemConfig C;
    public readonly Vessel Flask, Cup;
    bool tube;
    public bool Tube {
        get => tube;
        set {
            tube = value;
            if (value) T.tubeEver = true;
        }
    }
    public Tally T;
    public float GasToCup, EscFlask, EscCup;
    float excessCloudDrop;

    public BenchChem(ChemConfig config) {
        C = config;
        Flask = new Vessel(C.flaskCap);
        Cup = new Vessel(C.cupCap);
    }

    public Vessel Of(bool cup) => cup ? Cup : Flask;
    public bool Submerged => Cup.Volume >= C.tipMl;

    public void Pour(bool cup, Src source, float ml) {
        if (ml <= 0) return;
        var vessel = Of(cup);
        switch (source) {
            case Src.Vinegar:
                vessel.vinegar += ml;
                vessel.acid += ml * C.acidPerMl;
                break;
            case Src.Water:
                vessel.water += ml;
                break;
            case Src.Lime:
                vessel.lime += ml;
                float amount = ml * C.limePerMl;
                vessel.caoh2 += amount;
                if (cup) T.limeAdded += amount;
                else T.limeInFlask += amount;
                break;
        }
        if (vessel.Volume > vessel.cap) {
            T.spilled += vessel.Volume - vessel.cap;
            vessel.Scale(vessel.cap / vessel.Volume);
        }
        if (cup) excessCloudDrop = 0;
    }

    public void AddPacket(bool cup) {
        if (cup) T.packetsCup++;
        else T.packets++;
        Of(cup).AddPacket(C);
    }

    public void Empty(bool cup) {
        Of(cup).Empty(C.residue);
        if (cup) excessCloudDrop = 0;
        T.emptyCount++;
    }

    public void Rinse(bool cup) {
        Pour(cup, Src.Water, C.rinseMl);
        Of(cup).Empty(C.residue);
        if (cup) excessCloudDrop = 0;
        T.rinseCount++;
    }

    public void Hold() {
        Flask.rate = Cup.rate = GasToCup = EscFlask = EscCup = 0;
    }

    void ObserveCup() {
        T.peakCloud = Mathf.Max(T.peakCloud, Cup.Cloud(C));
        T.peakGasCloud = Mathf.Max(T.peakGasCloud, Cup.GasCloud(C));
    }

    // Substeps keep the quantities stable across normal frame rates.
    public void Tick(float dt) {
        GasToCup = EscFlask = EscCup = 0;
        if (dt <= 0) return;
        int count = Mathf.Max(1, Mathf.CeilToInt(dt / .02f));
        float h = dt / count;
        float toCup = 0, escapeFlask = 0, escapeCup = 0;
        for (int i = 0; i < count; i++) {
            float gasFlask = Step(Flask, h, false);
            float gasCup = Step(Cup, h, true);
            T.co2Made += gasFlask + gasCup;
            T.co2FlaskMade += gasFlask;
            escapeCup += gasCup;
            ObserveCup();

            if (!Tube) {
                escapeFlask += gasFlask;
                continue;
            }
            toCup += gasFlask;
            if (!Submerged) {
                T.tipDry += gasFlask;
                escapeCup += gasFlask;
                continue;
            }

            if (gasFlask > 0 && Cup.lime > .5f)
                T.cupWaterShare = Mathf.Max(T.cupWaterShare, Cup.water / Cup.Volume);

            float available = gasFlask * C.eta;
            // CO2 + Ca(OH)2 -> CaCO3 + H2O
            float precipitated = Mathf.Min(available, Cup.caoh2);
            Cup.caoh2 -= precipitated;
            Cup.caco3 += precipitated;
            available -= precipitated;
            ObserveCup();

            // Excess CO2 dissolves CaCO3 as soluble calcium bicarbonate.
            float cloudBefore = Cup.Cloud(C);
            float dissolved = Mathf.Min(available, Cup.caco3);
            Cup.directBicarbonate += Cup.TakeCarbonate(dissolved);
            Cup.cahco3 += dissolved;
            if (precipitated > 0) excessCloudDrop = 0;
            if (dissolved > 0) {
                excessCloudDrop += Mathf.Max(0, cloudBefore - Cup.Cloud(C));
                if (excessCloudDrop >= .3f) T.overCo2 = true;
            }
            T.absorbed += precipitated + dissolved;
            escapeCup += gasFlask - precipitated - dissolved;
        }

        T.lostFlask += escapeFlask;
        T.lostCup += escapeCup;
        GasToCup = toCup / dt;
        EscFlask = escapeFlask / dt;
        EscCup = escapeCup / dt;
    }

    float Step(Vessel v, float h, bool cup) {
        v.WetPackets(h, C);

        // Neutralization of Ca(OH)2 by acetic acid precedes carbonate reactions.
        float neutralized = Mathf.Min(v.acid / 2, v.caoh2);
        v.acid -= 2 * neutralized;
        v.caoh2 -= neutralized;
        if (cup) T.limeNeutralized += neutralized;

        float carbonate = Mathf.Min(v.acid / 2, v.caco3);
        v.acid -= 2 * carbonate;
        v.TakeCarbonate(carbonate);
        float gas = carbonate;

        float bicarbonate = Mathf.Min(v.acid / 2, v.cahco3);
        v.acid -= 2 * bicarbonate;
        v.TakeBicarbonate(bicarbonate);
        gas += 2 * bicarbonate;

        // Direct contact between dissolved baking soda and lime also precipitates
        // CaCO3. This does not demonstrate transport of CO2 from the flask.
        if (v.Volume > 1) {
            float direct = Mathf.Min(Mathf.Min(v.soda, C.sodaSolubility * v.Volume), v.caoh2);
            v.soda -= direct;
            v.caoh2 -= direct;
            v.caco3 += direct;
            v.directCarbonate += direct;
            if (cup) T.caco3FromSoda += direct;
        }

        float regenerate = Mathf.Min(v.cahco3, v.caoh2);
        v.caoh2 -= regenerate;
        v.directCarbonate += v.TakeBicarbonate(regenerate);
        v.caco3 += 2 * regenerate;

        // Rate depends on acid concentration and the available dissolved soda.
        if (v.Volume > 1 && v.acid > 0 && v.soda > 0) {
            float soluble = Mathf.Min(v.soda, C.sodaSolubility * v.Volume);
            float reacted = Mathf.Min(C.k * v.acid / v.Volume * soluble * h,
                                      Mathf.Min(v.acid, v.soda));
            if (!cup && reacted > 0)
                T.waterShare = Mathf.Max(T.waterShare, v.water / v.Volume);
            v.acid -= reacted;
            v.soda -= reacted;
            gas += reacted;
        }

        v.rate = gas / h;
        return gas;
    }
}

public struct Finding {
    public string code;
    public Level level;
    public string text;
    public Finding(string code, Level level, string text) {
        this.code = code;
        this.level = level;
        this.text = text;
    }
}

public static class Evaluator {
    public static string Verdict(BenchChem b) {
        if (b.T.caco3FromSoda > .2f && b.T.peakGasCloud < .25f)
            return "Kết quả không hợp lệ";
        if (b.T.peakGasCloud >= .6f) return "Nhận biết được CO₂";
        if (b.T.peakGasCloud >= .25f) return "Hiện tượng chưa rõ";
        return "Chưa nhận biết được CO₂";
    }

    public static List<Finding> Run(BenchChem b) {
        var t = b.T;
        var c = b.C;
        var list = new List<Finding>();
        void Add(string code, Level level, string text) => list.Add(new Finding(code, level, text));
        Level LossLevel() => t.peakGasCloud < .25f ? Level.Wrong : Level.Reduced;

        if (t.caco3FromSoda > .2f)
            Add("FALSE_POSITIVE", Level.Wrong, "Cốc đục do bột gặp nước vôi");
        if (t.packets == 0)
            Add("NO_PACKET", Level.Wrong, "Chưa thả baking soda vào bình");
        if (t.packets > 0 && t.co2FlaskMade < .5f) {
            bool control = b.Flask.water > 0 && b.Flask.vinegar < .5f && b.Flask.lime < .5f;
            bool early = b.Flask.acid > .5f && b.Flask.soda + b.Flask.pendingSoda > .5f;
            string note = early ? "Chưa chờ phản ứng tạo đủ khí" :
                b.Flask.vinegar >= .5f ? "Không đủ axit để sinh khí" :
                "Không sinh khí vì bình thiếu giấm";
            Add("NO_GAS", control ? Level.Control : early ? Level.Reduced : Level.Wrong, note);
        }
        if (t.limeAdded < .1f)
            Add("NO_LIME", Level.Wrong, "Cốc chưa có nước vôi trong");
        if (t.limeInFlask > .1f)
            Add("LIME_IN_FLASK", Level.Wrong, "Nước vôi bị rót nhầm vào bình");
        if (t.limeAdded > 0 && t.limeNeutralized >= .3f * t.limeAdded)
            Add("LIME_SPOILED", Level.Wrong, "Giấm đã trung hòa nước vôi");
        if (t.co2FlaskMade > 1 && !t.tubeEver)
            Add("NO_TUBE", Level.Wrong, "Chưa lắp ống, khí thoát ra ngoài");
        if (t.co2FlaskMade > 1 && t.tipDry >= .3f * t.co2FlaskMade)
            Add("TIP_DRY", LossLevel(), "Đầu ống chưa ngập trong dung dịch");
        if (t.tubeEver && t.co2FlaskMade > 1 && t.lostFlask >= .4f * t.co2FlaskMade)
            Add("GAS_LOST", LossLevel(), "Khí thoát khi bình còn mở");
        if (t.overCo2 && t.peakCloud - b.Cup.Cloud(c) >= .3f)
            Add("OVER_CO2", Level.Reduced, "CO₂ dư đã làm kết tủa tan bớt");
        if (t.packets > 0 && t.co2FlaskMade >= .5f && b.Flask.acid < .5f &&
            b.Flask.soda + b.Flask.pendingSoda >= .2f * t.packets * c.packet)
            Add("ACID_SHORT", Level.Reduced, "Thiếu giấm, baking soda còn dư");
        if (t.co2FlaskMade >= .5f && t.waterShare >= .4f)
            Add("DILUTED", Level.Reduced, "Giấm pha loãng nên sủi chậm");
        if (t.cupWaterShare >= .4f && b.Cup.lime > .5f)
            Add("LIME_DILUTED", Level.Reduced, "Nước vôi loãng, ít kết tủa hơn");
        if (t.spilled >= 5)
            Add("SPILL", Level.Reduced, "Rót quá đầy, dung dịch bị tràn");
        if (list.Count == 0 && t.peakGasCloud < .6f) {
            if (b.Flask.Packets == 0 || b.Cup.lime < .5f)
                Add("EMPTY", Level.Reduced, "Đã đổ bỏ một phần chất cần dùng");
            else if (b.Flask.rate > 0 && b.Tube && b.Submerged && b.Cup.caoh2 > 0)
                Add("TOO_SOON", Level.Reduced, "Kết thúc khi khí còn đang sục");
            else
                Add("WEAK", Level.Reduced, "Ít kết tủa trong cốc");
        }

        // Stable ordering keeps the most useful three observations for the result card.
        var ranked = new List<Finding>();
        foreach (Level level in new[] { Level.Wrong, Level.Reduced, Level.Control })
            foreach (var finding in list)
                if (finding.level == level && ranked.Count < 3) ranked.Add(finding);
        return ranked;
    }
}
}
