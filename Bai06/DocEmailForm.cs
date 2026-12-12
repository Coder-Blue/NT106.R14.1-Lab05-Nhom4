using System.Diagnostics;
using MimeKit;
using NT106.R14._1_Lab05_Nhom4.Common;

namespace NT106.R14._1_Lab05_Nhom4.Bai06;

public partial class DocEmailForm : Form
{
    private readonly DichVuEmail dichVu;
    private readonly MimeMessage thu;

    public DocEmailForm(DichVuEmail dichVu, MimeMessage thu)
    {
        InitializeComponent();
        this.dichVu = dichVu;
        this.thu = thu;
        HienThiEmail();
    }

    private void HienThiEmail()
    {
        string tieuDe = DinhDangEmail.TieuDe(thu.Subject);

        Text = tieuDe;
        lblTieuDeEmail.Text = tieuDe;
        lblFromGiaTri.Text = DinhDangEmail.DiaChi(thu.From);

        string nguoiNhan = DinhDangEmail.DiaChi(thu.To);
        if (thu.Cc.Count > 0)
        {
            nguoiNhan += "     Cc: " + DinhDangEmail.DiaChi(thu.Cc);
        }
        lblToGiaTri.Text = nguoiNhan;
        lblDateGiaTri.Text = DinhDangEmail.ThoiGian(thu.Date);

        // Đưa nội dung HTML vào WebBrowser để hiển thị giống Gmail/Outlook
        webNoiDung.DocumentText = XuLyNoiDung.LayHtmlHienThi(thu);

        HienThiTepDinhKem();
    }

    // ===================== Tệp đính kèm =====================

    private void HienThiTepDinhKem()
    {
        flpTepDinhKem.Controls.Clear();

        foreach (MimeEntity tep in thu.Attachments)
        {
            LinkLabel link = new LinkLabel();
            link.AutoSize = true;
            link.Font = new Font("Segoe UI", 10F);
            link.Margin = new Padding(3, 12, 16, 3);
            link.Text = XuLyNoiDung.LayTenTep(tep);
            link.Tag = tep;
            link.LinkClicked += linkTep_LinkClicked;
            flpTepDinhKem.Controls.Add(link);
        }

        // Không có tệp đính kèm thì ẩn thanh đính kèm
        pnlTepDinhKem.Visible = flpTepDinhKem.Controls.Count > 0;
    }

    private void linkTep_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        LinkLabel? link = sender as LinkLabel;
        MimeEntity? tep = link?.Tag as MimeEntity;
        if (tep == null)
        {
            return;
        }

        using SaveFileDialog hopThoai = new SaveFileDialog();
        hopThoai.Title = "Lưu tệp đính kèm";
        hopThoai.FileName = XuLyNoiDung.LayTenTep(tep);
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            XuLyNoiDung.LuuTepDinhKem(tep, hopThoai.FileName);
            MessageBox.Show(this, "Đã lưu tệp: " + hopThoai.FileName, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không lưu được tệp.\n\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ===================== Reply =====================

    private void btnTraLoi_Click(object sender, EventArgs e)
    {
        if (dichVu.DaDangNhap == false)
        {
            MessageBox.Show(this, "Bạn đã đăng xuất, hãy đăng nhập lại để trả lời email.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SoanEmailForm formSoan = new SoanEmailForm(dichVu, thu);
        formSoan.ShowDialog(this);
    }

    // ===================== Link trong nội dung =====================

    private void webNoiDung_Navigating(object sender, WebBrowserNavigatingEventArgs e)
    {
        // Lần gán DocumentText đầu tiên sẽ điều hướng tới "about:blank" nên cho qua.
        // Link http/https/mailto người dùng bấm thì mở bằng trình duyệt mặc định.
        if (e.Url == null)
        {
            return;
        }

        string scheme = e.Url.Scheme;
        if (scheme == Uri.UriSchemeHttp || scheme == Uri.UriSchemeHttps || scheme == Uri.UriSchemeMailto)
        {
            e.Cancel = true;
            ProcessStartInfo thongTin = new ProcessStartInfo(e.Url.ToString());
            thongTin.UseShellExecute = true;
            Process.Start(thongTin);
        }
    }
}
