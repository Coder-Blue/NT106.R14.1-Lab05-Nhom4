using System.Globalization;
using System.Net;
using System.Net.Sockets;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using NT106.R14._1_Lab05_Nhom4.Common;

namespace NT106.R14._1_Lab05_Nhom4.Bai04;

public partial class Bai04Form : Form
{
    private const string SMTP_HOST = "smtp.gmail.com";
    private const int SMTP_PORT = 465;

    private static readonly decimal[] GIA_VE = { 70000, 100000, 150000 };

    private readonly ImageList anhPhim = new ImageList();
    private Phim? phimDangChon;
    private bool dangGui = false;

    public Bai04Form()
    {
        InitializeComponent();

        anhPhim.ImageSize = new Size(100, 158);
        anhPhim.ColorDepth = ColorDepth.Depth32Bit;
        lvPhim.LargeImageList = anhPhim;

        cboLoaiGhe.SelectedIndex = 0;
        TaiDanhSachPhim();
        CapNhatSoGhe();
        CapNhatTongTien();

        if (lvPhim.Items.Count > 0)
        {
            ChonPhim(lvPhim.Items[0].Tag as Phim);
        }
    }

    private void TaiDanhSachPhim()
    {
        List<Phim> danhSach = KhoPhim.LayDanhSach();

        lvPhim.BeginUpdate();
        lvPhim.Items.Clear();
        anhPhim.Images.Clear();

        for (int i = 0; i < danhSach.Count; i++)
        {
            Phim phim = danhSach[i];
            Image? hinh = TaiHinh(LayDuongDanAnh(phim.HinhAnh));
            if (hinh != null)
            {
                anhPhim.Images.Add(phim.TenPhim, hinh);
            }

            ListViewItem dong = new ListViewItem(phim.TenPhim, phim.TenPhim);
            dong.Tag = phim;
            lvPhim.Items.Add(dong);
        }

        lvPhim.EndUpdate();

        if (lvPhim.Items.Count > 0)
        {
            lvPhim.Items[0].Selected = true;
            lvPhim.Items[0].Focused = true;
        }
    }

    private static string LayDuongDanAnh(string tenFile)
    {
        string thuMuc = Path.Combine(AppContext.BaseDirectory, "Bai04", "hinh-anh");
        string duongDan = Path.Combine(thuMuc, tenFile);
        if (File.Exists(duongDan))
        {
            return duongDan;
        }

        return Path.Combine(thuMuc, "default-poster.png");
    }

    private static Image? TaiHinh(string duongDan)
    {
        if (!File.Exists(duongDan))
        {
            return null;
        }

        try
        {
            using FileStream luong = new FileStream(duongDan, FileMode.Open, FileAccess.Read);
            using Image hinh = Image.FromStream(luong);
            return new Bitmap(hinh);
        }
        catch
        {
            return null;
        }
    }

    private void lvPhim_SelectedIndexChanged(object sender, EventArgs e)
    {
        ChonPhim(LayPhimDangChon());
    }

    private void ChonPhim(Phim? phim)
    {
        phimDangChon = phim;

        if (phim == null)
        {
            lblPhimChon.Text = "Chưa chọn phim.";
            lblThongTinPhim.Text = "";
            return;
        }

        lblPhimChon.Text = "Phim: " + phim.TenPhim;
        lblThongTinPhim.Text = phim.TheLoai + " • " + phim.ThoiLuong + " • " + phim.DoTuoi + "\n" + CatNgan(phim.MoTa, 45);
        CapNhatTongTien();
    }

    private static string CatNgan(string noiDung, int doDaiToiDa)
    {
        if (noiDung.Length <= doDaiToiDa)
        {
            return noiDung;
        }

        return noiDung.Substring(0, doDaiToiDa - 3) + "...";
    }

    private Phim? LayPhimDangChon()
    {
        if (lvPhim.SelectedItems.Count == 0)
        {
            return null;
        }

        return lvPhim.SelectedItems[0].Tag as Phim;
    }

    private decimal LayGiaVe()
    {
        int chiSo = cboLoaiGhe.SelectedIndex;
        if (chiSo < 0 || chiSo >= GIA_VE.Length)
        {
            return GIA_VE[0];
        }

        return GIA_VE[chiSo];
    }

    private static string TaoSoGhe(string loaiGhe, int soLuong)
    {
        string tienTo = "A";
        if (loaiGhe.Contains("VIP", StringComparison.OrdinalIgnoreCase))
        {
            tienTo = "B";
        }
        else if (loaiGhe.Contains("đôi", StringComparison.OrdinalIgnoreCase))
        {
            tienTo = "C";
        }

        List<string> danhSach = new List<string>();
        for (int i = 1; i <= soLuong; i++)
        {
            danhSach.Add(tienTo + i);
        }

        return string.Join(", ", danhSach);
    }

