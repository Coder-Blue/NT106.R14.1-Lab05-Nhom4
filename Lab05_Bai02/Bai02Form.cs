using System.Net.Sockets;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;

namespace NT106.R14._1_Lab05_Nhom4.Bai02;

public partial class Bai02Form : Form
{
    private sealed record ThongTinEmail(string TieuDe, string NguoiGui, string ThoiGian);

    private const string ImapHost = "imap.gmail.com";
    private const int ImapPort = 993;

    private CancellationTokenSource? nguonHuy;

    public Bai02Form() => InitializeComponent();

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        var email = txtEmail.Text.Trim();
        var matKhau = txtPassword.Text.Replace(" ", string.Empty).Trim();
        var gioiHan = (int)numSoLuong.Value;

        if (!LaEmailHopLe(email))
        {
            MessageBox.Show(this, "Địa chỉ Email không hợp lệ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtEmail.Focus();
            return;
        }

        if (matKhau.Length == 0)
        {
            MessageBox.Show(this, "Vui lòng nhập mật khẩu ứng dụng (App Password).", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }

        await TaiEmailAsync(email, matKhau, gioiHan);
    }

    private async Task TaiEmailAsync(string email, string matKhau, int gioiHan)
    {
        var nguon = new CancellationTokenSource();
        nguonHuy = nguon;

        DatTrangThaiNhap(false);
        lblTrangThai.Text = $"Đang kết nối tới {ImapHost}:{ImapPort}...";

        using var client = new ImapClient { Timeout = 20000 };

        try
        {
            await client.ConnectAsync(ImapHost, ImapPort, SecureSocketOptions.SslOnConnect, nguon.Token);
            if (IsDisposed)
            {
                return;
            }

            lblTrangThai.Text = "Đang xác thực tài khoản Gmail...";
            await client.AuthenticateAsync(email, matKhau, nguon.Token);
            if (IsDisposed)
            {
                return;
            }

            lblTrangThai.Text = "Đang mở hộp thư đến (Inbox)...";
            var inbox = client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadOnly, nguon.Token);
            if (IsDisposed)
            {
                return;
            }

            var tongSo = inbox.Count;
            var ganDay = inbox.Recent;
            lblTotal.Text = $"Total: {tongSo}";
            lblRecent.Text = $"Recent: {ganDay}";

            var danhSach = new List<ThongTinEmail>();
            var batDau = Math.Max(0, tongSo - gioiHan);
            var soCanTai = tongSo - batDau;

            for (var i = tongSo - 1; i >= batDau; i--)
            {
                var thu = await inbox.GetMessageAsync(i, nguon.Token);
                if (IsDisposed)
                {
                    return;
                }

                var tieuDe = string.IsNullOrWhiteSpace(thu.Subject)
                    ? "(Không có tiêu đề)"
                    : thu.Subject.Trim();
                var nguoiGui = thu.From.Count > 0
                    ? thu.From.ToString()
                    : "(Không rõ)";
                var thoiGian = thu.Date != DateTimeOffset.MinValue
                    ? thu.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss")
                    : string.Empty;

                danhSach.Add(new ThongTinEmail(tieuDe, nguoiGui, thoiGian));
                lblTrangThai.Text = $"Đang tải email {danhSach.Count}/{soCanTai}...";
            }

            HienThiDanhSach(danhSach);
            lblTrangThai.Text = soCanTai == 0
                ? "Hộp thư đến hiện không có email nào."
                : $"Đã tải {danhSach.Count}/{tongSo} email mới nhất từ Inbox lúc {DateTime.Now:HH:mm:ss}.";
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
                "Đăng nhập Gmail thất bại. Hãy kiểm tra Email, App Password và đảm bảo IMAP đã được bật.\n\n" +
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

            lblTrangThai.Text = "Lỗi kết nối IMAP.";
            MessageBox.Show(
                this,
                $"Không thể kết nối tới {ImapHost}:{ImapPort}.\n\n{ex.Message}",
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

            lblTrangThai.Text = "Đọc email thất bại.";
            MessageBox.Show(this, "Không thể đọc hộp thư: " + ex.Message, "Lỗi",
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
                DatTrangThaiNhap(true);
            }
        }
    }

    private void HienThiDanhSach(List<ThongTinEmail> danhSach)
    {
        lvEmail.BeginUpdate();
        lvEmail.Items.Clear();

        foreach (var email in danhSach)
        {
            var dong = new ListViewItem(email.TieuDe);
            dong.SubItems.Add(email.NguoiGui);
            dong.SubItems.Add(email.ThoiGian);
            dong.Tag = email;
            lvEmail.Items.Add(dong);
        }

        lvEmail.EndUpdate();
    }

    private void DatTrangThaiNhap(bool choPhep)
    {
        txtEmail.Enabled = choPhep;
        txtPassword.Enabled = choPhep;
        numSoLuong.Enabled = choPhep;
        btnLogin.Enabled = choPhep;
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

    private void Bai02Form_FormClosing(object sender, FormClosingEventArgs e) => nguonHuy?.Cancel();

    private void numSoLuong_ValueChanged(object sender, EventArgs e)
    {

    }
}
