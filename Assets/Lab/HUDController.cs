using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

namespace Lab26110 {
public sealed partial class HUDController:MonoBehaviour {
    const string Ink="132519",White="F7FAF7",Mint="C3FA88",Muted="C0D2D4",Hud="0A1B20EE",Deep="0A171BFA",Glass="0B2026DC",Line="DCF6FA34",Soft="D7F4FF14",Red="FFAB94";
    const TextAnchor C=TextAnchor.MiddleCenter,L=TextAnchor.MiddleLeft,R=TextAnchor.MiddleRight;
    LabManager m;
    StepContent D=>m.content;
    LabRun r=>m.Run;
    Font bold,regular;
    Canvas canvas;
    RectTransform root,hintTag,toast,ghost;
    float h,w,scale,ox,oy;
    bool small=>w<885;
    float pad=>small?16:32;
    float top=>small?14:26;
    Rect safe;
    Vector2Int pixels;
    Text timer,notice,reading;
    RectTransform progress;
    int lastSecond;
    static readonly Dictionary<int,Sprite> sprites=new Dictionary<int,Sprite>();
    static Color Col(string color){ColorUtility.TryParseHtmlString("#"+color,out Color c);return c;}
    public void Init(LabManager manager){
        m=manager;
        canvas=GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=200;
        canvas.pixelPerfect=true;
        regular=Resources.Load<Font>("Art/BeVietnamPro-Medium"); bold=Resources.Load<Font>("Art/BeVietnamPro-Bold");
        Reflow();
    }
    public bool Reflow(){
        if(safe==Screen.safeArea && pixels.x==Screen.width && pixels.y==Screen.height)return false;
        safe=Screen.safeArea;if(safe.width<2||safe.height<2)safe=new Rect(0,0,Screen.width,Screen.height);
        pixels=new Vector2Int(Screen.width,Screen.height);
        float aspect=safe.width/safe.height;
        scale=Mathf.Max(.1f,Mathf.Min(safe.width/(aspect>=1.25f?940:390),safe.height/720));
        canvas.scaleFactor=scale;
        w=safe.width/scale;
        h=safe.height/scale;
        ox=safe.xMin/scale;
        oy=(Screen.height-safe.yMax)/scale;
        return true;
    }
    static Sprite Corner(int rad){
        if(sprites.TryGetValue(rad,out var s) && s)return s;
        int side=rad*2+4;
        var t=new Texture2D(side,side,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
        for(int y=0;y<side;y++)for(int x=0;x<side;x++){
            float dx=Mathf.Max(rad-Mathf.Min(x,side-1-x)-.5f,0),dy=Mathf.Max(rad-Mathf.Min(y,side-1-y)-.5f,0);
            t.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(rad+.45f-Mathf.Sqrt(dx*dx+dy*dy))));
        }
        t.Apply(false,true);
        return sprites[rad]=Sprite.Create(t,new Rect(0,0,side,side),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,Vector4.one*rad);
    }
    static RectTransform RectNode(Transform parent,string name,float x,float y,float w,float hh){
        var g=new GameObject(name,typeof(RectTransform));var a=(RectTransform)g.transform;
        a.SetParent(parent,false);a.anchorMin=a.anchorMax=a.pivot=new Vector2(0,1);
        a.anchoredPosition=new Vector2(x,-y);a.sizeDelta=new Vector2(w,hh);return a;
    }
    Image Box(float x,float y,float w,float ht,string color,int radius=0,Transform p=null,bool block=false){
        var rect=RectNode(p?p:root,"Panel",x,y,w,ht);
        var im=rect.gameObject.AddComponent<Image>();im.color=Col(color);im.raycastTarget=block;
        if(radius>0){im.sprite=Corner(radius);im.type=Image.Type.Sliced;}
        return im;
    }
    Text Label(string text,float x,float y,float w,float ht,int size=15,string color=White,bool heavy=false,TextAnchor align=L,Transform p=null){
        var t=RectNode(p?p:root,"Text",x,y,w,ht).gameObject.AddComponent<Text>();
        t.font=heavy?bold:regular;t.text=text;t.color=Col(color);t.alignment=align;t.raycastTarget=false;
        t.supportRichText=false;t.fontSize=size;t.lineSpacing=1.03f;
        t.resizeTextForBestFit=true;t.resizeTextMinSize=Mathf.Max(9,size-4);t.resizeTextMaxSize=size;
        t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;return t;
    }
    RawImage Pic(string id,float x,float y,float w,float ht,string tint=White,Transform p=null){
        var a=RectNode(p?p:root,id,x,y,w,ht).gameObject.AddComponent<RawImage>();
        a.texture=id=="marker"?m.targetImage:Resources.Load<Texture2D>("Art/s_"+id);
        a.color=Col(tint);a.raycastTarget=false;return a;
    }
    Button Click(Image im,Action action,string key){
        im.raycastTarget=true;im.name=key;
        var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;b.onClick.AddListener(()=>action());
        var c=b.colors;c.highlightedColor=new Color(1.13f,1.14f,1.06f);c.pressedColor=new Color(.78f,.88f,.86f);b.colors=c;
        var nav=b.navigation;nav.mode=Navigation.Mode.None;b.navigation=nav;return b;
    }

