using UnityEngine;
using System;
using Object=UnityEngine.Object;

namespace Lab26110 {
// Short, local sounds. No microphone, network or external audio files.
public sealed class BenchAudio {
    const int Rate=24000;
    const float Tau=2*Mathf.PI;
    readonly AudioClip pour,bubbles,glass,cork,paper;
    readonly AudioSource stream,gas,contact;
    readonly System.Random rng=new System.Random(26110);
    ToolType selected;
    LabRun active;
    bool tube;
    int packets;
    public bool Muted {get;private set;}
    public BenchAudio(GameObject host,bool silentTest){
        pour=Water(false);bubbles=Water(true);
        glass=Impact(1150,.24f,.05f);
        cork=Impact(182,.13f,.48f);
        paper=Impact(355,.14f,.82f);
        AudioSource Channel(bool loop,AudioClip clip){
            var s=host.AddComponent<AudioSource>();
            s.playOnAwake=false;s.mute=silentTest;s.volume=loop?0:1;s.loop=loop;s.spatialBlend=0;s.clip=clip;
            return s;
        }
        stream=Channel(true,pour);
        gas=Channel(true,bubbles);
        contact=Channel(false,null);
    }
    public void Toggle(){
        Muted=!Muted;
        if(Muted){stream.Stop();gas.Stop();contact.Stop();}
        else contact.PlayOneShot(glass,.18f);
    }
    public void Dispose(){
        foreach(var c in new[]{pour,bubbles,glass,cork,paper})Object.Destroy(c);
    }
    float Noise()=>(float)(rng.NextDouble()*2-1);
    static AudioClip Sample(string key,float[] data){
        float max=.001f;
        for(int i=0;i<data.Length;i++)max=Mathf.Max(max,Mathf.Abs(data[i]));
        for(int i=0;i<data.Length;i++){
            float edge=Mathf.Min(i,data.Length-1-i);
            data[i]*=.73f/max*Mathf.Clamp01(edge/65);
        }
        var sound=AudioClip.Create(key,data.Length,1,Rate,false);
        sound.SetData(data,0);return sound;
    }
    AudioClip Impact(float hz,float seconds,float noise){
        var a=new float[(int)(seconds*Rate)];
        for(int i=0;i<a.Length;i++){
            float t=i/(float)Rate,x=t*hz*Tau;
            a[i]=Mathf.Exp(-t*6/seconds)*((1-noise)*(Mathf.Sin(x)+.46f*Mathf.Sin(2.56f*x)+.19f*Mathf.Sin(4.13f*x))+noise*Noise());
        }
        return Sample("Chạm dụng cụ",a);
    }
    AudioClip Water(bool fizz){
        var a=new float[Rate*2];
        float low=0;
        for(int i=0;i<a.Length;i++){
            low=Mathf.Lerp(low,Noise(),.28f);
            a[i]=low*(fizz?.19f:.42f);
        }
        int count=fizz?84:442;
        for(int j=0;j<count;j++){
            int at=rng.Next(a.Length);
            float hz=fizz?rng.Next(420,1670):rng.Next(530,3240);
            float life=fizz?.014f:.006f;
            float amp=(fizz?.6f:.18f)*(float)rng.NextDouble();
            for(int i=0;i<Rate*life*4;i++){
                float t=i/(float)Rate;
                a[(at+i)%a.Length]+=amp*Mathf.Sin(Tau*hz*t*(1+4*t))*Mathf.Exp(-t/life)*Mathf.Min(1,t*1300);
            }
        }
        return Sample(fizz?"Sủi bọt":"Rót dung dịch",a);
    }
    static void Mix(AudioSource voice,float volume,float pitch){
        voice.pitch=pitch;
        voice.volume=Mathf.MoveTowards(voice.volume,volume,Time.unscaledDeltaTime*3);
        if(volume>0 && !voice.isPlaying)voice.Play();
        if(volume<=0 && voice.volume<=0 && voice.isPlaying)voice.Stop();
    }
    public void Tick(LabRun r,bool paused){
        if(active!=r){active=r;selected=ToolType.None;tube=false;packets=0;}
        if(paused || Muted || !r.Tracked){
            stream.Stop();gas.Stop();contact.Stop();return;
        }
        if(r.Selected!=selected && r.Selected!=ToolType.None)
            contact.PlayOneShot(r.Selected==ToolType.Soda?paper:glass,.17f);
        if(!tube && r.Chem.Tube)contact.PlayOneShot(cork,.32f);
        int currentPackets=r.Chem.T.packets+r.Chem.T.packetsCup;
        if(currentPackets>packets)contact.PlayOneShot(paper,.17f);
        selected=r.Selected;tube=r.Chem.Tube;packets=currentPackets;
        bool pouring=LabRun.IsBottle(r.Motion) && r.Progress>.21f && r.Progress<.845f;
        Mix(stream,pouring?.28f*Mathf.Sqrt(r.Flow):0,.79f+.29f*r.Dispensed);
        float intensity=Mathf.Clamp01((r.Chem.Flask.rate+r.Chem.Cup.rate)/(r.Chem.C.packet/6f));
        Mix(gas,.24f*Mathf.Sqrt(intensity),tube?.89f:1.1f);
    }
}
}
