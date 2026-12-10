using System.Net.Sockets;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;
using NT106.R14._1_Lab05_Nhom4.Common;

namespace NT106.R14._1_Lab05_Nhom4.Bai02;

public partial class Bai02Form : Form
{
    private const string IMAP_HOST = "imap.gmail.com";
    private const int IMAP_PORT = 993;

    private bool dangTai = false;

    public Bai02Form()
    {
        InitializeComponent();
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string matKhau = txtPassword.Text.Replace(" ", "");
        int gioiHan = (int)numSoLuong.Value;

        string loi = KiemTraDuLieu(email, matKhau);
        if (loi != "")
        {
            MessageBox.Show(this, loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await TaiEmail(email, matKhau, gioiHan);
    }

    private static string KiemTraDuLieu(string email, string matKhau)
    {
        if (KiemTraEmail.LaHopLe(email) == false)
        {
            return "Địa chỉ Email không hợp lệ.";
        }

        if (matKhau.Length == 0)
        {
            return "Vui lòng nhập mật khẩu ứng dụng (App Password).";
        }

        return "";
    }

    private static string[] TaoDongEmail(MimeMessage thu)
    {
        string tieuDe = thu.Subject ?? "";
        if (string.IsNullOrWhiteSpace(tieuDe))
        {
            tieuDe = "(Không có tiêu đề)";
        }
        else
        {
            tieuDe = tieuDe.Trim();
        }

        string nguoiGui = thu.From.ToString();
        if (string.IsNullOrWhiteSpace(nguoiGui))
        {
            nguoiGui = "(Không rõ)";
        }

        string thoiGian = "";
        if (thu.Date != DateTimeOffset.MinValue)
        {
            thoiGian = thu.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss");
        }

        return new string[] { tieuDe, nguoiGui, thoiGian };
    }

    private async Task TaiEmail(string email, string matKhau, int gioiHan)
    {
        dangTai = true;
        btnLogin.Enabled = false;
        txtEmail.Enabled = false;
        txtPassword.Enabled = false;
        numSoLuong.Enabled = false;
        lblTrangThai.Text = "Đang kết nối tới " + IMAP_HOST + ":" + IMAP_PORT + "...";

        ImapClient client = new ImapClient();
        client.Timeout = 20000;

        try
        {
            await client.ConnectAsync(IMAP_HOST, IMAP_PORT, true);

            lblTrangThai.Text = "Đang đăng nhập Gmail...";
            await client.AuthenticateAsync(email, matKhau);

            lblTrangThai.Text = "Đang mở hộp thư đến...";
            IMailFolder inbox = client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadOnly);

            int tongSo = inbox.Count;
            lblTotal.Text = "Total: " + tongSo;
            lblRecent.Text = "Recent: " + inbox.Recent;

            int batDau = tongSo - gioiHan;
            if (batDau < 0)
            {
                batDau = 0;
            }

            int soCanTai = tongSo - batDau;
            List<string[]> danhSach = new List<string[]>();

            for (int i = tongSo - 1; i >= batDau; i--)
            {
                MimeMessage thu = await inbox.GetMessageAsync(i);
                danhSach.Add(TaoDongEmail(thu));
                lblTrangThai.Text = "Đang tải email " + danhSach.Count + "/" + soCanTai + "...";
            }

            lvEmail.Items.Clear();
            for (int i = 0; i < danhSach.Count; i++)
            {
                ListViewItem dong = new ListViewItem(danhSach[i]);
                lvEmail.Items.Add(dong);
            }

            if (soCanTai == 0)
            {
                lblTrangThai.Text = "Hộp thư đến không có email nào.";
            }
            else
            {
                lblTrangThai.Text = "Đã tải " + danhSach.Count + "/" + tongSo + " email mới nhất lúc " + DateTime.Now.ToString("HH:mm:ss") + ".";
            }
        }
        catch (AuthenticationException ex)
        {
            lblTrangThai.Text = "Đăng nhập thất bại.";
            MessageBox.Show(
                this,
                "Đăng nhập Gmail thất bại. Hãy kiểm tra Email, App Password và IMAP.\n\n" + ex.Message,
                "Lỗi đăng nhập",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (SocketException ex)
        {
            lblTrangThai.Text = "Không kết nối được tới máy chủ IMAP.";
            MessageBox.Show(
                this,
                "Không thể kết nối tới " + IMAP_HOST + ":" + IMAP_PORT + ".\n\n" + ex.Message,
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            lblTrangThai.Text = "Đọc email thất bại.";
            MessageBox.Show(
                this,
                "Không thể đọc hộp thư.\n\n" + ex.Message,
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
            dangTai = false;
            btnLogin.Enabled = true;
            txtEmail.Enabled = true;
            txtPassword.Enabled = true;
            numSoLuong.Enabled = true;
        }
    }

    private void Bai02Form_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (dangTai)
        {
            e.Cancel = true;
            MessageBox.Show(this, "Vui lòng đợi tải email xong rồi hãy đóng cửa sổ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
