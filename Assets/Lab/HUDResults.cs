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
    int answerIndex;
    void Summary(){
        if(m.Page==ScreenId.Quiz){QuizCard();return;}
        if(m.Page==ScreenId.Lesson){Lesson();return;}
        if(m.Page==ScreenId.Score){Scorecard();return;}
        float width=Mathf.Min(w-28,690),x=(w-width)/2,height=small?202:150,y=h-height-(small?16:30);
        Plate(x,y,width,height,28,Deep,true);
        Box(x+21,y+21,44,44,Mint,22);
        Pic("done",x+31,y+31,24,24,Ink);
        Label("Hoàn tất thí nghiệm",x+79,y+12,width-139,38,22,White,true);
        Label(TimeText(r.Seconds)+"   ·   "+r.Errors+" lỗi thao tác",x+79,y+47,width-144,23,14,Muted);
        Icon("clock2",x+width-63,y+21,()=>m.SetSheet(Overlay.History),"Lịch sử",44);
        float half=(width-48)*.50f;
        float size=small?half:(width-56)/3;
        ButtonAt("Thực hành lại",x+20,y+85,size,46,m.Begin,false,"Khởi động lại");
        ButtonAt("Ôn tập "+m.Total+" câu",x+28+size,y+85,size,46,m.Quiz,false,"Ôn tập");
        ButtonAt("Xem bài học",small?x+20:x+36+size*2,small?y+140:y+85,small?width-40:size,46,()=>m.Go(ScreenId.Lesson));
    }
    (float x,float y,float width) ReviewFrame(string name,float height){
        float width=Mathf.Min(w-28,592),x=(w-width)/2,y=(h-height)/2;
        Box(-ox,-oy,Screen.width/scale,Screen.height/scale,"021114AA",0,null,true);
        Plate(x,y,width,height,30,Deep,true);
        Label(name,x+26,y+18,width-96,42,15,Mint,true);
        Icon("cancel",x+width-60,y+18,m.Back,"Đóng",38);
        return(x,y,width);
    }
    void Lesson(){
        var (x,y,width)=ReviewFrame("BÀI HỌC   /   CO₂",572);
        Label("Từ bọt khí đến kết tủa",x+25,y+65,width-50,48,small?23:29,White,true);
        for(int i=0;i<2;i++){
            float top=y+129+i*152;
            Box(x+20,top,width-40,141,"1B3036",19);
            string color=i==0?"FFCF8F":"77E4DC";
            Label(i==0?"01    Trong bình tam giác":"02    Trong cốc nước vôi",x+36,top+9,width-72,32,17,color,true);
            string note=i==0?"Axit axetic trong giấm phản ứng với baking soda. Bọt sủi lên là khí CO₂.":
                "Khí CO₂ đi qua ống dẫn và phản ứng với nước vôi. Kết tủa CaCO₃ màu trắng làm dung dịch vẩn đục.";
            Label(note,x+36,top+40,width-72,56,15,White);
            Label(D.equations[i],x+36,top+96,width-72,36,15,color,true);
        }
        Label("Gắn nút sớm để hạn chế khí thoát. Đầu ống trong cốc cần ngập dưới mặt nước vôi.",x+25,y+432,width-50,53,14,Muted);
        ButtonAt("Ôn tập "+m.Total+" câu",x+21,y+500,width-42,50,m.Quiz,true,"Ôn tập");
    }
    void QuizCard(){
        var (x,y,width)=ReviewFrame(m.Round.Length<m.Total?"LÀM LẠI CÂU SAI":"ÔN TẬP   /   CO₂",566);
        var q=m.Current;
        Label("Câu "+(m.QuizIndex+1)+" / "+m.Round.Length,x+width-188,y+17,112,40,15,Muted,true,R);
        float span=(width-50)/m.Round.Length;
        for(int i=0;i<m.Round.Length;i++)Box(x+25+i*span,y+73,span-5,4,i<m.QuizIndex?Mint:i==m.QuizIndex?"79D7D0":Line,2);
        Label(q.prompt,x+25,y+89,width-50,78,small?20:23,White,true);
        bool answered=m.Chosen>=0;
        for(int i=0;i<3;i++){
            int n=i;
            float ty=y+177+n*66;
            bool ok=answered && n==q.correct;
            bool bad=m.Chosen==n && !ok;
            string accent=ok?Mint:bad?Red:Muted;
            var item=Box(x+21,ty,width-42,57,ok?"1B493A":bad?"4D2B29":"1B3137",16);
            if(!answered)Click(item,()=>m.Pick(n),"Quiz "+n);
            Box(x+35,ty+12,33,33,ok||bad?accent:"314A51",16);
            Label(((char)('A'+i)).ToString(),x+35,ty+12,33,33,15,ok||bad?Ink:White,true,C);
            Label(q.choices[n],x+81,ty,width-145,57,16,ok||bad?accent:White,true);
            if(ok||bad)Pic(ok?"done":"cancel",x+width-57,ty+18,21,21,accent);
        }
        if(answered){
            bool good=m.Chosen==q.correct;
            Label(good?"Chính xác":"Đáp án đúng là "+(char)('A'+q.correct),x+26,y+383,width-52,31,17,good?Mint:Red,true);
            Label(q.why,x+26,y+414,width-52,60,15,Muted);
            ButtonAt(m.QuizIndex==m.Round.Length-1?"Xem kết quả":"Câu tiếp theo",x+21,y+493,width-42,51,()=>{answerIndex=0;m.NextQuestion();});
        }else{
            Label("Chọn một đáp án",x+25,y+405,width-50,58,15,Muted,false,C);
        }
    }
    void Scorecard(){
        var (x,y,width)=ReviewFrame("KẾT QUẢ ÔN TẬP",554);
        bool perfect=m.Score==m.Total;
        Label(m.Score+" / "+m.Total+" câu đúng",x+25,y+60,width-50,51,29,White,true);
        Label("Chọn số câu để xem lại đáp án",x+25,y+115,width-50,26,14,Muted);
        float span=(width-44)/m.Total;
        for(int i=0;i<m.Total;i++){
            int j=i;float left=x+24+i*span;
            bool ok=m.Answers[i]==m.QuestionAt(i).correct;
            string color=ok?Mint:Red;
            bool on=i==answerIndex;
            Click(Box(left,y+154,span-6,45,on?color:ok?"204236":"4D2C2C",13),()=>{answerIndex=j;Render();},"Xem câu "+(i+1));
            Label((i+1).ToString(),left,y+154,span-6,45,17,on?Ink:color,true,C);
        }
        var q=m.QuestionAt(answerIndex);
        int chosen=m.Answers[answerIndex];
        Label(q.prompt,x+25,y+212,width-50,61,19,White,true);
        Label("Đúng   ·   "+q.choices[q.correct],x+25,y+277,width-50,43,16,Mint,true);
        if(chosen!=q.correct)Label("Bạn chọn   ·   "+q.choices[chosen],x+25,y+321,width-50,42,15,Red);
        Label(q.why,x+25,y+(chosen==q.correct?330:365),width-50,63,15,Muted);
        float span2=(width-50)*.5f;
        ButtonAt("Xem bài học",x+21,y+440,span2,44,()=>m.Go(ScreenId.Lesson),false);
        ButtonAt("Thực hành lại",x+29+span2,y+440,span2,44,m.Begin,false,"Khởi động lại");
        if(perfect)ButtonAt("Ôn tập lại",x+21,y+493,width-42,44,m.Quiz);
        else ButtonAt("Làm lại "+(m.Total-m.Score)+" câu sai",x+21,y+493,width-42,44,m.RetryWrong,true,"Ôn câu sai");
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
                if(m.HasStarted)Label(r.CanChangeMode?"Bạn vẫn giữ tiến độ khi đổi chế độ.":"Đổi chế độ sẽ bắt đầu lượt mới.",x+22,y+232,width-44,34,14,Muted,false,C);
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
