using UnityEngine;
using UnityEngine.UI;

namespace Lab26110 {
public sealed partial class HUDController {
    static readonly string[] actions={
        "Chạm chai giấm rồi chạm bình","Chạm chai nước vôi rồi chạm cốc","Chạm gói bột rồi chạm bình",
        "Chạm ống dẫn rồi chạm bình","Quan sát cốc nước vôi"};
    TouchSurface surface;
    Text hoverName;
    float trackWidth;
    int lastFocus=-1;
    public void CancelInput(){if(surface)surface.Cancel();}
    void Surface(){
        if(!surface){
            var bg=Box(0,0,Screen.width/scale,Screen.height/scale,"00000001",0,transform,true);
            bg.name="Chạm dụng cụ";bg.transform.SetAsFirstSibling();
            surface=bg.gameObject.AddComponent<TouchSurface>();surface.Bind(m);
        }
        var area=(RectTransform)surface.transform;
        area.sizeDelta=new Vector2(Screen.width/scale,Screen.height/scale);
        surface.gameObject.SetActive(m.Page==ScreenId.Lab && r.Tracked && m.Sheet==Overlay.None);
    }
    void Bench(){
        float y=h-(small?65:82);
        bool finish=m.HasStarted && !r.Guided;
        float modeWidth=small&&finish?126:158;
        Click(Plate(pad,y,modeWidth,46,23),()=>m.SetSheet(Overlay.Mode),"Chế độ");
        Pic("controls",pad+12,y+13,20,20,Mint);
        Label(r.Guided?"Hướng dẫn":"Tự làm",pad+34,y,modeWidth-57,46,14,White,true,C);
        Pic("miniDown",pad+modeWidth-25,y+15,16,16,Muted);
        if(finish)ButtonAt("Kết thúc",pad+modeWidth+8,y,small?90:116,46,m.FinishPractice,false);
        if(!m.Ar){
            float zoomWidth=small&&finish?70:98;
            float resetSize=small&&finish?38:46;
            float x=w-pad-zoomWidth-resetSize-6;
            float half=(zoomWidth-2)/2;
            Plate(x,y,zoomWidth,46,23,Hud,true);
            Click(Box(x,y,half,46,"FFFFFF01"),()=>m.Studio.ZoomBy(1/1.12f),"Thu nhỏ");
            Click(Box(x+half+2,y,half,46,"FFFFFF01"),()=>m.Studio.ZoomBy(1.12f),"Phóng to");
            Pic("sub",x+(half-20)/2,y+13,20,20);
            Box(x+half,y+14,1,18,Line);
            Pic("add",x+half+2+(half-20)/2,y+13,20,20);
            Icon("aim",x+zoomWidth+6,y+(46-resetSize)/2,()=>m.Studio.Reset(),"Đặt lại góc nhìn",resetSize);
        }
        if(r.Accepts && m.Sheet==Overlay.None){
            hintTag=RectNode(root,"Tên dụng cụ",0,0,128,35);
            Box(0,0,128,35,Deep,17,hintTag);
            hoverName=Label("",4,0,120,35,14,White,true,C,hintTag);
            lastFocus=-1;
        }
        float width=Mathf.Min(small?w-2*pad:412,418),x0=(w-width)/2;
        if(!r.Guided){
            if(!r.HasMotion && r.Selected==ToolType.None)return;
            float row=y-58;
            Plate(x0,row,width,50,22,Deep);
            prompt=Label("",x0+17,row+4,width-34,42,small?15:17,White,true,C);
            lastPrompt="";
            return;
        }

        float guideRow=small?y-86:y-15;
        Plate(x0,guideRow,width,72,25,Deep);
        float start=x0+23;
        int index=(int)r.Step-1;
        Label((index+1).ToString("00")+" / 05",start,guideRow+9,65,23,13,Mint,true);
        for(int i=0;i<5;i++)Box(start+68+i*22,guideRow+18,18,4,i<=index?Mint:Line,2);
        if(r.HasMotion || GuidedPartial() || r.Step==LabStep.Observe || r.Step==LabStep.ConnectTube){
            trackWidth=width-282;
            float right=x0+width-22;
            Box(right-trackWidth-56,guideRow+18,trackWidth,4,Line,2);
            progress=Box(right-trackWidth-56,guideRow+18,trackWidth,4,Mint,2).rectTransform;
            reading=Label("",right-54,guideRow+8,54,24,13,Muted,true,R);
        }
        prompt=Label("",start,guideRow+29,width-45,34,small?16:18,White,true);
        lastPrompt="";
    }

    bool GuidedPartial(){
        var b=r.Chem;
        return r.Step==LabStep.AddVinegar && b.Flask.vinegar>.01f && b.Flask.vinegar<b.C.vinegarDone
            || r.Step==LabStep.AddLimewater && b.Cup.lime>.01f && b.Cup.lime<b.C.limeDone;
    }

