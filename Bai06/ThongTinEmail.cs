using MailKit;

namespace NT106.R14._1_Lab05_Nhom4.Bai06;

// Thông tin tóm tắt của 1 email để hiện lên danh sách
public class ThongTinEmail
{
    public int ViTri { get; set; }
    public UniqueId Uid { get; set; }
    public string NguoiGui { get; set; } = "";
    public string TieuDe { get; set; } = "";
    public string ThoiGian { get; set; } = "";
    public bool DaDoc { get; set; }
}
