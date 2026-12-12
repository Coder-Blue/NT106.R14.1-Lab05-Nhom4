using System.Net.Sockets;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Pop3;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;
using NT106.R14._1_Lab05_Nhom4.Common;

namespace NT106.R14._1_Lab05_Nhom4.Bai03;

public partial class Bai03Form : Form
{
    private const string IMAP_HOST = "imap.gmail.com";
    private const int IMAP_PORT = 993;
    private const string POP3_HOST = "pop.gmail.com";
    private const int POP3_PORT = 995;

    private bool dangTai = false;

    public Bai03Form()
    {
        InitializeComponent();
        CapNhatGiaoThuc();
    }

    private void rdoGiaoThuc_CheckedChanged(object sender, EventArgs e)
    {
        // Sự kiện chạy cho cả nút bị bỏ chọn và nút được chọn, chỉ xử lý 1 lần
        RadioButton? nut = sender as RadioButton;
        if (nut != null && nut.Checked)
        {
            CapNhatGiaoThuc();
        }
    }

    private void CapNhatGiaoThuc()
    {
        if (rdoPop3.Checked)
        {
            lblMayChu.Text = "Máy chủ: " + POP3_HOST + ":" + POP3_PORT + " (SSL)";
            chkRecentMode.Enabled = true;
        }
        else
        {
            lblMayChu.Text = "Máy chủ: " + IMAP_HOST + ":" + IMAP_PORT + " (SSL)";
            chkRecentMode.Enabled = false;
        }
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

    private async Task TaiEmail(string email, string matKhau, int gioiHan)
    {
        bool dungPop3 = rdoPop3.Checked;
        string tenGiaoThuc = dungPop3 ? "POP3" : "IMAP";

        DatTrangThaiDangTai(true);
        lvEmail.Items.Clear();
        lblTotal.Text = "Total: 0";
        lblRecent.Text = "Recent: 0";

        try
        {
            List<string[]> danhSach;
            if (dungPop3)
            {
                // Gmail POP3 mặc định chỉ trả về những thư chưa từng tải bằng POP.
                // Thêm tiền tố "recent:" để lấy lại thư của 30 ngày gần nhất.
                string tenDangNhap = chkRecentMode.Checked ? "recent:" + email : email;
                danhSach = await TaiBangPop3(tenDangNhap, matKhau, gioiHan);
            }
            else
            {
                danhSach = await TaiBangImap(email, matKhau, gioiHan);
            }

            for (int i = 0; i < danhSach.Count; i++)
            {
                lvEmail.Items.Add(new ListViewItem(danhSach[i]));
            }

            if (danhSach.Count == 0)
            {
                lblTrangThai.Text = "Hộp thư không có email nào (" + tenGiaoThuc + ").";
            }
            else
            {
                lblTrangThai.Text = "Đã tải " + danhSach.Count + " email mới nhất bằng " + tenGiaoThuc +
                                    " lúc " + DateTime.Now.ToString("HH:mm:ss") + ".";
            }
        }
        catch (AuthenticationException ex)
        {
            lblTrangThai.Text = "Đăng nhập thất bại.";
            string goiY = dungPop3
                ? "Hãy kiểm tra Email, App Password và đã bật POP trong cài đặt Gmail chưa."
                : "Hãy kiểm tra Email, App Password và IMAP.";
            MessageBox.Show(
                this,
                "Đăng nhập Gmail thất bại. " + goiY + "\n\n" + ex.Message,
                "Lỗi đăng nhập",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (SocketException ex)
        {
            lblTrangThai.Text = "Không kết nối được tới máy chủ " + tenGiaoThuc + ".";
            MessageBox.Show(
                this,
                "Không thể kết nối tới máy chủ " + tenGiaoThuc + ".\n\n" + ex.Message,
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (TimeoutException ex)
        {
            // MailKit báo hết thời gian chờ: thường là do mạng chặn cổng, không phải lỗi tài khoản
            string mayChu = dungPop3 ? POP3_HOST + ":" + POP3_PORT : IMAP_HOST + ":" + IMAP_PORT;
            lblTrangThai.Text = "Hết thời gian chờ máy chủ " + mayChu + ".";
            MessageBox.Show(
                this,
                "Không kết nối được tới " + mayChu + " (máy chủ không phản hồi sau 20 giây).\n\n" +
                "Thường là do mạng đang dùng (Wi-Fi trường, ký túc xá...) hoặc tường lửa / phần mềm diệt virus " +
                "chặn cổng này. Hãy thử đổi sang mạng khác (ví dụ phát 4G từ điện thoại) rồi thử lại.\n\n" + ex.Message,
                "Hết thời gian chờ",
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
            DatTrangThaiDangTai(false);
        }
    }

    // ===================== POP3 =====================

    private async Task<List<string[]>> TaiBangPop3(string tenDangNhap, string matKhau, int gioiHan)
    {
        List<string[]> danhSach = new List<string[]>();

        Pop3Client client = new Pop3Client();
        client.Timeout = 20000;

        try
        {
            lblTrangThai.Text = "Đang kết nối tới " + POP3_HOST + ":" + POP3_PORT + "...";
            await client.ConnectAsync(POP3_HOST, POP3_PORT, true);

            lblTrangThai.Text = "Đang đăng nhập Gmail (POP3)...";
            await client.AuthenticateAsync(tenDangNhap, matKhau);

            // POP3 chỉ có 1 hộp thư, Count là tổng số thư (index 0 là thư cũ nhất)
            int tongSo = client.Count;
            lblTotal.Text = "Total: " + tongSo;
            lblRecent.Text = "Recent: N/A"; // POP3 không có khái niệm Recent như IMAP

            int batDau = tongSo - gioiHan;
            if (batDau < 0)
            {
                batDau = 0;
            }

            int soCanTai = tongSo - batDau;
            if (soCanTai == 0)
            {
                return danhSach;
            }

            // Lệnh TOP: chỉ tải phần header của thư, không tải nội dung và file đính kèm
            lblTrangThai.Text = "Đang tải header của " + soCanTai + " email...";
            IList<HeaderList> dsHeader = await client.GetMessageHeadersAsync(batDau, soCanTai);

            // Duyệt ngược để thư mới nhất nằm trên cùng
            for (int i = dsHeader.Count - 1; i >= 0; i--)
            {
                danhSach.Add(TaoDongTuHeader(dsHeader[i]));
            }

            return danhSach;
        }
        finally
        {
            await NgatKetNoi(client);
        }
    }

    private static string[] TaoDongTuHeader(HeaderList dsHeader)
    {
        // Header.Value đã được giải mã sẵn (=?UTF-8?B?...?= -> tiếng Việt)
        string tieuDe = DinhDangEmail.TieuDe(dsHeader[HeaderId.Subject]);

        string nguoiGui = "(Không rõ)";
        Header? headerFrom = dsHeader.FirstOrDefault(h => h.Id == HeaderId.From);
        if (headerFrom != null && InternetAddressList.TryParse(headerFrom.RawValue, out InternetAddressList? dsNguoiGui))
        {
            nguoiGui = DinhDangEmail.DiaChi(dsNguoiGui);
        }

        string thoiGian = "";
        if (DateUtils.TryParse(dsHeader[HeaderId.Date], out DateTimeOffset ngayGui))
        {
            thoiGian = DinhDangEmail.ThoiGian(ngayGui);
        }

        return new string[] { tieuDe, nguoiGui, thoiGian };
    }

    // ===================== IMAP (giống Bài 02) =====================

    private async Task<List<string[]>> TaiBangImap(string email, string matKhau, int gioiHan)
    {
        List<string[]> danhSach = new List<string[]>();

        ImapClient client = new ImapClient();
        client.Timeout = 20000;

        try
        {
            lblTrangThai.Text = "Đang kết nối tới " + IMAP_HOST + ":" + IMAP_PORT + "...";
            await client.ConnectAsync(IMAP_HOST, IMAP_PORT, true);

            lblTrangThai.Text = "Đang đăng nhập Gmail (IMAP)...";
            await client.AuthenticateAsync(email, matKhau);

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

            if (tongSo == 0)
            {
                return danhSach;
            }

            // Fetch Envelope chỉ lấy From/Subject/Date nên nhanh hơn GetMessage từng thư
            lblTrangThai.Text = "Đang tải danh sách email...";
            IList<IMessageSummary> dsTomTat = await inbox.FetchAsync(batDau, tongSo - 1, MessageSummaryItems.Envelope);

            for (int i = dsTomTat.Count - 1; i >= 0; i--)
            {
                Envelope? thongTin = dsTomTat[i].Envelope;
                danhSach.Add(new string[]
                {
                    DinhDangEmail.TieuDe(thongTin?.Subject),
                    DinhDangEmail.DiaChi(thongTin?.From),
                    DinhDangEmail.ThoiGian(thongTin?.Date)
                });
            }

            return danhSach;
        }
        finally
        {
            await NgatKetNoi(client);
        }
    }

    // ===================== Tiện ích =====================

    private static async Task NgatKetNoi(MailService client)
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
    }

    private void DatTrangThaiDangTai(bool dangChay)
    {
        dangTai = dangChay;
        btnLogin.Enabled = !dangChay;
        txtEmail.Enabled = !dangChay;
        txtPassword.Enabled = !dangChay;
        numSoLuong.Enabled = !dangChay;
        grpGiaoThuc.Enabled = !dangChay;
    }

    private void Bai03Form_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (dangTai)
        {
            e.Cancel = true;
            MessageBox.Show(this, "Vui lòng đợi tải email xong rồi hãy đóng cửa sổ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
