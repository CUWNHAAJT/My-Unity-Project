using UnityEngine;
using UnityEngine.UI;
using System;
namespace Lab26110 {
public sealed partial class HUDController {
    Text timer,gas,info,labLeft,labRight,scanNote;
    RectTransform pointer,bar,drag,tagA,tagB;
    void ClearRefs(){timer=gas=info=labLeft=labRight=scanNote=null;pointer=bar=drag=tagA=tagB=null;}
    void DimScreen(string color){
        Box(-ox,-oy,Screen.width/canvas.scaleFactor,Screen.height/canvas.scaleFactor,color,0,null,true);
    }
    void Lab(){
        if(!r.Tracked){
            Box(12,10,376,124,Hud,19,null,true);
            Icon("back",24,23,m.Back,true); Label(r.Step==LabStep.Scanning?"Quét thẻ thí nghiệm":"Đã tạm dừng",78,19,280,48,21,Card,true);
            Label("Đưa toàn bộ ảnh vào khung. Giữ máy ổn định, tránh bóng và ánh sáng phản chiếu.",29,68,341,56,15,Card);
            for(int i=0;i<4;i++){
                float x=i%2==0?24:376,y=i<2?h*.47f-132:h*.47f+132;
                Box(x-(i%2==0?0:37),y,37,4,Mint,2);Box(x-(i%2==0?0:4),y-(i<2?0:33),4,37,Mint,2);
            }
            Box(12,h-203,376,190,Hud,19,null,true);
            Pic("marker",28,h-186,118,88);
            Label("Ảnh mẫu   /   20 cm",159,h-187,213,30,16,Mint,true);
            scanNote=Label("",159,h-158,207,62,14,Card);
            Link("Thử lại camera",23,h-76,170,()=>{m.relay.Close();m.relay.Open();},Mint);
            Link("Dùng bàn 3D",202,h-76,165,()=>{m.Device(false);m.Begin();},Card);
            return;
        }
        var surf=Box(-ox,-oy,Screen.width/canvas.scaleFactor,Screen.height/canvas.scaleFactor,"00000001",0,null,true);
        surf.name="Chạm dụng cụ";surf.gameObject.AddComponent<TouchSurface>().tap=m.Hit;
        var n=(int)r.Step;bool observe=n==5;bool guided=r.Guided;
        int height=observe?109:166;
        Box(10,9,380,height,Hud,21,null,true);
        Icon("back",21,19,m.Back,true);
        Label((guided?"HƯỚNG DẪN":"TỰ LÀM")+"   /   "+(m.Ar?"AR":"3D"),76,15,199,28,13,Mint,true);
        timer=Label("",76,39,199,26,14,Card,true);
        Icon("book",282,19,()=>m.SetSheet(Overlay.Theory),true);Icon("reset",333,19,()=>m.SetSheet(Overlay.Reset),true);
        for(int i=0;i<5;i++)Box(24+i*71,71,66,5,i<n?Mint:"3B5D71",2);
        Label("Bước "+n+"/5"+(guided||observe?"   "+D.titles[n-1]:"   Tự chọn thao tác"),25,80,350,32,19,Card,true);
        if(!observe)info=Label("",25,109,350,57,15,"EBF6FF");
        if(r.Check>=0){Checkpoint();return;}
        if(r.Fault!=""){Fault();return;}
        tagA=Box(0,0,135,33,Hud,13).rectTransform;tagB=Box(0,0,135,33,Hud,13).rectTransform;
        labLeft=Label(r.V.acid?"CH₃COOH":r.V.water?"H₂O":"Bình tam giác",0,0,135,33,14,Card,true,C,tagA);
        labRight=Label(r.V.lime?"Ca(OH)₂":"Cốc nước vôi",0,0,135,33,14,Card,true,C,tagB);
        if(guided&&r.Accepts)pointer=Pic("down",0,0,40,40,Mint).rectTransform;
        if(observe){
            Box(12,h-153,376,139,Hud,18,null,true);
            Label(D.equations[1],19,h-143,362,37,17,Mint,true,C);
            Label("Theo dõi sự thay đổi trong cốc nước vôi.",27,h-108,346,33,15,Card,false,C);
            Link("Giải thích hiện tượng",32,h-69,336,()=>m.SetSheet(Overlay.Phenomena),Mint);
            return;
        }
        if(n==4){
            Box(12,h-247,376,92,Hud,18,null,true);
            gas=Label("",25,h-241,350,26,14,Gold,true);
            Box(26,h-211,348,6,"3A5265",3);bar=Box(26,h-211,348,6,Gold,3).rectTransform;
            Label(D.equations[0],21,h-202,358,42,13,Card,true,C);
        }
        Box(10,h-147,380,137,Hud,19,null,true);
        string prompt=r.HasMotion?"Đang thực hiện…":r.Selected==ToolType.None?"Chọn hoặc kéo một dụng cụ":D.tools[(int)r.Selected-1]+"   /   Chạm nơi cần đặt";
        Label(prompt,22,h-141,356,29,14,Mint,true,C);
        int count=guided?4:5;float size=366f/count;
        for(int i=0;i<count;i++){
            ToolType tool=(ToolType)(i+1);bool on=r.Selected==tool;
            bool enabled=!r.HasMotion && (!guided||tool==r.Expected);
            float x=20+i*size;float y=h-106;
            var item=Box(x,y,size-6,85,on?Mint:enabled?"315769":"1B3549",13,null,true);
            item.name="Tool "+tool;
            Pic("t"+(i+1),x+(size-6-39)/2,y+8,39,39,enabled?Card:"FFFFFF65");
            Label(D.tools[i],x+1,y+47,size-8,35,14,on?Navy:enabled?Card:"9CB0BD",true,C);
            if(enabled&&guided&&!on)Box(x+9,y+2,size-24,3,Mint,2);
            var input=item.gameObject.AddComponent<TouchSurface>();
            input.tap=_=>{ if(enabled)m.Select(tool);else if(r.Accepts){r.Miss("locked_"+tool);m.Toast("Chọn ô có vạch màu xanh.");} };
            if(!enabled)continue;
            input.begin=pos=>{
                if(!r.Accepts||m.Paused)return;
                m.Select(tool,true);drag=Box(0,0,58,58,Teal,15).rectTransform;
                Pic("t"+(int)tool,7,7,44,44,Card,drag);Drag(pos);
            };
            input.move=Drag;
            input.end=pos=>{if(!drag)return;Destroy(drag.gameObject);drag=null; m.Hit(pos);if(m.Page==ScreenId.Lab)Render();};
        }
    }
    void Drag(Vector2 position){
        if(drag)drag.anchoredPosition=new Vector2(position.x/canvas.scaleFactor-ox-29,(position.y-Screen.height)/canvas.scaleFactor+oy+63);
    }
    Vector2 Project(Transform ob,float dy){
        Vector3 pt=m.View.WorldToScreenPoint(ob.position);
        return new Vector2(pt.x/canvas.scaleFactor-ox,(pt.y-Screen.height)/canvas.scaleFactor+oy+dy);
    }
    public void Sync(){
        if(scanNote)scanNote.text=string.IsNullOrEmpty(m.relay.Note)?"Đặt thẻ nằm phẳng, giữ cả bốn góc trong khung.":m.relay.Note;
        if(timer)timer.text=TimeLabel(r.Seconds)+"    ·    "+r.Errors+" lỗi";
        if(!r.Tracked)return;
        if(info)info.text=!r.Guided?"Chọn dụng cụ rồi chạm hoặc kéo vào vị trí trên bàn.":
            r.Waiting?"Đang giữ khí cho bạn. Chọn Ống dẫn rồi chạm miệng bình.":D.hints[(int)r.Step-1];
        if(gas){
            float ratio=r.V.gas.remaining/D.total;
            gas.text="Khí còn lại    "+Mathf.RoundToInt(100*ratio)+"%"+(r.Waiting?"     ·     Tạm giữ":"");
            bar.sizeDelta=new Vector2(348*ratio,6);
        }
        if(!tagA||!tagB)return;
        var a=Project(m.Bench.Left,-17);var b=Project(m.Bench.Right,-17);
        float maxDown=h-((int)r.Step==4?285:190);
        a.x=Mathf.Clamp(a.x-67,5,260);b.x=Mathf.Clamp(b.x-67,5,260);
        a.y=Mathf.Clamp(a.y,-maxDown,-181);b.y=Mathf.Clamp(b.y,-maxDown,-181);
        if(Mathf.Abs(a.x-b.x)<137 && Mathf.Abs(a.y-b.y)<36)b.y=b.y+37;
        tagA.anchoredPosition=a;tagB.anchoredPosition=b;
        if(pointer){
            var tip=r.Expected==ToolType.Limewater?m.Bench.Right:m.Bench.Mouth;
            var p=Project(tip,45+Mathf.Sin(r.Elapsed*5)*6);
            if(tip==m.Bench.Right){
                var q=m.View.WorldToScreenPoint(tip.TransformPoint(new Vector3(0,.058f,0)));
                p.y=(q.y-Screen.height)/canvas.scaleFactor+oy+43+Mathf.Sin(r.Elapsed*5)*6;
            }
            pointer.anchoredPosition=new Vector2(Mathf.Clamp(p.x-20,10,350),Mathf.Clamp(p.y,-h+193,-179));
        }
    }
    static string TimeLabel(float t)=>((int)t/60).ToString("00")+":"+((int)t%60).ToString("00");
    void Checkpoint(){
        Question q=D.checks[r.Check];
        float y=h-345;
        Box(10,y,380,334,Hud,22,null,true);
        Label("KIỂM TRA   "+(r.Check+1)+" / 3",27,y+12,340,24,13,Mint,true);
        Label(q.prompt,27,y+39,345,51,19,Card,true);
        for(int i=0;i<q.choices.Length;i++){
            int k=i;float line=y+97+56*i;
            Click(Box(25,line,350,49,r.WrongChoice==i?"8D423A":"254860",13),()=>m.Reply(k),"Check "+i);
            Label((char)('A'+i)+"     "+q.choices[i],40,line,321,49,16,Card,true);
        }
        Label(r.WrongChoice>=0?q.why+" Chọn lại nhé.":"Chọn một đáp án để tiếp tục.",27,y+263,346,61,14,r.WrongChoice>=0?Gold:Dim);
    }
    void Fault(){
        bool can=r.CanContinue && r.Step!=LabStep.Observe;
        float y=h-(can?254:211);
        Box(10,y,380,h-y-10,Hud,22,null,true);
        Label(r.Fault+"    /    Kiểm tra thao tác",28,y+13,345,32,18,r.Fault=="L3" || r.Fault=="L4"?"FF998F":Gold,true);
        Label(r.Message,28,y+44,345,80,16,Card);
        ActionButton("Làm lại bước này",y+131,m.Again,"reset",true);
        if(can)Link("Tiếp tục quan sát hậu quả",26,y+191,346,m.Proceed,Gold);
    }
    void Sheet(){
        DimScreen("0617259E");
        bool theory=m.Sheet==Overlay.Theory,phen=m.Sheet==Overlay.Phenomena,reset=m.Sheet==Overlay.Reset;
        float y=(h-(theory?412:295))*.50f;
        Box(10,y,380,h-2*y,Navy,24,null,true);
        Label(theory?"Cơ sở hóa học":phen?"Hiện tượng":reset?"Làm lại từ đầu?":"Rời bàn thí nghiệm?",26,y+16,300,42,22,Card,true);
        Icon("close",332,y+14,()=>m.SetSheet(Overlay.None),true);
        if(theory){ Formula(0,y+72,true);Formula(1,y+176,true);
            Label("Bọt khí chưa đủ để kết luận. Nước vôi vẩn đục do CaCO₃ kết tủa giúp nhận biết CO₂ trong thí nghiệm này.",28,y+276,344,76,15,Card);
            Link("Tiếp tục",20,y+357,360,()=>m.SetSheet(Overlay.None),Mint);
        } else if(phen){
            Label("CO₂ sinh ra trong bình, theo ống vào cốc rồi phản ứng với Ca(OH)₂. Các hạt CaCO₃ không tan làm nước vôi vẩn đục trắng.",28,y+65,342,93,16,Card);
            Label(D.equations[1],22,y+165,356,40,17,Mint,true,C);
            ActionButton("Quan sát tiếp",y+222,()=>m.SetSheet(Overlay.None),"",true);
        } else {
            Label("Lượt hiện tại sẽ kết thúc. Nhật ký được giữ lại trên thiết bị.",28,y+68,342,75,16,Card);
            ActionButton(reset?"Làm lại":"Rời bàn",y+158,()=>{if(reset)m.Begin();else m.Go(ScreenId.Mode);},"",true);
            Link("Tiếp tục thực hành",25,y+226,350,()=>m.SetSheet(Overlay.None),Card);
        }
    }
}
}
