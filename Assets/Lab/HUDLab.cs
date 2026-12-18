using UnityEngine;
using UnityEngine.UI;

namespace Lab26110 {
public sealed partial class HUDController {
    static readonly string[] actions={
        "Kéo chai giấm vào bình tam giác","Kéo chai nước vôi vào cốc","Thả gói bột vào bình tam giác",
        "Kéo ống dẫn đến miệng bình","Quan sát cốc nước vôi"};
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
        surface.gameObject.SetActive(m.Page==ScreenId.Lab && r.Tracked && r.Fault=="" && m.Sheet==Overlay.None);
    }
    void Bench(){
        float y=h-(small?65:82);
        Click(Plate(pad,y,158,46,23),()=>m.SetSheet(Overlay.Mode),"Chế độ");
        Pic("controls",pad+15,y+13,20,20,Mint);
        Label(r.Guided?"Hướng dẫn":"Tự làm",pad+41,y,86,46,14,White,true,C);
        Pic("miniDown",pad+127,y+15,16,16,Muted);
        if(!m.Ar){
            float x=w-pad-150;
            Plate(x,y,98,46,23,Hud,true);
            Click(Box(x,y,48,46,"FFFFFF01"),()=>m.Studio.ZoomBy(1/1.12f),"Thu nhỏ");
            Click(Box(x+50,y,48,46,"FFFFFF01"),()=>m.Studio.ZoomBy(1.12f),"Phóng to");
            Pic("sub",x+14,y+13,20,20);
            Box(x+49,y+14,1,18,Line);
            Pic("add",x+64,y+13,20,20);
            Icon("aim",x+105,y,()=>m.Studio.Reset(),"Đặt lại góc nhìn",46);
        }
        if(r.Accepts && m.Sheet==Overlay.None){
            hintTag=RectNode(root,"Tên dụng cụ",0,0,128,35);
            Box(0,0,128,35,Deep,17,hintTag);
            hoverName=Label("",4,0,120,35,14,White,true,C,hintTag);
            lastFocus=-1;
        }
        bool observing=r.Step==LabStep.Observe;
        bool countdown=r.Step==LabStep.ConnectTube && !r.HasMotion;
        if(!r.Guided && !r.HasMotion && !observing && !countdown && r.Selected==ToolType.None && r.Partial==ToolType.None)return;
        float width=Mathf.Min(small?w-2*pad:412,418),x0=(w-width)/2;
        float row=small?y-86:y-15;
        Plate(x0,row,width,72,25,Deep);
        float start=x0+23;
        int index=(int)r.Step-1;
        Label((index+1).ToString("00")+" / 05",start,row+9,65,23,13,Mint,true);
        for(int i=0;i<5;i++)Box(start+68+i*22,row+18,18,4,i<=index?Mint:Line,2);
        if(r.HasMotion || observing || countdown || r.Partial!=ToolType.None){
            trackWidth=width-282;
            float right=x0+width-22;
            Box(right-trackWidth-56,row+18,trackWidth,4,Line,2);
            progress=Box(right-trackWidth-56,row+18,trackWidth,4,Mint,2).rectTransform;
            reading=Label("",right-54,row+8,54,24,13,Muted,true,R);
        }
        prompt=Label("",start,row+29,width-45,34,small?16:18,White,true);
        lastPrompt="";
    }
    Text prompt;
    string lastPrompt;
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
            string text=actions[(int)r.Step-1];
            if(r.HasMotion && props.Held==r.Motion && LabRun.IsBottle(r.Motion))text="Kéo lên để rót nhanh hơn";
            else if(r.HasMotion)text=r.Motion==ToolType.Water?"Đang rót nước cất":D.titles[(int)r.Motion-1];
            else if(r.Selected!=ToolType.None){
                if(!r.MayUse(r.Selected))text=actions[(int)r.Step-1];
                else if(props.Held!=ToolType.None){
                    if(LabRun.IsBottle(r.Selected))text=props.Hover.HasValue?"Giữ để rót, nhả tay để dừng":r.Selected==ToolType.Limewater?"Đưa chai đến cốc rồi giữ":"Đưa chai đến bình rồi giữ";
                    else text=r.Selected==ToolType.Tube?"Thả nút vào miệng bình":"Thả gói bột vào bình";
                }
                else text=r.Selected==ToolType.Limewater?"Chạm vào cốc để rót":r.Selected==ToolType.Tube?"Chạm miệng bình để lắp ống":r.Selected==ToolType.Soda?"Chạm vào bình để thả bột":"Chạm vào bình để rót";
            }else if(r.Partial!=ToolType.None)text="Kéo chai để rót tiếp";
            else if(!r.Guided && r.Step==LabStep.ConnectTube)text="Khí còn lại trong bình";
            if(text!=lastPrompt){lastPrompt=text;prompt.text=text;}
        }
        if(progress){
            float frac=r.HasMotion?(LabRun.IsBottle(r.Motion)?r.Dispensed:r.Progress):r.Step==LabStep.Observe?r.V.observed/6f:r.Partial!=ToolType.None?r.Portion:r.V.gas.remaining/D.total;
            progress.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,Mathf.Clamp01(frac)*trackWidth);
            if(reading)reading.text=Mathf.RoundToInt(Mathf.Clamp01(frac)*100)+"%";
        }
    }
    void Fault(){
        bool both=r.CanContinue && r.Step!=LabStep.Observe;
        float width=Mathf.Min(w-24,500),x=(w-width)/2,y=h-172;
        Plate(x,y,width,152,25,Deep,true);
        Label(r.Message,x+22,y+8,width-44,74,16,White,true,C);
        float size=both?(width-42)/2:width-32;
        ButtonAt("Thử lại",x+16,y+88,size,46,m.Again);
        if(both)ButtonAt("Tiếp tục",x+size+26,y+88,size,46,m.Proceed,false);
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
