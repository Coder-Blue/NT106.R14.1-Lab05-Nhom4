using MimeKit;

namespace NT106.R14._1_Lab05_Nhom4.Common;

public static class DinhDangEmail
{
    public static string DiaChi(InternetAddressList? danhSach)
    {
        if (danhSach == null || danhSach.Count == 0)
        {
            return "(Không rõ)";
        }

        List<string> ketQua = new List<string>();
        foreach (InternetAddress diaChi in danhSach)
        {
            ketQua.Add(diaChi.ToString());
        }

        return string.Join(", ", ketQua);
    }

    public static string ThoiGian(DateTimeOffset? thoiGian)
    {
        if (thoiGian == null || thoiGian.Value == DateTimeOffset.MinValue)
        {
            return "";
        }

        return thoiGian.Value.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss");
    }

    public static string TieuDe(string? tieuDe)
    {
        if (string.IsNullOrWhiteSpace(tieuDe))
        {
            return "(Không có tiêu đề)";
        }

        return tieuDe.Trim();
    }
}
