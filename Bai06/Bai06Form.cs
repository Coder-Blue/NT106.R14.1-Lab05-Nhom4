using System.Net.Sockets;
using MailKit.Security;
using MimeKit;
using NT106.R14._1_Lab05_Nhom4.Common;

namespace NT106.R14._1_Lab05_Nhom4.Bai06;

public partial class Bai06Form : Form
{
    private readonly DichVuEmail dichVu = new DichVuEmail();
    private Font? fontChuaDoc = null; // thư chưa đọc in đậm giống Gmail
    private bool dangXuLy = false;

    public Bai06Form()
    {
        InitializeComponent();
        CapNhatGiaoDien(false);
    }

    // ===================== Đăng nhập =====================

    private async void btnDangNhap_Click(object sender, EventArgs e)
    {
        string taiKhoan = txtTaiKhoan.Text.Trim();
        string matKhau = txtMatKhau.Text.Replace(" ", "");
        string imapHost = txtImapHost.Text.Trim();
        string smtpHost = txtSmtpHost.Text.Trim();

        if (KiemTraEmail.LaHopLe(taiKhoan) == false)
        {
            MessageBox.Show(this, "Địa chỉ Email không hợp lệ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (matKhau.Length == 0)
        {
            MessageBox.Show(this, "Vui lòng nhập mật khẩu ứng dụng (App Password).", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (imapHost.Length == 0 || smtpHost.Length == 0)
        {
            MessageBox.Show(this, "Vui lòng nhập máy chủ IMAP và SMTP.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DatTrangThaiXuLy(true, "Đang đăng nhập " + imapHost + "...");
        try
        {
            await dichVu.DangNhap(taiKhoan, matKhau, imapHost, (int)numImapPort.Value,
                smtpHost, (int)numSmtpPort.Value);

            CapNhatGiaoDien(true);
            await TaiDanhSachEmail();
        }
        catch (AuthenticationException ex)
        {
            lblTrangThai.Text = "Đăng nhập thất bại.";
            MessageBox.Show(
                this,
                "Đăng nhập Gmail thất bại. Hãy kiểm tra Email và App Password.\n\n" + ex.Message,
                "Lỗi đăng nhập",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (SocketException ex)
        {
            lblTrangThai.Text = "Không kết nối được tới máy chủ IMAP.";
            MessageBox.Show(
                this,
                "Không thể kết nối tới " + imapHost + ":" + numImapPort.Value + ".\n\n" + ex.Message,
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            lblTrangThai.Text = "Đăng nhập thất bại.";
            MessageBox.Show(this, "Có lỗi khi đăng nhập.\n\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            DatTrangThaiXuLy(false, null);
        }
    }

    // ===================== Đăng xuất =====================

    private async void btnDangXuat_Click(object sender, EventArgs e)
    {
        DatTrangThaiXuLy(true, "Đang đăng xuất...");
        try
        {
            await dichVu.DangXuat();
        }
        catch (Exception ex)
        {
            // Lỗi khi đăng xuất (mất mạng...) thì vẫn đưa về trạng thái chưa đăng nhập
            MessageBox.Show(this, "Có lỗi khi đăng xuất.\n\n" + ex.Message, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        finally
        {
            lvEmail.Items.Clear();
            txtMatKhau.Clear();
            CapNhatGiaoDien(false);
            DatTrangThaiXuLy(false, "Đã đăng xuất.");
        }
    }

    // ===================== Duyệt mail =====================

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        DatTrangThaiXuLy(true, "Đang tải lại hộp thư...");
        try
        {
            await TaiDanhSachEmail();
        }
        catch (Exception ex)
        {
            lblTrangThai.Text = "Tải danh sách email thất bại.";
            MessageBox.Show(this, "Không tải được danh sách email.\n\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            DatTrangThaiXuLy(false, null);
        }
    }

    private async Task TaiDanhSachEmail()
    {
        lblTrangThai.Text = "Đang tải danh sách email...";
        List<ThongTinEmail> danhSach = await dichVu.LayDanhSachEmail((int)numSoLuong.Value);

        if (fontChuaDoc == null)
        {
            fontChuaDoc = new Font(lvEmail.Font, FontStyle.Bold);
        }

        int soChuaDoc = 0;
        lvEmail.BeginUpdate();
        lvEmail.Items.Clear();
        for (int i = 0; i < danhSach.Count; i++)
        {
            ThongTinEmail email = danhSach[i];

            ListViewItem dong = new ListViewItem(email.ViTri.ToString());
            dong.SubItems.Add(email.NguoiGui);
            dong.SubItems.Add(email.TieuDe);
            dong.SubItems.Add(email.ThoiGian);
            dong.Tag = email; // lưu lại để biết UID khi double-click

            if (email.DaDoc == false)
            {
                dong.Font = fontChuaDoc;
                soChuaDoc++;
            }

            lvEmail.Items.Add(dong);
        }
        lvEmail.EndUpdate();

        lblTrangThai.Text = dichVu.TaiKhoan + " - Inbox có " + dichVu.TongSoEmail + " email, đang hiện " +
                            danhSach.Count + " email mới nhất (" + soChuaDoc + " chưa đọc). Cập nhật lúc " +
                            DateTime.Now.ToString("HH:mm:ss") + ".";
    }

    // ===================== Đọc mail cụ thể =====================

    private async void lvEmail_ItemActivate(object sender, EventArgs e)
    {
        // ItemActivate xảy ra khi double-click (hoặc nhấn Enter) vào 1 dòng
        if (dangXuLy || lvEmail.SelectedItems.Count == 0)
        {
            return;
        }

        ListViewItem dong = lvEmail.SelectedItems[0];
        ThongTinEmail? email = dong.Tag as ThongTinEmail;
        if (email == null)
        {
            return;
        }

        DatTrangThaiXuLy(true, "Đang tải nội dung email...");
        try
        {
            MimeMessage thu = await dichVu.LayEmail(email.Uid);
            email.DaDoc = true;
            dong.Font = lvEmail.Font; // đã đọc thì bỏ in đậm
            lblTrangThai.Text = "Đã mở: " + email.TieuDe;

            DocEmailForm formDoc = new DocEmailForm(dichVu, thu);
            formDoc.Show(this);
        }
        catch (Exception ex)
        {
            lblTrangThai.Text = "Không mở được email.";
            MessageBox.Show(this, "Không mở được email.\n\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            DatTrangThaiXuLy(false, null);
        }
    }

    // ===================== Gửi mail =====================

    private void btnGuiMail_Click(object sender, EventArgs e)
    {
        using SoanEmailForm formSoan = new SoanEmailForm(dichVu, null);
        formSoan.ShowDialog(this);
    }

    // ===================== Trạng thái giao diện =====================

    // Chưa đăng nhập: giống Hình 1 trong đề. Đã đăng nhập: giống Hình 2.
    private void CapNhatGiaoDien(bool daDangNhap)
    {
        txtTaiKhoan.ReadOnly = daDangNhap;
        txtMatKhau.ReadOnly = daDangNhap;
        txtImapHost.Enabled = !daDangNhap;
        numImapPort.Enabled = !daDangNhap;
        txtSmtpHost.Enabled = !daDangNhap;
        numSmtpPort.Enabled = !daDangNhap;

        btnDangNhap.Visible = !daDangNhap;
        btnGuiMail.Visible = daDangNhap;
        btnRefresh.Visible = daDangNhap;
        btnDangXuat.Visible = daDangNhap;

        AcceptButton = daDangNhap ? null : btnDangNhap;
    }

    private void DatTrangThaiXuLy(bool dangChay, string? trangThai)
    {
        dangXuLy = dangChay;
        grpDangNhap.Enabled = !dangChay;
        UseWaitCursor = dangChay;

        if (trangThai != null)
        {
            lblTrangThai.Text = trangThai;
        }
    }

    private void Bai06Form_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (dangXuLy)
        {
            e.Cancel = true;
            MessageBox.Show(this, "Vui lòng đợi thao tác hiện tại xong rồi hãy đóng cửa sổ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void Bai06Form_FormClosed(object sender, FormClosedEventArgs e)
    {
        dichVu.Dispose();
        fontChuaDoc?.Dispose();
    }
}