    private void CapNhatSoGhe()
    {
        if (cboLoaiGhe.SelectedIndex < 0)
        {
            return;
        }

        txtSoGhe.Text = TaoSoGhe(cboLoaiGhe.Text, (int)numSoLuong.Value);
    }

    private void CapNhatTongTien()
    {
        decimal tongTien = LayGiaVe() * numSoLuong.Value;
        lblTongTien.Text = "Tổng: " + DinhDangTien(tongTien);
    }

    private static string DinhDangTien(decimal tien)
    {
        return tien.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";
    }

    private void cboLoaiGhe_SelectedIndexChanged(object sender, EventArgs e)
    {
        CapNhatSoGhe();
        CapNhatTongTien();
    }

    private void numSoLuong_ValueChanged(object sender, EventArgs e)
    {
        CapNhatSoGhe();
        CapNhatTongTien();
    }

    private static string KiemTraDuLieu(
        Phim? phim,
        string gmail,
        string matKhau,
        string hoTen,
        string emailKhach,
        string dienThoai,
        string soGhe)
    {
        if (phim == null)
        {
            return "Vui lòng chọn một bộ phim.";
        }

        if (KiemTraEmail.LaHopLe(gmail) == false)
        {
            return "Gmail người gửi không hợp lệ.";
        }

        if (matKhau.Length == 0)
        {
            return "Vui lòng nhập App Password của Gmail.";
        }

        if (hoTen.Length == 0)
        {
            return "Vui lòng nhập họ tên khách hàng.";
        }

        if (KiemTraEmail.LaHopLe(emailKhach) == false)
        {
            return "Email khách hàng không hợp lệ.";
        }

        if (dienThoai.Length < 9 || dienThoai.Length > 12)
        {
            return "Số điện thoại không hợp lệ.";
        }

        if (soGhe.Length == 0)
        {
            return "Vui lòng nhập số ghế.";
        }

        return "";
    }

