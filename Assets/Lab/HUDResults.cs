using System;
using System.IO;
using UnityEngine;

namespace Lab26110 {
public sealed partial class HUDController {
    void SaveLog(string file){
        if(!SessionLogger.Export(file)){m.Toast("Chưa lưu được tệp");return;}
#if UNITY_ANDROID && !UNITY_EDITOR
        m.Toast("Đã lưu vào Download/Lab26110");
#endif
    }
    void Summary(){
        if(m.Page==ScreenId.Quiz){QuizCard();return;}
        bool score=m.Page==ScreenId.Score;
        float width=Mathf.Min(w-24,652),x=(w-width)/2,height=small?211:164,y=h-height-(small?12:24);
        Plate(x,y,width,height,28,Deep,true);
        string title=score?"Đúng "+m.Score+" / "+D.quiz.Length+" câu":"Đã hoàn thành";
        Label(title,x+16,y+12,width-32,36,23,Mint,true,C);
        string summary=TimeText(r.Seconds)+"    •    "+r.Errors+" lỗi    •    "+Mathf.RoundToInt(100*r.V.gas.absorbed/D.total)+"% khí vào cốc";
        Label(summary,x+10,y+49,width-20,30,15,Muted,false,C);
        int n=small?2:3;
        float span=(width-32-(n-1)*8)/n;
        ButtonAt("Làm lại",x+16,y+95,span,48,m.Begin,false,"Khởi động lại");
        ButtonAt(score?"Làm lại câu hỏi":"Ôn tập 3 câu",x+24+span,y+95,span,48,m.Quiz);
        ButtonAt("Xem dữ liệu",small?x+16:x+32+span*2,small?y+151:y+95,small?width-32:span,small?43:48,()=>m.SetSheet(Overlay.History),false);
    }
    (float x,float y,float width) Panel(string title,float height,Action close){
        float width=Mathf.Min(w-30,476);
        float x=(w-width)/2,y=(h-height)/2;
        Click(Box(-ox,-oy,Screen.width/scale,Screen.height/scale,"04101396"),close,"Ngoài bảng");
        Plate(x,y,width,height,30,Deep,true);
        Label(title,x+24,y+17,width-86,40,22,White,true);
        Icon("cancel",x+width-57,y+17,close,"Đóng",38);
        return (x,y,width);
    }
    void QuizCard(){
        var (x,y,width)=Panel("Câu "+(m.QuizIndex+1)+" / "+D.quiz.Length,462,m.Back);
        var q=D.quiz[m.QuizIndex];
        Label(q.prompt,x+24,y+65,width-48,64,19,White,true);
        for(int i=0;i<3;i++){
            int n=i;
            float ty=y+140+n*57;
            bool ok=m.Chosen>=0 && n==q.correct;
            bool bad=m.Chosen==n && !ok;
            Click(Box(x+20,ty,width-40,50,ok?"254837":bad?"502F2C":"203138",15),()=>m.Pick(n),"Quiz "+n);
            Label(q.choices[n],x+36,ty,width-90,50,16,ok?Mint:bad?Red:White,true);
            if(ok || bad)Pic(ok?"done":"cancel",x+width-55,ty+15,20,20,ok?Mint:Red);
        }
        if(m.Chosen>=0){
            Label(q.why,x+24,y+311,width-48,68,15,Muted);
            ButtonAt(m.QuizIndex==D.quiz.Length-1?"Xem điểm":"Câu tiếp theo",x+20,y+390,width-40,50,m.NextQuestion);
        }
    }
    void Sheet(){
        switch(m.Sheet){
            case Overlay.Mode:{
                var (x,y,width)=Panel("Chế độ",m.HasStarted?286:244,m.Back);
                for(int i=0;i<2;i++){
                    LabMode option=(LabMode)i;
                    bool on=m.Mode==option;
                    float ty=y+74+77*i;
                    string title=i==0?"Hướng dẫn":"Tự làm";
                    Click(Box(x+16,ty,width-32,70,on?"254634":"1C3035",17),()=>m.Choose(option),title);
                    Label(title,x+34,ty+6,width-85,30,17,on?Mint:White,true);
                    Label(i==0?"Gợi ý ngay trên dụng cụ":"Tự chọn trình tự và hóa chất",x+34,ty+34,width-85,26,14,Muted);
                    Pic(on?"done":"chevron",x+width-55,ty+23,22,22,on?Mint:Muted);
                }
                if(m.HasStarted)Label("Đổi chế độ sẽ bắt đầu lượt mới.",x+22,y+232,width-44,34,14,Muted,false,C);
                break;
            }
            case Overlay.Theory:
            case Overlay.Phenomena:{
                var (x,y,width)=Panel("Điều chế CO₂",350,m.Back);
                string[] title={"Trong bình tam giác","Trong cốc nước vôi"};
                string[] note={"Giấm và baking soda tạo bọt khí CO₂.","Kết tủa trắng làm nước vôi vẩn đục."};
                for(int i=0;i<2;i++){
                    float ty=y+77+132*i;
                    Box(x+16,ty,width-32,122,Soft,20);
                    Label(title[i],x+31,ty+8,width-62,32,17,Mint,true);
                    Label(note[i],x+31,ty+39,width-62,35,15,White);
                    Label(D.equations[i],x+31,ty+74,width-62,37,14,Muted);
                }
                break;
            }
            case Overlay.History:{
                var (x,y,width)=Panel("Lịch sử",430,m.Back);
                string folder=m.TestFolder??SessionLogger.Folder;
                string[] files=Array.Empty<string>();
                try {
                    if(Directory.Exists(folder)){
                        files=Directory.GetFiles(folder,"*.csv");
                        Array.Sort(files,StringComparer.Ordinal);
                        Array.Reverse(files);
                    }
                }catch(Exception e){Debug.LogWarning(e.Message);}
                if(files.Length==0){
                    Pic("clock2",x+width/2-22,y+164,44,44,Muted);
                    Label("Chưa có lượt thực hành",x+20,y+215,width-40,43,17,Muted,true,C);
                }
                for(int i=0;i<Mathf.Min(5,files.Length);i++){
                    string file=files[i];
                    float ty=y+71+i*68;
                    bool current=r.Log!=null && file==r.Log.PathName;
                    Box(x+16,ty,width-32,62,Soft,17);
                    Label(current?"Lượt hiện tại":"Thực hành CO₂",x+32,ty+6,width-134,26,15,current?Mint:White,true);
                    Label(File.GetLastWriteTime(file).ToString("HH:mm   dd/MM/yyyy"),x+32,ty+29,width-134,26,14,Muted);
                    ButtonAt("CSV",x+width-100,ty+11,72,40,()=>SaveLog(file),false,"CSV "+i);
                }
                break;
            }
            default:{
                bool leave=m.Sheet==Overlay.Leave;
                var (x,y,width)=Panel(leave?"Thoát Studio?":"Bắt đầu lại?",202,m.Back);
                Label("Tiến trình hiện tại sẽ kết thúc.",x+24,y+66,width-48,40,16,Muted);
                float size=(width-50)/2;
                ButtonAt("Quay lại",x+20,y+126,size,50,m.Back,false);
                ButtonAt(leave?"Thoát":"Bắt đầu lại",x+30+size,y+126,size,50,()=>{
                    if(!leave){m.Begin();return;}
                    r.Log?.Write(r,"exit");
                    Application.Quit();
                });
                break;
            }
        }
    }
}
}
