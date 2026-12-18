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
        "Rót khoảng 30 mL giấm vào bình tam giác.",
        "Rót nước vôi trong đến 3/4 cốc.",
        "Thả gói baking soda vào bình tam giác.",
        "Gắn ngay nút vào miệng bình. Để đầu ống ngập trong nước vôi.",
        "Quan sát bọt khí trong bình và sự thay đổi của nước vôi."};
    public string[] tools={"Giấm","Nước vôi","Baking soda","Ống dẫn","Nước cất"};
    public string[] equations={"NaHCO₃ + CH₃COOH → CH₃COONa + H₂O + CO₂↑","CO₂ + Ca(OH)₂ → CaCO₃↓ + H₂O"};
    public Question[] checks={
        new Question("Nước vôi trong dùng để làm gì?","Tạo thêm khí","Nhận biết CO₂","Làm nguội bình",1,"CO₂ tác dụng với nước vôi tạo kết tủa CaCO₃ màu trắng."),
        new Question("Đặt đầu ống bên cốc ở đâu?","Ngập trong dung dịch","Ngay trên mặt nước","Tựa trên miệng cốc",0,"Đầu ống phải ngập để khí sục qua dung dịch."),
        new Question("Khi sục một ít CO₂ vào nước vôi trong, bạn thấy gì?","Dung dịch chuyển xanh","Dung dịch vẫn trong","Nước vôi vẩn đục trắng",2,"Các hạt CaCO₃ không tan làm nước vôi vẩn đục.")};
    public Question[] quiz={
        new Question("Sau khi thả gói bột, cần làm gì ngay?","Rót nước vôi","Gắn nút và ống dẫn","Đợi hết bọt",1,"Nước vôi cần được chuẩn bị từ trước. Gắn nút ngay để hạn chế khí thoát."),
        new Question("Giấm phản ứng với NaHCO₃ tạo ra những chất nào?","CH₃COONa, H₂O và CO₂","CaCO₃ và H₂O","CH₃COONa, H₂O và O₂",0,"Axit axetic tác dụng với natri hiđrocacbonat tạo muối, nước và CO₂."),
        new Question("Vì sao nước vôi vẩn đục?","Giấm làm đổi màu nước","Bọt khí là chất rắn","CaCO₃ kết tủa trong cốc",2,"CO₂ phản ứng với Ca(OH)₂ tạo CaCO₃ không tan và nước.")};
    public Question[] practiceQuiz={
        new Question("Rót đủ giấm vào cốc nước vôi rồi dẫn CO₂ vào. Hiện tượng là gì?","Nước vôi đục hơn","Nước vôi vẫn trong","Dung dịch chuyển xanh",1,"Axit axetic trung hòa Ca(OH)₂. Khi hết Ca(OH)₂, cốc không tạo được kết tủa CaCO₃ khi dẫn khí."),
        new Question("Thả baking soda vào nước vôi thấy vẩn đục. Kết luận nào đúng?","Đã nhận biết được CO₂","Kết tủa do NaHCO₃ tác dụng với Ca(OH)₂","Nước vôi bị hỏng",1,"NaHCO₃ + Ca(OH)₂ → CaCO₃↓ + NaOH + H₂O. Vẩn đục này chưa chứng minh khí CO₂ đi qua cốc."),
        new Question("Dẫn rất nhiều CO₂ vào nước vôi trong. Hiện tượng là gì?","Đục rồi trong dần","Đục mãi không đổi","Không có thay đổi",0,"CO₂ dư hòa tan CaCO₃ thành Ca(HCO₃)₂ tan trong nước.")};
    [Header("Mô hình thành phần và lượng chất")]
    public ChemConfig chem=new ChemConfig();
    [Min(.5f)] public float pourSeconds=2.2f;
}