    Image Plate(float x,float y,float width,float height,int radius,string face=Glass,bool block=false){
        Box(x,y+4,width,height,"020D1126",radius);
        Box(x,y,width,height,Line,radius);
        return Box(x+1,y+1,width-2,height-2,face,radius-1,null,block);
    }
    RectTransform tip;
    StudioHover hot;
    public void ClearTooltip(StudioHover owner){
        if(hot!=owner)return;
        if(tip)Destroy(tip.gameObject);
        hot=null;tip=null;
    }
    public void Tooltip(StudioHover owner,string text){
        ClearTooltip(hot);
        if(m.Sheet!=Overlay.None || m.Page!=ScreenId.Lab)return;
        var a=(RectTransform)owner.transform;
        Vector2 center=a.anchoredPosition+new Vector2(a.sizeDelta.x*.5f,-a.sizeDelta.y*.5f);
        float wide=26+text.Length*7.8f;
        hot=owner;
        tip=RectNode(root,"Tooltip",Mathf.Clamp(center.x-wide/2,10,w-wide-10),-center.y+(center.y<-h*.5f?-67:34),wide,34);
        Box(0,0,wide,34,Deep,13,tip);
        Label(text,4,0,wide-8,34,13,White,false,C,tip);
    }
    void Icon(string id,float x,float y,Action action,string key,float size=44){
        var button=Click(Plate(x,y,size,size,(int)size/2),action,key);
        var sprite=Pic(id,x+(size-21)/2,y+(size-21)/2,21,21);
        button.gameObject.AddComponent<StudioHover>().Bind(this,sprite.rectTransform,key,1.5f);
    }
    void ButtonAt(string label,float x,float y,float width,float height,Action action,bool primary=true,string key=null){
        var bg=Box(x,y,width,height,primary?Mint:"25383E",Mathf.Min(17,(int)height/2));
        Click(bg,action,key??label);
        Label(label,x+6,y,width-12,height,15,primary?Ink:White,true,C);
    }
    void Space(bool ar,float x,float y){
        bool selected=m.Ar==ar;
        string title=ar?"Quét AR":"Bàn 3D";
        string tint=selected?Ink:White;
        Click(Box(x,y,126,42,selected?Mint:"00000001",21),()=>m.Device(ar),title);
        Pic(ar?"scan":"in3d",x+19,y+10,22,22,tint);
        Label(title,x+49,y,76,42,15,tint,true);
    }
    void Header(){
        if(m.Ar && m.Page==ScreenId.Lab){
            Box(pad-6,top-1,small?230:204,52,Glass,23);
            if(!small)Box(w-pad-267,top,101,48,Glass,21);
        }
        Pic("mark",pad,top+4,40,40);
        Label("CO₂ Studio",pad+46,top,150,48,small?18:23,White,true);
        if(m.Page!=ScreenId.Lab)return;
        var y=small?top+61:top;
        Plate(w/2-132,y,264,52,26,Deep,true);
        Space(false,w/2-127,y+5);
        Space(true,w/2+1,y+5);
        float size=small?38:44;
        float x=w-pad-size;
        float row=top+(48-size)/2;
        Icon("about",x,row,()=>m.SetSheet(Overlay.Theory),"Thông tin",size);
        Icon("clock2",x-=size+8,row,()=>m.SetSheet(Overlay.History),"Lịch sử",size);
        Icon("reset2",x-=size+8,row,()=>m.SetSheet(Overlay.Reset),"Làm lại",size);
        if(small)x=pad+159;
        else x-=100;
        if(!small)Pic("sand",x,top+15,18,18,Muted);
        timer=Label("00:00",x+(small?0:22),top,small?64:68,48,small?14:16,White,true,C);
    }
    public void Render(){
        if(root){root.gameObject.SetActive(false);Destroy(root.gameObject);}
        root=RectNode(transform,"Studio",ox,oy,w,h);
        timer=notice=reading=null;
        progress=hintTag=ghost=toast=tip=null;
        hot=null;
        lastSecond=-1;
        if(m.Page==ScreenId.Lab){
            if(r.Tracked && r.Check<0 && r.Fault=="")Surface();
            if(!r.Tracked)Scanner();
            else if(r.Check>=0)Checkpoint();
            else if(r.Fault!="")Fault();
            else Bench();
        }
        Header();
        if(m.Page!=ScreenId.Lab)Summary();
        if(m.Sheet!=Overlay.None)Sheet();
        if(m.Feedback.Length>0)Message(m.Feedback);
        Sync();
    }
    public void Message(string message){
        if(toast){toast.gameObject.SetActive(false);Destroy(toast.gameObject);toast=null;}
        if(message.Length==0)return;
        float width=Mathf.Min(w-24,Mathf.Max(178,34+message.Length*8));
        toast=RectNode(root,"Message",(w-width)/2,m.Sheet==Overlay.None?h-(small?222:187):h-82,width,44);
        Box(0,0,width,44,Deep,22,toast);
        Label(message,10,0,width-20,44,14,White,true,C,toast);
    }
    public static string TimeText(float t){
        int s=(int)t;
        return (s/60).ToString("00")+":"+(s%60).ToString("00");
    }
    public void Sync(){
        if(r==null)return;
        if(timer && (int)r.Seconds!=lastSecond){
            lastSecond=(int)r.Seconds;
            timer.text=TimeText(r.Seconds);
        }
        if(notice){
            string state=m.ScanNote;
            notice.text=string.IsNullOrEmpty(state)?"Đưa thẻ vào khung hình":state;
        }
        if(hintTag){
            Transform anchor=(r.Step==LabStep.AddLimewater || r.Step==LabStep.Observe)?m.Bench.Right:m.Bench.Mouth;
            Vector3 point=anchor==m.Bench.Right?anchor.TransformPoint(0,.058f,0):anchor.position;
            var screen=m.View.WorldToScreenPoint(point);
            float width=hintTag.sizeDelta.x;
            float left=Mathf.Clamp(screen.x/scale-ox-width/2,10,w-width-10);
            float high=Mathf.Clamp((Screen.height-screen.y)/scale-oy-84,small?138:98,h-246);
            hintTag.anchoredPosition=new Vector2(left,-high+Mathf.Sin(Time.unscaledTime*2.6f)*2);
            hintTag.gameObject.SetActive(screen.z>0 && !ghost);
        }
        if(progress){
            float frac=r.HasMotion?r.Progress:r.Step==LabStep.Observe?r.V.observed/6f:r.V.gas.remaining/D.total;
            progress.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,Mathf.Clamp01(frac)*132);
            if(reading)reading.text=r.Step==LabStep.ConnectTube && !r.HasMotion?"Khí còn "+Mathf.RoundToInt(frac*100)+"%":r.HasMotion?(r.Motion==ToolType.Water?"Rót nước cất":D.titles[(int)r.Motion-1]):"5 / 5   •   Quan sát";
        }
    }
}
}