    private async void btnDatVe_Click(object sender, EventArgs e)
    {
        if (dangGui)
        {
            return;
        }

        Phim? phim = phimDangChon;
        string gmail = txtGmail.Text.Trim();
        string matKhau = txtAppPassword.Text.Replace(" ", "").Trim();
        string hoTen = txtHoTen.Text.Trim();
        string emailKhach = txtEmail.Text.Trim();
        string dienThoai = txtDienThoai.Text.Trim();
        string soGhe = txtSoGhe.Text.Trim();
        string loiChuc = txtLoiChuc.Text.Trim();

        string loi = KiemTraDuLieu(phim, gmail, matKhau, hoTen, emailKhach, dienThoai, soGhe);
        if (loi != "")
        {
            MessageBox.Show(this, loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (loiChuc.Length == 0)
        {
            loiChuc = "Chúc bạn có một buổi xem phim thật vui vẻ!";
        }

        await GuiEmailXacNhan(
            phim!,
            gmail,
            matKhau,
            hoTen,
            emailKhach,
            dienThoai,
            soGhe,
            loiChuc,
            (int)numSoLuong.Value,
            cboLoaiGhe.Text);
    }

    private async Task GuiEmailXacNhan(
        Phim phim,
        string gmail,
        string matKhau,
        string hoTen,
        string emailKhach,
        string dienThoai,
        string soGhe,
        string loiChuc,
        int soLuong,
        string loaiGhe)
    {
        dangGui = true;
        btnDatVe.Enabled = false;
        btnLamMoi.Enabled = false;
        lblTrangThai.Text = "Đang kết nối tới " + SMTP_HOST + ":" + SMTP_PORT + "...";

        string maVe = "VE" + DateTime.Now.ToString("yyyyMMddHHmmss");
        decimal tongTien = LayGiaVe() * soLuong;

        SmtpClient client = new SmtpClient();
        client.Timeout = 20000;

        try
        {
            await client.ConnectAsync(SMTP_HOST, SMTP_PORT, true);

            lblTrangThai.Text = "Đang đăng nhập Gmail...";
            await client.AuthenticateAsync(gmail, matKhau);

            lblTrangThai.Text = "Đang gửi email xác nhận...";
            MimeMessage thu = TaoEmailXacNhan(
                phim, gmail, hoTen, emailKhach, dienThoai, soGhe, loiChuc,
                maVe, soLuong, loaiGhe, tongTien);
            await client.SendAsync(thu);

            lblTrangThai.Text = "Đã gửi email xác nhận tới " + emailKhach + " lúc " + DateTime.Now.ToString("HH:mm:ss") + ".";
            MessageBox.Show(
                this,
                "Đặt vé thành công!\n\nMã vé: " + maVe + "\nKhách hàng: " + hoTen + "\nPhim: " + phim.TenPhim + "\nGhế: " + soGhe + "\nEmail xác nhận đã được gửi tới " + emailKhach + ".",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LamMoiThongTin();
        }
        catch (AuthenticationException ex)
        {
            lblTrangThai.Text = "Đăng nhập Gmail thất bại.";
            MessageBox.Show(
                this,
                "Đăng nhập Gmail thất bại. Hãy kiểm tra Gmail và App Password.\n\n" + ex.Message,
                "Lỗi đăng nhập",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (SocketException ex)
        {
            lblTrangThai.Text = "Không kết nối được tới máy chủ SMTP.";
            MessageBox.Show(
                this,
                "Không thể kết nối tới " + SMTP_HOST + ":" + SMTP_PORT + ".\n\n" + ex.Message,
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            lblTrangThai.Text = "Gửi email xác nhận thất bại.";
            MessageBox.Show(
                this,
                "Không thể gửi email xác nhận.\n\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (client.IsConnected)
            {
                try
                {
                    await client.DisconnectAsync(true);
                }
                catch
                {
                }
            }

            client.Dispose();
            dangGui = false;
            btnDatVe.Enabled = true;
            btnLamMoi.Enabled = true;
        }
    }

    private static MimeMessage TaoEmailXacNhan(
        Phim phim,
        string gmail,
        string hoTen,
        string emailKhach,
        string dienThoai,
        string soGhe,
        string loiChuc,
        string maVe,
        int soLuong,
        string loaiGhe,
        decimal tongTien)
    {
        MimeMessage thu = new MimeMessage();
        thu.From.Add(new MailboxAddress("Rạp phim Nhóm 4", gmail));
        thu.To.Add(new MailboxAddress(hoTen, emailKhach));
        thu.Subject = "Xác nhận đặt vé - " + phim.TenPhim;

        BodyBuilder builder = new BodyBuilder();
        builder.HtmlBody = TaoHtmlEmail(
            phim, hoTen, emailKhach, dienThoai, soGhe, loiChuc,
            maVe, soLuong, loaiGhe, tongTien);
        builder.TextBody =
            "XÁC NHẬN ĐẶT VÉ - NHÓM 4 CINEMA\r\n\r\n" +
            "Mã vé: " + maVe + "\r\n" +
            "Khách hàng: " + hoTen + "\r\n" +
            "Email: " + emailKhach + "\r\n" +
            "Điện thoại: " + dienThoai + "\r\n" +
            "Phim: " + phim.TenPhim + "\r\n" +
            "Loại ghế: " + loaiGhe + "\r\n" +
            "Số ghế: " + soGhe + "\r\n" +
            "Số vé: " + soLuong + "\r\n" +
            "Tổng tiền: " + DinhDangTien(tongTien) + "\r\n\r\n" +
            loiChuc + "\r\n";

        string duongDanAnh = LayDuongDanAnh(phim.HinhAnh);
        if (File.Exists(duongDanAnh))
        {
            MimeEntity anh = builder.LinkedResources.Add(duongDanAnh);
            anh.ContentId = "poster@lab05";
        }

        thu.Body = builder.ToMessageBody();
        return thu;
    }

    private static string TaoHtmlEmail(
        Phim phim,
        string hoTen,
        string emailKhach,
        string dienThoai,
        string soGhe,
        string loiChuc,
        string maVe,
        int soLuong,
        string loaiGhe,
        decimal tongTien)
    {
        string tenPhim = WebUtility.HtmlEncode(phim.TenPhim);
        string theLoai = WebUtility.HtmlEncode(phim.TheLoai);
        string thoiLuong = WebUtility.HtmlEncode(phim.ThoiLuong);
        string doTuoi = WebUtility.HtmlEncode(phim.DoTuoi);
        string tenKhach = WebUtility.HtmlEncode(hoTen);
        string email = WebUtility.HtmlEncode(emailKhach);
        string soDienThoai = WebUtility.HtmlEncode(dienThoai);
        string ghe = WebUtility.HtmlEncode(soGhe);
        string loai = WebUtility.HtmlEncode(loaiGhe);
        string chuc = WebUtility.HtmlEncode(loiChuc);
        string ma = WebUtility.HtmlEncode(maVe);

        string html = "";
        html += "<!DOCTYPE html><html><body style=\"margin:0; padding:0; background:#f2f5f8; font-family:Segoe UI,Arial,sans-serif;\">";
        html += "<table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"background:#f2f5f8; padding:24px 0;\"><tr><td align=\"center\">";
        html += "<table width=\"600\" cellpadding=\"0\" cellspacing=\"0\" style=\"background:#ffffff; border-radius:12px; overflow:hidden;\">";
        html += "<tr><td><img src=\"cid:poster@lab05\" width=\"600\" alt=\"Poster phim\" style=\"display:block; width:600px; height:auto;\"></td></tr>";
        html += "<tr><td style=\"background:#234e78; color:#ffffff; padding:18px 24px;\">";
        html += "<div style=\"font-size:12px; letter-spacing:2px;\">NHÓM 4 CINEMA</div>";
        html += "<div style=\"font-size:26px; font-weight:bold; margin-top:4px;\">" + tenPhim + "</div>";
        html += "<div style=\"font-size:14px; margin-top:4px;\">" + theLoai + " • " + thoiLuong + " • " + doTuoi + "</div>";
        html += "</td></tr>";
        html += "<tr><td style=\"padding:24px;\">";
        html += "<h2 style=\"margin:0 0 16px; font-size:20px; color:#234e78;\">XÁC NHẬN ĐẶT VÉ</h2>";
        html += "<p style=\"margin:0 0 16px; font-size:15px; color:#444;\">Xin chào <b>" + tenKhach + "</b>, vé của bạn đã được đặt thành công.</p>";
        html += "<table width=\"100%\" cellpadding=\"8\" cellspacing=\"0\" style=\"border-collapse:collapse; font-size:14px; color:#333;\">";
        html += "<tr><td style=\"border-bottom:1px solid #e5e9ef; color:#666;\">Mã vé</td><td style=\"border-bottom:1px solid #e5e9ef; font-weight:bold;\">" + ma + "</td></tr>";
        html += "<tr><td style=\"border-bottom:1px solid #e5e9ef; color:#666;\">Khách hàng</td><td style=\"border-bottom:1px solid #e5e9ef;\">" + tenKhach + "</td></tr>";
        html += "<tr><td style=\"border-bottom:1px solid #e5e9ef; color:#666;\">Email</td><td style=\"border-bottom:1px solid #e5e9ef;\">" + email + "</td></tr>";
        html += "<tr><td style=\"border-bottom:1px solid #e5e9ef; color:#666;\">Điện thoại</td><td style=\"border-bottom:1px solid #e5e9ef;\">" + soDienThoai + "</td></tr>";
        html += "<tr><td style=\"border-bottom:1px solid #e5e9ef; color:#666;\">Phim</td><td style=\"border-bottom:1px solid #e5e9ef;\">" + tenPhim + "</td></tr>";
        html += "<tr><td style=\"border-bottom:1px solid #e5e9ef; color:#666;\">Loại ghế</td><td style=\"border-bottom:1px solid #e5e9ef;\">" + loai + "</td></tr>";
        html += "<tr><td style=\"border-bottom:1px solid #e5e9ef; color:#666;\">Số ghế</td><td style=\"border-bottom:1px solid #e5e9ef; font-weight:bold;\">" + ghe + "</td></tr>";
        html += "<tr><td style=\"border-bottom:1px solid #e5e9ef; color:#666;\">Số vé</td><td style=\"border-bottom:1px solid #e5e9ef;\">" + soLuong + "</td></tr>";
        html += "<tr><td style=\"color:#666;\">Tổng tiền</td><td style=\"font-weight:bold; color:#be3c3c; font-size:16px;\">" + DinhDangTien(tongTien) + "</td></tr>";
        html += "</table>";
        html += "<div style=\"margin-top:20px; padding:16px; background:#f7f9fc; border-left:4px solid #337ab7; color:#444; font-size:14px;\">" + chuc + "</div>";
        html += "</td></tr>";
        html += "<tr><td style=\"padding:18px 24px; background:#f2f5f8; color:#777; font-size:12px;\">Email được gửi tự động từ ứng dụng Lab 05 - Nhóm 4. Vui lòng không trả lời email này.</td></tr>";
        html += "</table></td></tr></table></body></html>";
        return html;
    }

    private void LamMoiThongTin()
    {
        txtHoTen.Clear();
        txtEmail.Clear();
        txtDienThoai.Clear();
        txtLoiChuc.Text = "Chúc bạn có một buổi xem phim thật vui vẻ!";
        numSoLuong.Value = 1;
        cboLoaiGhe.SelectedIndex = 0;
        CapNhatSoGhe();
        CapNhatTongTien();
        txtHoTen.Focus();
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        LamMoiThongTin();
        lblTrangThai.Text = "Đã làm mới thông tin đặt vé.";
    }

    private void Bai04Form_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (dangGui)
        {
            e.Cancel = true;
            MessageBox.Show(this, "Vui lòng đợi gửi email xong rồi hãy đóng cửa sổ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void Bai04Form_FormClosed(object sender, FormClosedEventArgs e)
    {
        anhPhim.Dispose();
    }
}
