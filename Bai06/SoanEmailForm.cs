using System.Net.Sockets;
using System.Text;
using MailKit.Security;
using MimeKit;
using NT106.R14._1_Lab05_Nhom4.Common;

namespace NT106.R14._1_Lab05_Nhom4.Bai06;

public partial class SoanEmailForm : Form
{
    private const long GIOI_HAN_DINH_KEM = 25L * 1024 * 1024;

    private readonly DichVuEmail dichVu;
    private readonly MimeMessage? thuGoc;
    private readonly List<string> dsDuongDanTep = new List<string>();
    private bool dangGui = false;

    public SoanEmailForm(DichVuEmail dichVu, MimeMessage? thuGoc)
    {
        InitializeComponent();
        this.dichVu = dichVu;
        this.thuGoc = thuGoc;

        txtFrom.Text = dichVu.TaiKhoan;
        if (thuGoc != null)
        {
            ChuanBiTraLoi(thuGoc);
        }
    }


    private void ChuanBiTraLoi(MimeMessage thu)
    {
        Text = "Reply";
        lblTieuDe.Text = "TRẢ LỜI EMAIL";

        InternetAddressList dsTraLoi = thu.ReplyTo.Count > 0 ? thu.ReplyTo : thu.From;
        List<string> dsDiaChi = new List<string>();
        foreach (MailboxAddress hopThu in dsTraLoi.Mailboxes)
        {
            dsDiaChi.Add(hopThu.Address);
        }
        txtTo.Text = string.Join(", ", dsDiaChi);

        string tieuDe = thu.Subject ?? "";
        if (tieuDe.StartsWith("Re:", StringComparison.OrdinalIgnoreCase))
        {
            txtSubject.Text = tieuDe;
        }
        else
        {
            txtSubject.Text = "Re: " + tieuDe;
        }

        StringBuilder trichDan = new StringBuilder();
        trichDan.AppendLine();
        trichDan.AppendLine();
        trichDan.AppendLine("Vào " + DinhDangEmail.ThoiGian(thu.Date) + ", " + DinhDangEmail.DiaChi(thu.From) + " đã viết:");
        string[] dsDong = XuLyNoiDung.LayVanBan(thu).Split('\n');
        foreach (string dong in dsDong)
        {
            trichDan.AppendLine("> " + dong.TrimEnd('\r'));
        }

        txtBody.Text = trichDan.ToString();
        ActiveControl = txtBody;
        txtBody.SelectionStart = 0;
    }


    private void btnBrowse_Click(object sender, EventArgs e)
    {
        using OpenFileDialog hopThoai = new OpenFileDialog();
        hopThoai.Title = "Chọn tệp đính kèm";
        hopThoai.Multiselect = true;
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        foreach (string duongDan in hopThoai.FileNames)
        {
            if (dsDuongDanTep.Contains(duongDan))
            {
                continue;
            }

            dsDuongDanTep.Add(duongDan);
            long kichThuocKb = new FileInfo(duongDan).Length / 1024;
            lstTepDinhKem.Items.Add(Path.GetFileName(duongDan) + "  (" + kichThuocKb.ToString("N0") + " KB)");
        }
    }

    private void btnXoaTep_Click(object sender, EventArgs e)
    {
        int viTri = lstTepDinhKem.SelectedIndex;
        if (viTri < 0)
        {
            return;
        }

        dsDuongDanTep.RemoveAt(viTri);
        lstTepDinhKem.Items.RemoveAt(viTri);
    }


