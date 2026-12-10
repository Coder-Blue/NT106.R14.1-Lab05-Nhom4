using System.Net.Sockets;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using NT106.R14._1_Lab05_Nhom4.Common;

namespace NT106.R14._1_Lab05_Nhom4.Bai01;

public partial class Bai01Form : Form
{
    private const string SMTP_HOST = "smtp.gmail.com";
    private const int SMTP_PORT = 465;

    private bool dangGui = false;

    public Bai01Form()
    {
        InitializeComponent();
    }

    private async void btnSend_Click(object sender, EventArgs e)
    {
        string nguoiGui = txtFrom.Text.Trim();
        string matKhau = txtPassword.Text.Replace(" ", "");
        string nguoiNhan = txtTo.Text.Trim();
        string tieuDe = txtSubject.Text.Trim();
        string noiDung = txtBody.Text;

        string loi = KiemTraDuLieu(nguoiGui, matKhau, nguoiNhan, tieuDe, noiDung);
        if (loi != "")
        {
            MessageBox.Show(this, loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await GuiEmail(nguoiGui, matKhau, nguoiNhan, tieuDe, noiDung);
    }

    private static string KiemTraDuLieu(
        string nguoiGui,
        string matKhau,
        string nguoiNhan,
        string tieuDe,
        string noiDung)
    {
        if (KiemTraEmail.LaHopLe(nguoiGui) == false)
        {
            return "Địa chỉ email người gửi (From) không hợp lệ.";
        }

        if (matKhau.Length == 0)
        {
            return "Vui lòng nhập mật khẩu ứng dụng (App Password).";
        }

        if (KiemTraEmail.LaHopLe(nguoiNhan) == false)
        {
            return "Địa chỉ email người nhận (To) không hợp lệ.";
        }

        if (tieuDe.Length == 0)
        {
            return "Vui lòng nhập tiêu đề email (Subject).";
        }

        if (string.IsNullOrWhiteSpace(noiDung))
        {
            return "Vui lòng nhập nội dung email (Body).";
        }

        return "";
    }

    private static MimeMessage TaoEmail(
        string nguoiGui,
        string nguoiNhan,
        string tieuDe,
        string noiDung)
    {
        MimeMessage email = new MimeMessage();
        email.From.Add(new MailboxAddress("", nguoiGui));
        email.To.Add(new MailboxAddress("", nguoiNhan));
        email.Subject = tieuDe;

        TextPart body = new TextPart("plain");
        body.Text = noiDung;
        email.Body = body;

        return email;
    }

    private async Task GuiEmail(
        string nguoiGui,
        string matKhau,
        string nguoiNhan,
        string tieuDe,
        string noiDung)
    {
        dangGui = true;
        btnSend.Enabled = false;
        lblTrangThai.Text = "Đang kết nối tới " + SMTP_HOST + ":" + SMTP_PORT + "...";

        SmtpClient client = new SmtpClient();
        client.Timeout = 20000;

        try
        {
            await client.ConnectAsync(SMTP_HOST, SMTP_PORT, true);

            lblTrangThai.Text = "Đang đăng nhập Gmail...";
            await client.AuthenticateAsync(nguoiGui, matKhau);

            lblTrangThai.Text = "Đang gửi email...";
            await client.SendAsync(TaoEmail(nguoiGui, nguoiNhan, tieuDe, noiDung));

            lblTrangThai.Text = "Đã gửi email tới " + nguoiNhan + " lúc " + DateTime.Now.ToString("HH:mm:ss") + ".";
            MessageBox.Show(this, "Gửi email thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (AuthenticationException ex)
        {
            lblTrangThai.Text = "Đăng nhập thất bại.";
            MessageBox.Show(
                this,
                "Đăng nhập Gmail thất bại. Hãy kiểm tra email và App Password.\n\n" + ex.Message,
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
            lblTrangThai.Text = "Gửi email thất bại.";
            MessageBox.Show(
                this,
                "Không thể gửi email.\n\n" + ex.Message,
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
            btnSend.Enabled = true;
        }
    }

    private void Bai01Form_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (dangGui)
        {
            e.Cancel = true;
            MessageBox.Show(this, "Vui lòng đợi gửi email xong rồi hãy đóng cửa sổ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
