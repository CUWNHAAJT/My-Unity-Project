#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using UnityEngine;

namespace Lab26110 {
// Matches the printed flask card locally. No camera frames are persisted or sent.
internal sealed class DesktopScanner {
    readonly StudioView studio;
    readonly Camera camera;
    readonly Transform bench;
    readonly Action<bool> changed;
    readonly CardMatcher matcher;
    WebCamTexture feed;
    Color32[] frame;
    bool visible;
    float lastFrame,nextSample,lastSeen;
    public string Note {get;private set;}="";
    public DesktopScanner(StudioView studio, Camera view, Transform bench, Texture2D target,Action<bool> changed){
        this.studio=studio; camera=view; this.bench=bench; this.changed=changed;
        matcher=new CardMatcher(target);
    }
    public void Open(){
        try {
            if(WebCamTexture.devices.Length==0){Note="Chưa tìm thấy webcam.";return;}
            feed=new WebCamTexture(1280,720,30);
            Note="Đang mở webcam…";
            lastFrame=Time.realtimeSinceStartup;
            feed.Play();
        }catch(Exception e){Failed(e);}
    }
    void Failed(Exception e){
        Debug.LogWarning("Webcam: "+e.Message);
        Note="Kiểm tra quyền camera rồi thử lại.";
        Close();
        studio.ShowRoom();
        changed(false);
    }
    public void Close(){
        visible=false;
        if(!feed)return;
        if(feed.isPlaying)feed.Stop();
        UnityEngine.Object.Destroy(feed);
        feed=null;
    }
    public void Tick(){
        if(!feed)return;
        try {
            float now=Time.realtimeSinceStartup;
            if(visible && now-lastSeen>.38f){visible=false;changed(false);}
            if(!feed.didUpdateThisFrame || feed.width<32){
                if(now-lastFrame>5)Note="Không có hình. Kiểm tra webcam.";
                return;
            }
            lastFrame=now;
            if(now<nextSample)return;
            nextSample=now+.06f;
            int width=feed.width, height=feed.height;
            bool flip=feed.videoVerticallyMirrored;
            if(!studio.InCamera || frame==null || frame.Length!=width*height){
                studio.ShowCamera(feed,flip);
                frame=new Color32[width*height];
            }
            Note="Đưa thẻ vào khung hình";
            feed.GetPixels32(frame);
            TrackFrame(frame,width,height,flip,now);
        }catch(Exception e){Failed(e);}
    }
    internal void TrackFrame(Color32[] source,int width,int height,bool flip,float now){
            if(!matcher.Find(source,width,height,flip))return;
            Vector3 ViewPoint(Vector2 p){
                float crop=camera.aspect*height/width;
                return camera.ViewportToWorldPoint(new Vector3((p.x-.5f)/Mathf.Min(1,crop)+.5f,
                    (p.y-.5f)/Mathf.Min(1,1/crop)+.5f,1));
            }
            Vector3 bl=ViewPoint(matcher.BL), br=ViewPoint(matcher.BR), tl=ViewPoint(matcher.TL), tr=ViewPoint(matcher.TR);
            Vector3 dx=(br-bl+tr-tl)*.5f;
            Vector3 dy=(tl-bl+tr-br)*.5f;
            float depth=Mathf.Clamp(.20f/Mathf.Max(dx.magnitude,.035f),.18f,2.5f);
            Vector3 pos=((bl+br)*.5f+dy*.5f)*depth;
            if(Mathf.Abs(camera.WorldToViewportPoint(pos).x-.5f)>.56f)return;
            float tilt=Mathf.Asin(Mathf.Clamp(dy.magnitude/(dx.magnitude*.746f),.2f,.78f))*Mathf.Rad2Deg;
            Quaternion pose=Quaternion.AngleAxis(Mathf.Atan2(dx.y,dx.x)*Mathf.Rad2Deg,Vector3.forward)*Quaternion.Euler(-tilt,0,0);
            pos+=pose*Vector3.forward*LabBench.CardOffset;
            bench.localScale=Vector3.one*LabBench.CardScale;
            float weight=visible?Mathf.Clamp01(1-Mathf.Exp(-12*(now-lastSeen))):1;
            bench.SetPositionAndRotation(Vector3.Lerp(bench.position,pos,weight),Quaternion.Slerp(bench.rotation,pose,weight));
            lastSeen=now;
            if(!visible){visible=true;changed(true);}
    }
}
// A coarse connected component identifies candidate quadrilaterals. Correlation of
// the colour pattern inside each candidate rejects plain yellow backgrounds.
internal sealed class CardMatcher {
    public Vector2 BL,BR,TR,TL;
    const int Columns=24,Rows=18;
    readonly Vector3[] pattern=new Vector3[Columns*Rows];
    readonly Vector2[] corner=new Vector2[4];
    byte[] mask;
    int[] queue;
    public CardMatcher(Texture2D target){
        var pixels=target.GetPixels32();
        var mean=Vector3.zero;
        for(int i=0;i<pattern.Length;i++){
            pattern[i]=Patch(pixels,target.width,target.height,(i%Columns+.5f)/Columns,(i/Columns+.5f)/Rows,false,
                target.width/(Columns*4),target.height/(Rows*4));
            mean+=pattern[i];
        }
        mean/=pattern.Length;
        float length=0;
        for(int i=0;i<pattern.Length;i++){
            pattern[i]-=mean;
            length+=pattern[i].sqrMagnitude;
        }
        for(int i=0;i<pattern.Length;i++)pattern[i]/=Mathf.Sqrt(Mathf.Max(.001f,length));
    }
    static Vector3 Patch(Color32[] frame,int w,int h,float u,float v,bool flip,int sx,int sy){
        int x=Mathf.Clamp((int)(u*w),sx,w-sx-1);
        int y=Mathf.Clamp((int)((flip?1-v:v)*h),sy,h-sy-1);
        Vector3 value=Vector3.zero;
        for(int row=-1;row<=1;row++)
            for(int col=-1;col<=1;col++){
                var c=frame[(y+row*sy)*w+x+col*sx];
                value+=new Vector3(c.r-c.b,c.g-c.b,(c.r+c.g+c.b)*.22f);
            }
        return value/9;
    }
    float Score(Color32[] frame,int w,int h,bool flip,Vector2 bl,Vector2 br,Vector2 tr,Vector2 tl){
        int sx=Mathf.Max(1,(int)((br-bl).magnitude*w/(Columns*4)));
        int sy=Mathf.Max(1,(int)((tl-bl).magnitude*h/(Rows*4)));
        float energy=0,agreement=0;
        Vector3 mean=Vector3.zero;
        for(int i=0;i<pattern.Length;i++){
            float u=(i%Columns+.5f)/Columns,v=(i/Columns+.5f)/Rows;
            Vector2 p=Vector2.Lerp(Vector2.Lerp(bl,br,u),Vector2.Lerp(tl,tr,u),v);
            Vector3 c=Patch(frame,w,h,p.x,p.y,flip,sx,sy);
            energy+=c.sqrMagnitude;
            mean+=c;
            agreement+=Vector3.Dot(c,pattern[i]);
        }
        float variance=energy-mean.sqrMagnitude/pattern.Length;
        return variance>pattern.Length*400?agreement/Mathf.Sqrt(variance):0;
    }
    public bool Find(Color32[] frame,int w,int h,bool flip){
        if(w<80||h<60||frame.Length<w*h)return false;
        int stride=Mathf.Max(2,Mathf.Max(w,h)/208);
        int cols=w/stride,rows=h/stride;
        if(mask==null || mask.Length!=cols*rows){
            mask=new byte[cols*rows];queue=new int[mask.Length];
        }
        for(int y=0;y<rows;y++)for(int x=0;x<cols;x++){
            int py=y*stride+stride/2;
            Color32 c=frame[(flip?h-1-py:py)*w+x*stride+stride/2];
            mask[y*cols+x]=(byte)(c.r>75 && c.g>c.b*1.2f && c.r>c.b*1.4f &&
                c.g>c.r*.49f && c.r>c.g*.94f?1:0);
        }
        float best=.48f;
        bool seen=false;
        for(int k=0;k<mask.Length;k++){
            if(mask[k]==0)continue;
            int read=0,tail=0;
            void Add(int at){
                if(mask[at]==0)return;
                mask[at]=0;
                queue[tail++]=at;
            }
            Add(k);
            int minS=int.MaxValue,maxS=int.MinValue,minD=int.MaxValue,maxD=int.MinValue;
            while(read<tail){
                int at=queue[read++],x=at%cols,y=at/cols;
                Vector2 uv=new Vector2((x+.5f)*stride/w,(y+.5f)*stride/h);
                if(x+y<minS){minS=x+y;corner[0]=uv;}
                if(x-y>maxD){maxD=x-y;corner[1]=uv;}
                if(x+y>maxS){maxS=x+y;corner[2]=uv;}
                if(x-y<minD){minD=x-y;corner[3]=uv;}
                for(int row=Math.Max(0,y-1);row<=Math.Min(rows-1,y+1);row++)
                    for(int col=Math.Max(x-1,0);col<=Math.Min(cols-1,x+1);col++)Add(row*cols+col);
            }
            if(tail<Math.Max(100,cols*rows/115))continue;
            for(int i=0;i<4;i++){
                Vector2 bl=corner[i],br=corner[(i+1)%4],tr=corner[(i+2)%4],tl=corner[(i+3)%4];
                float wide=Vector2.Scale(br-bl,new Vector2(w,h)).magnitude;
                float high=Vector2.Scale(tl-bl,new Vector2(w,h)).magnitude;
                if(wide<40 || high<wide*.27f || high>wide*1.11f)continue;
                float score=Score(frame,w,h,flip,bl,br,tr,tl);
                if(score<=best)continue;
                BL=bl;BR=br;TR=tr;TL=tl;best=score;seen=true;
            }
        }
        return seen;
    }
}
}
#endif
