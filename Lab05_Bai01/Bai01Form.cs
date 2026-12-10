using System.Net.Sockets;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace NT106.R14._1_Lab05_Nhom4.Bai01;

public partial class Bai01Form : Form
{
    private const string SmtpHost = "smtp.gmail.com";
    private const int SmtpPort = 465;

    private CancellationTokenSource? nguonHuy;

    public Bai01Form() => InitializeComponent();

    private async void btnSend_Click(object sender, EventArgs e)
    {
        var nguoiGui = txtFrom.Text.Trim();
        var matKhau = txtPassword.Text.Replace(" ", string.Empty).Trim();
        var nguoiNhan = txtTo.Text.Trim();
        var tieuDe = txtSubject.Text.Trim();
        var noiDung = txtBody.Text;

        if (!LaEmailHopLe(nguoiGui))
        {
            MessageBox.Show(this, "Địa chỉ email người gửi (From) không hợp lệ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFrom.Focus();
            return;
        }

        if (matKhau.Length == 0)
        {
            MessageBox.Show(this, "Vui lòng nhập mật khẩu ứng dụng (App Password).", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }

        if (!LaEmailHopLe(nguoiNhan))
        {
            MessageBox.Show(this, "Địa chỉ email người nhận (To) không hợp lệ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTo.Focus();
            return;
        }

        if (tieuDe.Length == 0)
        {
            MessageBox.Show(this, "Vui lòng nhập tiêu đề email (Subject).", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSubject.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(noiDung))
        {
            MessageBox.Show(this, "Vui lòng nhập nội dung email (Body).", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBody.Focus();
            return;
        }

        await GuiEmailAsync(nguoiGui, matKhau, nguoiNhan, tieuDe, noiDung);
    }

    private async Task GuiEmailAsync(
        string nguoiGui,
        string matKhau,
        string nguoiNhan,
        string tieuDe,
        string noiDung)
    {
        var nguon = new CancellationTokenSource();
        nguonHuy = nguon;

        btnSend.Enabled = false;
        lblTrangThai.Text = $"Đang kết nối tới {SmtpHost}:{SmtpPort}...";

        using var client = new SmtpClient { Timeout = 20000 };

        try
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(string.Empty, nguoiGui));
            email.To.Add(new MailboxAddress(string.Empty, nguoiNhan));
            email.Subject = tieuDe;
            email.Body = new TextPart("plain") { Text = noiDung };

            await client.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.SslOnConnect, nguon.Token);
            if (IsDisposed)
            {
                return;
            }

            lblTrangThai.Text = "Đang xác thực tài khoản Gmail...";
            await client.AuthenticateAsync(nguoiGui, matKhau, nguon.Token);
            if (IsDisposed)
            {
                return;
            }

            lblTrangThai.Text = "Đang gửi email...";
            await client.SendAsync(email, nguon.Token);
            if (IsDisposed)
            {
                return;
            }

            lblTrangThai.Text = $"Đã gửi email tới {nguoiNhan} lúc {DateTime.Now:HH:mm:ss}.";
            MessageBox.Show(this, "Gửi email thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (OperationCanceledException) when (nguon.IsCancellationRequested)
        {
        }
        catch (AuthenticationException ex)
        {
            if (IsDisposed)
            {
                return;
            }

            lblTrangThai.Text = "Xác thực thất bại.";
            MessageBox.Show(
                this,
                "Đăng nhập Gmail thất bại. Hãy kiểm tra email và App Password (cần bật xác minh 2 bước).\n\n" +
                ex.Message,
                "Lỗi xác thực",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex) when (ex is SocketException or IOException or ServiceNotConnectedException or ProtocolException or TimeoutException)
        {
            if (IsDisposed)
            {
                return;
            }

            lblTrangThai.Text = "Lỗi kết nối SMTP.";
            MessageBox.Show(
                this,
                $"Không thể kết nối tới {SmtpHost}:{SmtpPort}.\n\n{ex.Message}",
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            if (IsDisposed)
            {
                return;
            }

            lblTrangThai.Text = "Gửi email thất bại.";
            MessageBox.Show(this, "Không thể gửi email: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    // Bỏ qua lỗi khi ngắt kết nối dọn dẹp.
                }
            }

            nguonHuy = null;
            nguon.Dispose();

            if (!IsDisposed)
            {
                btnSend.Enabled = true;
            }
        }
    }

    private static bool LaEmailHopLe(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Contains(' '))
        {
            return false;
        }

        if (!MailboxAddress.TryParse(email, out var diaChi))
        {
            return false;
        }

        var viTri = diaChi.Address.IndexOf('@');
        return viTri > 0 &&
               viTri < diaChi.Address.Length - 1 &&
               diaChi.Address.IndexOf('.', viTri + 1) > viTri + 1 &&
               !diaChi.Address.EndsWith('.');
    }

    private void Bai01Form_FormClosing(object sender, FormClosingEventArgs e) => nguonHuy?.Cancel();
}