    float GuidedFraction(){
        var b=r.Chem;
        switch(r.Step){
            case LabStep.AddVinegar:return b.Flask.vinegar/b.C.vinegarDose;
            case LabStep.AddLimewater:return b.Cup.lime/b.C.limeDose;
            case LabStep.AddSoda:return r.Progress;
            case LabStep.ConnectTube:return r.HasMotion?r.Progress:
                (b.Flask.soda+b.Flask.pendingSoda)/(Mathf.Max(1,b.Flask.Packets)*b.C.packet);
            case LabStep.Observe:return Mathf.Min(r.Observed/6f,b.T.peakGasCloud/.6f);
            default:return 0;
        }
    }

    Text prompt;
    string lastPrompt;
    string ToolHint(BenchProps props){
        var t=r.Selected;
        if(r.Guided && !r.MayUse(t))return actions[(int)r.Step-1];
        if(props.Hover.HasValue && r.Chem.Tube && props.Hover!=ZoneType.Cup && t!=ToolType.Tube)
            return "Tháo nút trước";
        if(props.Held==ToolType.None){
            if(t==ToolType.Tube)return "Chạm bình để lắp ống";
            if(t==ToolType.Soda)return r.Guided?"Chạm bình để thả gói bột":"Chạm bình hoặc cốc để thả bột";
            if(!r.Guided)return "Chạm bình hoặc cốc để rót";
            return t==ToolType.Limewater?"Chạm cốc để rót nước vôi":"Chạm bình để rót giấm";
        }
        if(t==ToolType.Tube)return "Lắp nút vào miệng bình";
        if(LabRun.IsBottle(t)){
            if(props.Held!=ToolType.None && props.Hover.HasValue && r.MayApply(t,props.Hover.Value))
                return "Giữ để rót, nhả tay để dừng";
            if(!r.Guided)return "Đưa chai đến bình hoặc cốc rồi giữ";
            return t==ToolType.Limewater?"Đưa chai đến cốc rồi giữ":"Đưa chai đến bình rồi giữ";
        }
        return r.Guided?"Thả gói bột vào bình":"Thả gói bột vào bình hoặc cốc";
    }

    void LiveBench(){
        var props=m.Bench.Props;
        if(hintTag){
            var focus=props.Focus;
            bool show=focus!=ToolType.None && props.Held==ToolType.None && r.Selected==ToolType.None && r.Accepts;
            hintTag.gameObject.SetActive(show);
            if(show){
                if(lastFocus!=(int)focus){
                    lastFocus=(int)focus;hoverName.text=D.tools[lastFocus-1];
                }
                var screen=m.View.WorldToScreenPoint(props.Handle(focus));
                float left=Mathf.Clamp(screen.x/scale-ox-64,10,w-138);
                float high=Mathf.Clamp((Screen.height-screen.y)/scale-oy-(small?92:168),small?136:96,h-210);
                hintTag.anchoredPosition=new Vector2(left,-high);
            }
        }
        if(prompt){
            string text=r.Guided?actions[(int)r.Step-1]:"";
            if(r.HasMotion && props.Held==r.Motion && LabRun.IsBottle(r.Motion))text="Kéo lên để rót nhanh hơn";
            else if(r.HasMotion && LabRun.IsBottle(r.Motion))text="Đang rót "+D.tools[(int)r.Motion-1].ToLower();
            else if(r.HasMotion)text=D.titles[(int)r.Motion-1];
            else if(r.Selected!=ToolType.None)text=ToolHint(props);
            else if(r.Guided && GuidedPartial())text="Kéo chai để rót tiếp";
            if(text!=lastPrompt){lastPrompt=text;prompt.text=text;}
        }
        if(progress){
            float frac=Mathf.Clamp01(GuidedFraction());
            progress.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,frac*trackWidth);
            if(reading)reading.text=Mathf.RoundToInt(frac*100)+"%";
        }
    }
    void Scanner(){
        Box(-ox,-oy,Screen.width/scale,Screen.height/scale,"06151C44");
        float width=Mathf.Min(w-60,(h-336)*1.28f);
        float height=width*.748f,x=(w-width)/2,y=(h-height)/2-(small?14:36);
        for(int i=0;i<4;i++){
            bool right=i%2==1,below=i>1;
            Box(x+(right?width-36:0),y+(below?height-4:0),36,4,Mint,2);
            Box(x+(right?width-4:0),y+(below?height-36:0),4,36,Mint,2);
        }
        float tw=Mathf.Min(426,w-32);
        float sy=y+height+25,lx=(w-tw)/2;
        Plate(lx,sy,tw,88,23,Deep,true);
        Pic("marker",lx+14,sy+17,72,54);
        Label("Quét thẻ CO₂",lx+100,sy+9,tw-156,30,17,White,true);
        notice=Label("",lx+100,sy+37,tw-153,41,14,Muted);
        Icon("reset2",lx+tw-51,sy+24,m.RetryCamera,"Thử lại camera",40);
    }
}
}
