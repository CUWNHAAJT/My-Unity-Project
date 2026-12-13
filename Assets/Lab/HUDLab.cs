using UnityEngine;
using UnityEngine.UI;

namespace Lab26110 {
public sealed partial class HUDController {
    static readonly string[] actions={"Rót giấm vào bình","Rót nước vôi vào cốc","Thả gói bột vào bình","Gắn ống vào miệng bình","Quan sát nước vôi"};
    static readonly string[] destinations={"Chạm vào bình","Chạm vào cốc","Chạm vào bình","Chạm miệng bình"};
    void Surface(){
        var bg=Box(-ox,-oy,Screen.width/scale,Screen.height/scale,"00000001",0,null,true);
        bg.name="Chạm dụng cụ";
        var surface=bg.gameObject.AddComponent<TouchSurface>();
        surface.tap=m.Hit;
        if(m.Ar)return;
        surface.begin=m.Studio.BeginDrag;
        surface.move=m.Studio.Drag;
        surface.end=_=>m.Studio.EndDrag();
    }
    void Bench(){
        float y=small?h-164:h-98;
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
        if(r.Guided && !r.HasMotion && r.Step!=LabStep.Observe){
            int index=(int)r.Step-1;
            string prompt=r.Selected==ToolType.None?actions[index]:destinations[index];
            float width=84+prompt.Length*7.4f;
            hintTag=RectNode(root,"Vị trí thao tác",0,0,width,54);
            Box(0,2,width,44,"00000025",22,hintTag);
            Click(Box(0,0,width,44,Deep,22,hintTag),m.GuidedAction,"Gợi ý");
            Box(6,6,48,32,Mint,16,hintTag);
            Label((index+1)+" / 5",7,6,46,32,13,Ink,true,C,hintTag);
            Label(prompt,58,0,width-69,44,15,White,true,C,hintTag);
            Pic("arrow",width/2-8,38,16,16,"0A171BFA",hintTag);
        }
        if(r.HasMotion || r.Step==LabStep.Observe || r.Step==LabStep.ConnectTube){
            float lineY=h-(small?221:194);
            float lineX=(w-172)/2;
            Plate(lineX,lineY,172,49,17);
            reading=Label("",lineX+4,lineY+2,164,32,14,White,true,C);
            Box(lineX+20,lineY+34,132,4,Line,2);
            progress=Box(lineX+20,lineY+34,132,4,Mint,2).rectTransform;
        }
        Dock();
    }
    void Dock(){
        int count=r.Guided?4:5;
        float cell=Mathf.Min(small?95:112,(w-(small?32:400))/count);
        float width=cell*count+16,height=small?96:110;
        float start=(w-width)/2, y=h-height-(small?12:24);
        Plate(start,y,width,height,29,Hud,true);
        for(int i=0;i<count;i++){
            ToolType tool=(ToolType)(i+1);
            bool selected=r.Selected==tool;
            bool suggested=r.Guided && tool==r.Expected;
            bool active=suggested || selected;
            float left=start+8+cell*i,sz=small?49:60;
            float x=left+2;
            if(active && !selected){
                Box(x,y+8,cell-4,height-16,"C2FF836A",21);
                Box(x+1,y+9,cell-6,height-18,"263C34",20);
            }
            var button=Box(x,y+8,cell-4,height-16,selected?Mint:active?"FFFFFF01":"FFFFFF03",21,null,r.Accepts);
            button.name="Tool "+tool;
            var art=Pic("tool"+(i+1),left+(cell-sz)/2,y+10,sz,sz);
            if(r.Accepts)button.gameObject.AddComponent<StudioHover>().Bind(this,art.rectTransform,null,5);
            Label(D.tools[i],left+2,y+height-39,cell-4,28,small?13:14,selected?Ink:active?Mint:White,true,C);
            if(active && !selected)Box(left+cell/2-9,y+height-14,18,3,Mint,1);
            if(!r.Accepts)continue;
            var surface=button.gameObject.AddComponent<TouchSurface>();
            bool Locked(){
                if(!r.Guided || tool==r.Expected)return false;
                r.Miss("locked_"+tool);
                m.Toast("Chọn "+D.tools[(int)r.Expected-1].ToLower()+" trước");
                return true;
            }
            surface.tap=_=>{if(!Locked())m.Select(tool);};
            surface.begin=position=>{
                if(ghost || Locked())return;
                m.Select(tool,true);
                ghost=Pic("tool"+(int)tool,0,0,82,82).rectTransform;
                MoveGhost(position);
            };
            surface.move=position=>{ if(r.Selected==tool)MoveGhost(position); };
            surface.end=position=>{
                if(!ghost || r.Selected!=tool)return;
                Destroy(ghost.gameObject);ghost=null;
                m.Hit(position);
                if(r.Selected!=ToolType.None)Render();
            };
        }
    }
    void MoveGhost(Vector2 p){
        if(ghost)ghost.anchoredPosition=new Vector2(p.x/scale-ox-41,(p.y-Screen.height)/scale+oy+71);
    }
    void Checkpoint(){
        var question=D.checks[r.Check];
        float width=Mathf.Min(w-24,764),x=(w-width)/2,height=small?202:124,y=h-height-(small?12:24);
        Plate(x,y,width,height,26,Deep,true);
        Label(question.prompt,x+16,y+7,width-32,42,small?17:19,White,true,C);
        float span=(width-44)/3;
        for(int i=0;i<3;i++){
            int n=i;
            float px=small?x+14:x+14+(span+8)*n,py=small?y+50+i*48:y+56;
            float cw=small?width-28:span,ch=small?42:52;
            bool mistake=r.WrongChoice==i;
            Click(Box(px,py,cw,ch,mistake?"553A37":"23373C",15),()=>m.Reply(n),"Check "+n);
            Label(question.choices[n],px+7,py,cw-14,ch,15,mistake?Red:White,true,C);
            if(mistake)Pic("cancel",px+cw-27,py+ch/2-8,16,16,Red);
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
