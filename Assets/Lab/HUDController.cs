using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using System.IO;
using System.Collections.Generic;
namespace Lab26110 {
public sealed partial class HUDController:MonoBehaviour {
    const string Ink="112D43",Muted="516879",Teal="006E66",Mint="6EF7CE",Soft="DCF5EE",Bg="F4F8FA",Card="FFFFFF",Navy="0B2D43",Hud="0A2339F2",Dim="AAC4D3",Gold="FFCE73",Red="AC392A",Rule="DCE7EB";
    const TextAnchor C=TextAnchor.MiddleCenter,L=TextAnchor.MiddleLeft,R=TextAnchor.MiddleRight;
    LabManager m; StepContent D=>m.content; LabRun r=>m.Run;
    Font bold,regular;
    Canvas canvas;
    RectTransform root,baseUi;
    float h,ox,oy;
    Rect safe;
    Vector2Int pixels;
    Text toast;
    static readonly Dictionary<int,Sprite> sprites=new Dictionary<int,Sprite>();
    static Color Col(string color){ColorUtility.TryParseHtmlString("#"+color,out Color c);return c;}
    public void Init(LabManager manager){
        m=manager;
        canvas=GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=200;
        regular=Resources.Load<Font>("Art/BeVietnamPro-Medium"); bold=Resources.Load<Font>("Art/BeVietnamPro-Bold");
        Reflow();
    }
    public bool Reflow(){
        if(safe==Screen.safeArea && pixels.x==Screen.width && pixels.y==Screen.height)return false;
        safe=Screen.safeArea;if(safe.width<2||safe.height<2)safe=new Rect(0,0,Screen.width,Screen.height);
        pixels=new Vector2Int(Screen.width,Screen.height);
        float scale=Mathf.Min(safe.width/400,safe.height/732);
        canvas.scaleFactor=Mathf.Max(.1f,scale);
        h=Mathf.Min(940,safe.height/scale);
        ox=(safe.center.x/scale)-200;oy=(Screen.height-safe.center.y)/scale-h/2;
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
    Text Label(string text,float x,float y,float w,float ht,int size=15,string color=Ink,bool heavy=false,TextAnchor align=L,Transform p=null){
        var t=RectNode(p?p:root,"Text",x,y,w,ht).gameObject.AddComponent<Text>();
        t.font=heavy?bold:regular;t.text=text;t.color=Col(color);t.alignment=align;t.raycastTarget=false;
        t.supportRichText=false;t.fontSize=size;t.lineSpacing=1.03f;
        t.resizeTextForBestFit=true;t.resizeTextMinSize=Mathf.Max(9,size-4);t.resizeTextMaxSize=size;
        t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;return t;
    }
    RawImage Pic(string id,float x,float y,float w,float ht,string tint=Card,Transform p=null){
        var a=RectNode(p?p:root,id,x,y,w,ht).gameObject.AddComponent<RawImage>();
        a.texture=id=="marker"?m.targetImage:Resources.Load<Texture2D>("Art/"+id);
        a.color=Col(tint);a.raycastTarget=false;return a;
    }
    Button Click(Image im,Action action,string key){
        im.raycastTarget=true;im.name=key;
        var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;b.onClick.AddListener(()=>action());
        var c=b.colors;c.highlightedColor=Color.white;c.pressedColor=new Color(.78f,.88f,.86f);b.colors=c;
        var nav=b.navigation;nav.mode=Navigation.Mode.None;b.navigation=nav;return b;
    }
    void Icon(string id,float x,float y,Action action,bool dark=false){
        var img=Box(x,y,42,42,dark?"25455A":Card,13);
        Click(img,action,id);Pic(id,x+9,y+9,24,24,dark?Card:Ink);
    }
    void ActionButton(string label,float y,Action action,string icon="go",bool light=false,float x=20,float w=360){
        Click(Box(x,y,w,54,light?Soft:Teal,16),action,label);
        string tint=light?Teal:Card;
        Label(label,x+14,y,w-28,54,17,tint,true,C);
        if(icon!="")Pic(icon,x+w-43,y+15,24,24,tint);
    }
    void Link(string label,float x,float y,float w,Action act,string color=Teal){
        Click(Box(x,y,w,44,"FFFFFF01",10),act,label);Label(label,x,y,w,44,15,color,true,C);
    }
    void Header(string section,string title){
        Icon("back",20,13,m.Back);Label(section,76,13,252,42,14,Teal,true);
        Icon("home",338,13,()=>m.Go(ScreenId.Library));
        Label(title,20,68,360,49,28,Ink,true);
    }
    void Bullet(int n,string text,float y){
        Box(24,y+5,29,29,Soft,14); Label(n.ToString(),24,y+5,29,29,14,Teal,true,C);
        Label(text,66,y-3,305,47,15,Ink);
    }
    void Formula(int index,float y,bool dark=false){
        Box(20,y,360,95,dark?"1B4056":Card,16);
        Label(index==0?"01    Tạo khí trong bình":"02    Nhận biết khí trong cốc",36,y+9,330,24,14,dark?Mint:Teal,true);
        string text=index==0?D.equations[0].Replace(" → ","\n→ "):D.equations[1];
        Label(text,36,y+33,328,55,17,dark?Card:Ink,true);
    }
    public void Render(){
        if(baseUi){baseUi.gameObject.SetActive(false);Destroy(baseUi.gameObject);}
        float w=Screen.width/canvas.scaleFactor,hh=Screen.height/canvas.scaleFactor;
        baseUi=RectNode(transform,"Screen",0,0,w,hh);
        root=RectNode(baseUi,m.Page.ToString(),ox,oy,400,h);
        ClearRefs();
        if(m.Page!=ScreenId.Lab){
            var bg=Box(0,0,w,hh,Bg,0,baseUi);bg.transform.SetAsFirstSibling();
        }
        switch(m.Page){
            case ScreenId.Library:Library();break;
            case ScreenId.Lesson:Lesson();break;
            case ScreenId.Equipment:Equipment();break;
            case ScreenId.Mode:Mode();break;
            case ScreenId.Lab:Lab();break;
            case ScreenId.Results:Results();break;
            case ScreenId.Quiz:Test();break;
            case ScreenId.Score:Score();break;
            case ScreenId.History:History();break;
        }
        if(m.Sheet!=Overlay.None)Sheet();
        toast=null;Message(m.Feedback);
    }
    public void Message(string msg){
        if(toast){Destroy(toast.transform.parent.gameObject);toast=null;}
        if(string.IsNullOrEmpty(msg))return;
        float y=m.Page==ScreenId.Lab?h-225:h-145;
        var b=Box(24,y,352,56,"FFEBBD",15);
        toast=Label(msg,12,0,328,56,15,"663900",true,C,b.transform);
    }
    void Library(){
        Box(20,16,42,42,Navy,13);Pic("flask",27,23,28,28,Mint);
        Label("Lab Procedure Guide",74,16,245,42,18,Ink,true);Icon("history",338,16,()=>m.Go(ScreenId.History));
        float extra=h-732;
        Label("Thư viện thí nghiệm",20,87+extra*.12f,362,46,29,Ink,true);
        Label("Hóa học   /   Chất khí",21,136+extra*.12f,360,26,15,Muted);
        float y=182+extra*.22f;
        float height=222+extra*.27f;
        var top=Box(20,y,360,height,Navy,24);
        Click(top,()=>m.Go(ScreenId.Lesson),"Mở bài");
        Pic("bench",26,y+(height-201)/2,348,201);
        float cy=y+height+19;
        Box(20,cy,83,28,Soft,13);Label("BÀI  01",20,cy,83,28,13,Teal,true,C);
        Pic("clock",122,cy+4,20,20,Muted);Label("5–10 phút",148,cy,98,28,14,Muted);
        Pic("pin",276,cy+3,22,22,Teal);Label("AR + 3D",304,cy,76,28,14,Teal,true);
        Label("Điều chế và\nnhận biết CO₂",20,cy+40,358,90,32,Ink,true);
        Label("Làm thế nào để biết khí thoát ra khi giấm gặp baking soda là CO₂?",21,cy+135,356,58,16,Muted);
        ActionButton("Bắt đầu bài học",h-91,()=>m.Go(ScreenId.Lesson));
    }
    void Lesson(){
        Header("01   /   Bài học","Điều chế và nhận biết CO₂");
        Label("Sau bài học, bạn có thể",21,131,358,32,18,Teal,true);
        string[] lines={"Sắp xếp 5 bước và lắp đúng đường dẫn khí.","Viết hai phương trình tạo khí và kết tủa.","Giải thích hiện tượng sủi bọt và vẩn đục.","Phát hiện lỗi lắp ống và thất thoát khí."};
        for(int i=0;i<4;i++)Bullet(i+1,lines[i],176+i*49);
        float y=386+(h-732)*.30f;
        Formula(0,y);Formula(1,y+105);
        Label("Bọt khí cho thấy có khí sinh ra. Cần thêm thuốc thử để nhận biết khí đó.",24,y+212,350,56,15,Muted);
        ActionButton("Xem dụng cụ",h-76,()=>m.Go(ScreenId.Equipment));
    }
    void Equipment(){
        Header("02   /   Chuẩn bị","Dụng cụ và hóa chất");
        float dy=(h-732)*.35f;
        Box(20,128,360,160+dy,Navy,20);Pic("bench",70-dy*.6f,130,260+dy*1.2f,150+dy*.86f);
        Label("Bình tam giác",32,257+dy,138,28,13,Mint,true,C);
        Label("Cốc nước vôi",216,257+dy,159,28,13,Mint,true,C);
        string[] titles={"Giấm pha nước · CH₃COOH","Nước vôi trong · Ca(OH)₂","Baking soda · NaHCO₃","Nút và ống dẫn","Nước cất · H₂O"};
        string[] sub={"Cung cấp axit để tạo khí CO₂.","Thuốc thử để nhận biết CO₂.","Gói giấy giúp làm chậm phản ứng.","Đầu ống phải ngập trong nước vôi.","Mẫu đối chứng ở chế độ Tự làm."};
        for(int i=0;i<5;i++){
            float y=305+dy+i*(66+(h-732)*.08f);
            Box(20,y,49,49,Navy,14);Pic("t"+(i+1),26,y+6,37,37);
            Label(titles[i],83,y-3,296,26,16,Ink,true);
            Label(sub[i],83,y+23,296,26,14,Muted);
        }
        ActionButton("Chọn chế độ",h-76,()=>m.Go(ScreenId.Mode));
    }
    void Mode(){
        Header("03   /   Thực hành","Chọn cách thực hành");
        Label("CHẾ ĐỘ",21,133,355,25,13,Teal,true);
        for(int i=0;i<2;i++){
            int n=i;bool on=(int)m.Mode==i; float y=168+i*112;
            string title=i==0?"Hướng dẫn":"Tự làm";
            Click(Box(20,y,360,101,on?Teal:Card,17),()=>m.Choose((LabMode)n),title);
            Pic(i==0?"guide":"bolt",35,y+19,30,30,on?Mint:Teal);
            Label(title,77,y+12,230,29,19,on?Card:Ink,true);
            Label(i==0?"Làm từng bước với ô gợi ý và mũi tên chỉ vị trí.":"Tự chọn dụng cụ, quan sát hậu quả và sửa lỗi.",77,y+41,256,49,15,on?Card:Muted);
            if(on)Pic("check",339,y+15,26,26,Mint);
        }
        float yy=408+(h-732)*.26f;
        Label("KHÔNG GIAN THỰC HÀNH",21,yy,350,25,13,Teal,true);
        for(int i=0;i<2;i++){
            bool ar=i==0,on=m.Ar==ar;float x=20+184*i;
            Click(Box(x,yy+36,176,61,on?Navy:Card,14),()=>m.Device(ar),ar?"Camera AR":"Bàn 3D");
            Pic(ar?"pin":"cube",x+14,yy+53,26,26,on?Mint:Teal);
            Label(ar?"Camera AR":"Bàn 3D",x+49,yy+36,124,61,16,on?Card:Ink,true);
        }
        if(m.Ar)Pic("marker",24,yy+121,98,73);
        Label(m.Ar?"Đặt thẻ in rộng 20 cm trên mặt phẳng đủ sáng. Cho phép camera khi được hỏi.":"Thực hành trên mô hình 3D cố định. Chế độ này hoạt động khi chưa có thẻ in hoặc camera.",m.Ar?135:23,yy+108,m.Ar?244:354,102,15,Muted);
        ActionButton(m.Ar?"Quét thẻ AR":"Mở bàn 3D",h-76,m.Begin,m.Ar?"pin":"cube");
    }
}
}
