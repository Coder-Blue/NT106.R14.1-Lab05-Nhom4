using System.Net;
using System.Text.RegularExpressions;
using MimeKit;

namespace NT106.R14._1_Lab05_Nhom4.Bai05;

public class DongDongGop
{
    public string TenMonAn = "";
    public string HinhAnh = "";
}

public static class DongGopHelper
{
    public static bool TieuDeHopLe(string? tieuDe)
    {
        if (string.IsNullOrWhiteSpace(tieuDe))
        {
            return false;
        }

        return tieuDe.IndexOf("Đóng góp món ăn", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    public static string LayNoiDung(MimeMessage thu)
    {
        string noiDung = thu.TextBody ?? "";
        if (string.IsNullOrWhiteSpace(noiDung) && !string.IsNullOrWhiteSpace(thu.HtmlBody))
        {
            noiDung = Regex.Replace(thu.HtmlBody, "<[^>]+>", "\n");
            noiDung = WebUtility.HtmlDecode(noiDung);
        }

        return noiDung;
    }

    public static string LayTenNguoiDongGop(MimeMessage thu)
    {
        if (thu.From.Count > 0 && thu.From[0] is MailboxAddress diaChi)
        {
            string? ten = diaChi.Name;
            if (!string.IsNullOrWhiteSpace(ten))
            {
                return ten.Trim();
            }
        }

        return "Người ẩn danh";
    }

    public static List<DongDongGop> TachNoiDung(string noiDung)
    {
        List<DongDongGop> ketQua = new List<DongDongGop>();
        if (string.IsNullOrWhiteSpace(noiDung))
        {
            return ketQua;
        }

        string[] cacDong = noiDung
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n');

        for (int i = 0; i < cacDong.Length; i++)
        {
            string dong = cacDong[i].Trim();
            if (dong.Length == 0)
            {
                continue;
            }

            int viTri = dong.IndexOf(';');
            if (viTri <= 0)
            {
                continue;
            }

            string tenMon = dong.Substring(0, viTri).Trim();
            string hinhAnh = dong.Substring(viTri + 1).Trim();
            if (tenMon.Length == 0)
            {
                continue;
            }

            DongDongGop dongMoi = new DongDongGop();
            dongMoi.TenMonAn = tenMon;
            dongMoi.HinhAnh = hinhAnh;
            ketQua.Add(dongMoi);
        }

        return ketQua;
    }
}