// Additional context is available only after the experiment.
public static class LessonNotes {
    public static string Explain(string code, BenchChem b) {
        switch(code) {
            case "NO_PACKET":
                return "Giấm cần gặp baking soda để tạo bọt khí. Thả gói tím vào bình có giấm, chờ giấy thấm rồi quan sát.";
            case "NO_GAS":
                if (b.Flask.vinegar < .5f && b.Flask.water > 0 && b.Flask.lime < .5f)
                    return "Nước cất giúp bột tan nhưng thiếu axit để tạo bọt CO₂. Đây là lượt đối chứng. Thêm giấm vào bình để xem sự khác biệt.";
                if (b.Flask.acid > .5f && b.Flask.pendingSoda + b.Flask.soda > .5f)
                    return "Gói giấy cần khoảng 1,5 giây để thấm. Hãy lắp ống rồi chờ bọt từ bình đi sang cốc trước khi kết thúc.";
                return "Baking soda cần axit axetic để giải phóng CO₂. Dùng giấm trong bình và để nước vôi ở cốc riêng.";
            case "NO_LIME":
                return "Nước vôi chứa Ca(OH)₂. Khi CO₂ đi qua, Ca(OH)₂ tạo CaCO₃ màu trắng. Chuẩn bị cốc nước vôi trước khi thả bột.";
            case "LIME_IN_FLASK":
                return "Nước vôi có thể trung hòa giấm hoặc tạo kết tủa trực tiếp với bột. Tráng bình rồi cho giấm vào bình và nước vôi vào cốc.";
            case "LIME_SPOILED":
                return "Axit trong giấm đã tiêu hao Ca(OH)₂ nên cốc khó đục khi có CO₂. Đổ bỏ, tráng cốc rồi rót nước vôi mới.";
            case "FALSE_POSITIVE":
                return "Baking soda gặp nước vôi cũng tạo CaCO₃ trắng. Vẩn đục này chưa chứng minh CO₂ đã đi qua ống. Hãy thả bột vào bình.";
            case "NO_TUBE":
                return "Bình có sủi bọt nhưng khí đã thoát qua miệng bình. Lắp ống ngay sau khi thả gói bột để đưa CO₂ vào cốc.";
            case "TIP_DRY":
                return "Khi đầu ống còn ở trên mặt chất lỏng, khí đi ra ngoài. Rót thêm nước vôi vào cốc đến khi đầu ống ngập.";
            case "GAS_LOST":
                return "Khi bình mở, một phần CO₂ thoát ra ngoài. Lần sau hãy chuẩn bị cốc trước rồi gắn nút ngay khi thả gói bột.";
            case "OVER_CO2":
                return "Ban đầu cốc đục vì có CaCO₃. Khi tiếp tục sục khí, CO₂ dư hòa tan dần kết tủa.\nCaCO₃ + CO₂ + H₂O → Ca(HCO₃)₂";
            case "ACID_SHORT":
                return "Axit trong giấm gần hết nên lượng khí tạo thêm rất ít, dù vẫn còn baking soda. Thử dùng một liều giấm và một gói bột.";
            case "DILUTED":
                return "Thêm nước làm giảm nồng độ axit. Bọt tạo chậm hơn. Nếu lượng giấm và bột giữ nguyên, tổng lượng khí có thể vẫn bằng nhau.";
            case "LIME_DILUTED":
                return "Nước cất pha loãng nước vôi. Với cùng thể tích trong cốc, lượng Ca(OH)₂ ít hơn và kết tủa có thể tan sớm khi CO₂ dư.";
            case "SPILL":
                return "Một phần chất trong dụng cụ đã tràn ra. Nhả tay giữa lúc rót để dừng dòng chảy, sau đó có thể rót thêm.";
            case "EMPTY":
                return "Đổ bỏ và tráng làm giảm lượng chất còn lại. Hãy bổ sung giấm, bột và nước vôi vào đúng dụng cụ rồi lắp ống.";
            case "TOO_SOON":
                return "Khí đã bắt đầu đi qua nước vôi. Chờ thêm vài giây để có đủ kết tủa trắng cho bạn quan sát.";
            default:
                return "Màu trắng đến từ các hạt CaCO₃. Thử dùng nước vôi mới, để đầu ống ngập và quan sát thêm trong lúc khí đang sục.";
        }
    }
}
}
