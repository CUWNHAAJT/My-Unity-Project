using System;
using System.IO;
using UnityEngine;
namespace Lab26110 {
public sealed partial class HUDController {
    void Export(string path){
        if(!SessionLogger.Export(path)){m.Toast("Không thể xuất tệp. Hãy kiểm tra dung lượng.");return;}
        m.Toast(Application.platform==RuntimePlatform.Android?"Đã lưu trong Download/Lab26110.":"Đã mở thư mục nhật ký CSV.");
    }
    void Results(){
        Header("Kết quả   /   "+(r.Ar?"AR":"3D"),"Đã hoàn thành 5 bước");
        Box(20,128,360,126,Navy,21);
        string[] a={TimeLabel(r.Seconds),r.Errors.ToString(),r.WrongChecks.ToString()};
        string[] b={"Thời gian","Lỗi thao tác","Trả lời sai"};
        for(int i=0;i<3;i++){
            float x=24+118*i;Label(a[i],x,148,116,48,27,Mint,true,C);
            Label(b[i],x,197,116,32,14,Card,false,C);
            if(i<2)Box(x+116,156,1,70,"45667D");
        }
        float y=275+(h-732)*.18f;
        Label("Khí đi vào cốc",22,y,250,36,18,Ink,true);
        float fraction=r.V.gas.absorbed/D.total;
        Label(Mathf.RoundToInt(fraction*100)+"%",258,y,121,36,19,Teal,true,R);
        Box(21,y+47,358,9,Rule,4);Box(21,y+47,358*fraction,9,Teal,4);
        Label("Tỉ lệ mô phỏng tại thời điểm kết thúc quan sát.",22,y+62,355,30,13,Muted);
        Box(20,y+102,360,121,Card,18);
        Label("Vì sao nước vôi vẩn đục?",36,y+112,327,30,17,Ink,true);
        Label("CO₂ theo ống vào cốc và tạo kết tủa trắng CaCO₃. Bọt khí trong bình chỉ cho biết có khí sinh ra.",36,y+143,327,73,15,Muted);
        if(r.Log!=null&&!r.Log.Failed)Link("Xuất nhật ký CSV",24,y+233,352,()=>Export(r.Log.PathName));
        else Label("Không ghi được nhật ký.",25,y+233,350,44,14,Red,true,C);
        ActionButton("Ôn tập 3 câu",h-131,m.Quiz,"book");
        Link("Thực hành lại",26,h-71,348,()=>m.Go(ScreenId.Mode));
    }
    void Test(){
        Header("Ôn tập   /   "+(m.QuizIndex+1)+" trên "+D.quiz.Length,"Kiểm tra cuối bài");
        var q=D.quiz[m.QuizIndex];
        for(int i=0;i<D.quiz.Length;i++)Box(20+122*i,129,116,6,i<=m.QuizIndex?Teal:Rule,3);
        Label(q.prompt,20,151,360,90,21,Ink,true);
        bool done=m.Chosen>=0;
        for(int i=0;i<q.choices.Length;i++){
            int n=i;float line=258+i*79;
            bool ok=done&&q.correct==i,bad=done&&!ok&&i==m.Chosen;
            Click(Box(20,line,360,67,ok?Soft:bad?"FFE8E3":Card,15),()=>m.Pick(n),"Quiz "+n);
            Label(((char)('A'+i)).ToString(),30,line,39,67,17,ok?Teal:bad?Red:Muted,true,C);
            Label(q.choices[i],75,line+3,292,61,16,ok?Teal:bad?Red:Ink,true);
        }
        if(done){
            bool right=m.Chosen==q.correct;
            Label(right?"Chính xác":"Xem lại đáp án màu xanh",22,505,356,34,17,right?Teal:Red,true);
            Label(q.why,22,540,356,82,16,Muted);
            ActionButton(m.QuizIndex==D.quiz.Length-1?"Xem điểm":"Câu tiếp theo",h-78,m.NextQuestion);
        }else Label("Chạm để chọn một đáp án.",20,513,360,44,15,Muted,false,C);
    }
    void Score(){
        Header("Tổng kết","Kết quả ôn tập");
        Box(20,135,360,201,Navy,25);
        Pic("check",171,151,58,58,Mint);
        Label(m.Score+" / "+D.quiz.Length,25,210,350,69,48,Card,true,C);
        Label("câu trả lời đúng",25,281,350,37,17,Mint,true,C);
        Label(m.Score==D.quiz.Length?"Bạn đã nắm được quy trình.":"Ôn lại hai phản ứng",20,360,360,52,20,Ink,true,C);
        Label("Chuẩn bị sẵn nước vôi trước khi thả bột. Nối ống ngay để khí sục qua dung dịch và làm xuất hiện kết tủa.",29,424,342,99,16,Muted,false,C);
        Link("Xuất CSV kèm điểm",25,535,350,()=>Export(r.Log.PathName));
        ActionButton("Thử chế độ Tự làm",h-133,()=>{m.Choose(LabMode.Practice);m.Go(ScreenId.Mode);},"bolt");
        Link("Về thư viện",25,h-72,350,()=>m.Go(ScreenId.Library));
    }
    int historyPage;
    void History(){
        Header("Dữ liệu trên thiết bị","Nhật ký thực hành");
        Label("Mỗi lượt có một tệp CSV. Tên tệp dùng giờ UTC và mã ngẫu nhiên.",21,126,354,60,15,Muted);
        string[] files=Directory.Exists(SessionLogger.Folder)?Directory.GetFiles(SessionLogger.Folder,"*.csv"):Array.Empty<string>();
        Array.Sort(files,StringComparer.Ordinal);Array.Reverse(files);
        if(files.Length==0){Label("Chưa có lượt thực hành.",20,h*.42f,360,50,18,Muted,true,C);return;}
        historyPage=Mathf.Clamp(historyPage,0,(files.Length-1)/6);
        for(int i=0;i<6&&i+historyPage*6<files.Length;i++){
            string path=files[historyPage*6+i];float y=200+i*71;
            Click(Box(20,y,360,62,Card,15),()=>Export(path),"Xuất CSV "+i);
            Label(Path.GetFileName(path),33,y,289,62,14,Ink,true);Pic("download",333,y+17,27,27,Teal);
        }
        if(historyPage>0)Link("Mới hơn",20,h-90,152,()=>{historyPage--;Render();});
        if(files.Length>6*(historyPage+1))Link("Cũ hơn",223,h-90,152,()=>{historyPage++;Render();});
    }
}
}
