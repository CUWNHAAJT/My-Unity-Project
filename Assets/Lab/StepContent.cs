using System;
using UnityEngine;

namespace Lab26110 {
[Serializable] public class Question {
    public string prompt;
    public string[] choices;
    [Range(0,2)] public int correct;
    public string why;
    public Question(string p,string a,string b,string c,int k,string w) {
        prompt=p; choices=new[]{a,b,c}; correct=k; why=w;
    }
}
[CreateAssetMenu(menuName="Lab 26110/Nội dung bài học")]
public sealed class StepContent : ScriptableObject {
    public string[] titles={"Rót giấm", "Rót nước vôi", "Thả baking soda", "Lắp ống dẫn", "Quan sát"};
    public string[] hints={
        "Rót giấm đã pha nước vào bình tam giác.",
        "Rót nước vôi trong đến 3/4 cốc.",
        "Thả gói baking soda vào bình tam giác.",
        "Gắn ngay nút vào miệng bình. Để đầu ống ngập trong nước vôi.",
        "Quan sát bọt khí trong bình và sự thay đổi của nước vôi."};
    public string[] tools={"Giấm","Nước vôi","Baking soda","Ống dẫn","Nước cất"};
    public string[] equations={"NaHCO₃ + CH₃COOH → CH₃COONa + H₂O + CO₂↑","CO₂ + Ca(OH)₂ → CaCO₃↓ + H₂O"};
    public Question[] checks={
        new Question("Nước vôi trong dùng để làm gì?","Tạo thêm khí","Nhận biết CO₂","Làm nguội bình",1,"CO₂ tác dụng với nước vôi tạo kết tủa CaCO₃ màu trắng."),
        new Question("Đặt đầu ống bên cốc ở đâu?","Ngập trong dung dịch","Ngay trên mặt nước","Tựa trên miệng cốc",0,"Đầu ống phải ngập để khí sục qua dung dịch."),
        new Question("Bạn thấy gì trong cốc?","Dung dịch chuyển xanh","Dung dịch vẫn trong","Nước vôi vẩn đục trắng",2,"Các hạt CaCO₃ không tan làm nước vôi vẩn đục.")};
    public Question[] quiz={
        new Question("Sau khi thả gói bột, cần làm gì ngay?","Rót nước vôi","Gắn nút và ống dẫn","Đợi hết bọt",1,"Nước vôi cần được chuẩn bị từ trước. Gắn nút ngay để hạn chế khí thoát."),
        new Question("Giấm phản ứng với NaHCO₃ tạo ra những chất nào?","CH₃COONa, H₂O và CO₂","CaCO₃ và H₂O","CH₃COONa, H₂O và O₂",0,"Axit axetic tác dụng với natri hiđrocacbonat tạo muối, nước và CO₂."),
        new Question("Vì sao nước vôi vẩn đục?","Giấm làm đổi màu nước","Bọt khí là chất rắn","CaCO₃ kết tủa trong cốc",2,"CO₂ phản ứng với Ca(OH)₂ tạo CaCO₃ không tan và nước.")};
    [Header("Thông số mô phỏng định tính")]
    [Min(0)] public float delay=1.5f;
    [Min(.1f)] public float tau=6, total=10, threshold=6;
    [Range(.1f,.9f)] public float lossLimit=.5f;
    [Min(.5f)] public float pourSeconds=2.2f;
}
}
