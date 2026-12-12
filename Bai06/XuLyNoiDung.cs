using System.Net;
using System.Text.RegularExpressions;
using MimeKit;

namespace NT106.R14._1_Lab05_Nhom4.Bai06;

public static class XuLyNoiDung
{
    // Lấy nội dung để hiển thị trong WebBrowser: ưu tiên phần HTML,
    // nếu email chỉ có chữ thường thì bọc vào thẻ <pre>
    public static string LayHtmlHienThi(MimeMessage thu)
    {
        if (string.IsNullOrEmpty(thu.HtmlBody) == false)
        {
            return thu.HtmlBody;
        }

        string vanBan = thu.TextBody ?? "(Email không có nội dung)";
        return "<html><head><meta charset=\"utf-8\"></head>" +
               "<body style=\"font-family:Segoe UI;font-size:14px\">" +
               "<pre style=\"white-space:pre-wrap;font-family:Segoe UI\">" +
               WebUtility.HtmlEncode(vanBan) +
               "</pre></body></html>";
    }

    // Lấy nội dung dạng chữ thường (dùng để trích dẫn khi Reply)
    public static string LayVanBan(MimeMessage thu)
    {
        if (string.IsNullOrEmpty(thu.TextBody) == false)
        {
            return thu.TextBody;
        }

        if (string.IsNullOrEmpty(thu.HtmlBody) == false)
        {
            string html = Regex.Replace(thu.HtmlBody, "<(style|script)[^>]*>.*?</\\1>", "",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);
            html = Regex.Replace(html, "<br\\s*/?>|</p>|</div>", "\n", RegexOptions.IgnoreCase);
            html = Regex.Replace(html, "<[^>]+>", "");
            return WebUtility.HtmlDecode(html).Trim();
        }

        return "";
    }

    public static string LayTenTep(MimeEntity tepDinhKem)
    {
        if (tepDinhKem is MessagePart)
        {
            return "email-dinh-kem.eml"; // thư được chuyển tiếp dưới dạng tệp đính kèm
        }

        string? ten = tepDinhKem.ContentDisposition?.FileName;
        if (string.IsNullOrEmpty(ten))
        {
            ten = tepDinhKem.ContentType.Name;
        }

        if (string.IsNullOrEmpty(ten))
        {
            ten = "tep-dinh-kem.bin";
        }

        return ten;
    }

    // Ghi tệp đính kèm ra đĩa (giải mã base64 / quoted-printable về dữ liệu gốc)
    public static void LuuTepDinhKem(MimeEntity tepDinhKem, string duongDan)
    {
        using FileStream luong = File.Create(duongDan);

        if (tepDinhKem is MessagePart phanThu && phanThu.Message != null)
        {
            phanThu.Message.WriteTo(luong);
        }
        else if (tepDinhKem is MimePart phan && phan.Content != null)
        {
            phan.Content.DecodeTo(luong);
        }
    }
}
