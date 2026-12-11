using UnityEngine;

public class FlaskExperiment : MonoBehaviour
{
    [Header("Giao diện chọn chất")]
    public GameObject panelChonChat;

    // Lưu tên chất lỏng đang được chọn
    private string chatDaChon = "";

    public void ChonCH3COOH()
    {
        chatDaChon = "CH3COOH";
        XuLySauKhiChon();
    }

    public void ChonHCl()
    {
        chatDaChon = "HCl";
        XuLySauKhiChon();
    }

    public void ChonH2O()
    {
        chatDaChon = "H2O";
        XuLySauKhiChon();
    }

    private void XuLySauKhiChon()
    {
        Debug.Log("Đã chọn dung dịch: " + chatDaChon);

        // Ẩn 3 ô vuông sau khi đã bấm chọn xong
        if (panelChonChat != null)
        {
            panelChonChat.SetActive(false);
        }
    }
}