    private async void btnSend_Click(object sender, EventArgs e)
    {
        string loi = KiemTraDuLieu(out InternetAddressList dsNguoiNhan);
        if (loi != "")
        {
            MessageBox.Show(this, loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (txtSubject.Text.Trim().Length == 0)
        {
            DialogResult chon = MessageBox.Show(this, "Email chưa có tiêu đề. Vẫn gửi?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (chon != DialogResult.Yes)
            {
                return;
            }
        }

        dangGui = true;
        btnSend.Enabled = false;
        UseWaitCursor = true;
        lblTrangThai.Text = "Đang gửi email qua " + dichVu.SmtpHost + ":" + dichVu.SmtpPort + "...";
        bool guiThanhCong = false;

        try
        {
            MimeMessage thu = TaoEmail(dsNguoiNhan);
            await dichVu.GuiEmail(thu);

            lblTrangThai.Text = "Đã gửi email lúc " + DateTime.Now.ToString("HH:mm:ss") + ".";
            MessageBox.Show(this, "Gửi email thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            guiThanhCong = true;
        }
        catch (AuthenticationException ex)
        {
            lblTrangThai.Text = "Xác thực SMTP thất bại.";
            MessageBox.Show(this, "Xác thực SMTP thất bại. Hãy kiểm tra App Password.\n\n" + ex.Message,
                "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (SocketException ex)
        {
            lblTrangThai.Text = "Không kết nối được tới máy chủ SMTP.";
            MessageBox.Show(this, "Không thể kết nối tới " + dichVu.SmtpHost + ":" + dichVu.SmtpPort + ".\n\n" + ex.Message,
                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            lblTrangThai.Text = "Gửi email thất bại.";
            MessageBox.Show(this, "Không thể gửi email.\n\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            dangGui = false;
            if (IsDisposed == false)
            {
                btnSend.Enabled = true;
                UseWaitCursor = false;
            }
        }

        if (guiThanhCong)
        {
            DialogResult = DialogResult.OK;
        }
    }

    private string KiemTraDuLieu(out InternetAddressList dsNguoiNhan)
    {
        dsNguoiNhan = new InternetAddressList();

        string[] dsChuoi = txtTo.Text.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string chuoi in dsChuoi)
        {
            string diaChi = chuoi.Trim();
            if (diaChi.Length == 0)
            {
                continue;
            }

            if (KiemTraEmail.LaHopLe(diaChi) == false)
            {
                return "Địa chỉ người nhận không hợp lệ: " + diaChi;
            }

            dsNguoiNhan.Add(MailboxAddress.Parse(diaChi));
        }

        if (dsNguoiNhan.Count == 0)
        {
            return "Vui lòng nhập địa chỉ người nhận (To).";
        }

        if (string.IsNullOrWhiteSpace(txtBody.Text) && dsDuongDanTep.Count == 0)
        {
            return "Vui lòng nhập nội dung email (Body) hoặc chọn tệp đính kèm.";
        }

        long tongDungLuong = 0;
        foreach (string duongDan in dsDuongDanTep)
        {
            if (File.Exists(duongDan) == false)
            {
                return "Không tìm thấy tệp đính kèm: " + duongDan;
            }

            tongDungLuong += new FileInfo(duongDan).Length;
        }

        if (tongDungLuong > GIOI_HAN_DINH_KEM)
        {
            return "Tổng dung lượng tệp đính kèm vượt quá 25 MB (giới hạn của Gmail).";
        }

        return "";
    }

    private MimeMessage TaoEmail(InternetAddressList dsNguoiNhan)
    {
        MimeMessage thu = new MimeMessage();
        thu.From.Add(new MailboxAddress(txtName.Text.Trim(), dichVu.TaiKhoan));
        thu.To.AddRange(dsNguoiNhan);
        thu.Subject = txtSubject.Text.Trim();

        if (thuGoc != null && string.IsNullOrEmpty(thuGoc.MessageId) == false)
        {
            thu.InReplyTo = thuGoc.MessageId;
            foreach (string maThu in thuGoc.References)
            {
                thu.References.Add(maThu);
            }
            thu.References.Add(thuGoc.MessageId);
        }

        BodyBuilder builder = new BodyBuilder();
        if (chkHtml.Checked)
        {
            builder.HtmlBody = txtBody.Text;
        }
        else
        {
            builder.TextBody = txtBody.Text;
        }

        foreach (string duongDan in dsDuongDanTep)
        {
            builder.Attachments.Add(duongDan);
        }

        thu.Body = builder.ToMessageBody();
        return thu;
    }

    private void SoanEmailForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (dangGui)
        {
            e.Cancel = true;
            MessageBox.Show(this, "Vui lòng đợi gửi email xong rồi hãy đóng cửa sổ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
