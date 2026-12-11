using System.Net.Sockets;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using MimeKit;
using NT106.R14._1_Lab05_Nhom4.Common;

namespace NT106.R14._1_Lab05_Nhom4.Bai05;

public partial class Bai05Form : Form
{
    private const string IMAP_HOST = "imap.gmail.com";
    private const int IMAP_PORT = 993;

    private static readonly HttpClient http = TaoHttpClient();

    private readonly List<MonAn> tatCaMonAn = new List<MonAn>();
    private CancellationTokenSource? nguonHuy;
    private bool dangTai = false;

    public Bai05Form()
    {
        InitializeComponent();

        try
        {
            CoSoDuLieuMonAn.KhoiTao();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                "Không khởi tạo được cơ sở dữ liệu.\n\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        TaiDanhSachMonAn();
    }

    private static HttpClient TaoHttpClient()
    {
        HttpClient client = new HttpClient();
        client.Timeout = TimeSpan.FromSeconds(15);
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) NT106-Lab05");
        return client;
    }

    private static string LayThuMucHinh()
    {
        return Path.Combine(AppContext.BaseDirectory, "Bai05", "hinh-anh");
    }

    private void TaiDanhSachMonAn()
    {
        tatCaMonAn.Clear();
        tatCaMonAn.AddRange(CoSoDuLieuMonAn.LayDanhSach());
        HienThiDanhSach();
    }

    private void HienThiDanhSach()
    {
        if (IsDisposed)
        {
            return;
        }

        string tuKhoa = txtTimKiem.Text.Trim();
        int soHienThi = 0;

        lvMonAn.BeginUpdate();
        lvMonAn.Items.Clear();

        for (int i = 0; i < tatCaMonAn.Count; i++)
        {
            MonAn mon = tatCaMonAn[i];
            if (tuKhoa.Length > 0 && KhongKhop(mon, tuKhoa))
            {
                continue;
            }

            ListViewItem dong = new ListViewItem(mon.TenMonAn);
            dong.SubItems.Add(mon.NguoiDongGop);
            dong.SubItems.Add(mon.NgayThem == DateTime.MinValue ? "" : mon.NgayThem.ToString("dd/MM/yyyy HH:mm"));
            dong.Tag = mon;
            lvMonAn.Items.Add(dong);
            soHienThi++;
        }

        lvMonAn.EndUpdate();
        CanChinhCot();

        if (tuKhoa.Length == 0)
        {
            lblTongMon.Text = tatCaMonAn.Count + " món ăn";
        }
        else
        {
            lblTongMon.Text = soHienThi + "/" + tatCaMonAn.Count + " món ăn";
        }

        if (lvMonAn.Items.Count > 0)
        {
            lvMonAn.Items[0].Selected = true;
            lvMonAn.Items[0].Focused = true;
            HienThiMon(lvMonAn.Items[0].Tag as MonAn);
        }
        else
        {
            HienThiMon(null);
        }

        CapNhatNut();
    }

    private static bool KhongKhop(MonAn mon, string tuKhoa)
    {
        bool khopTen = mon.TenMonAn.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0;
        bool khopNguoi = mon.NguoiDongGop.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0;
        return khopTen == false && khopNguoi == false;
    }

    private void lvMonAn_SelectedIndexChanged(object sender, EventArgs e)
    {
        HienThiMonDangChon();
        CapNhatNut();
    }

    private MonAn? LayMonDangChon()
    {
        if (lvMonAn.SelectedItems.Count == 0)
        {
            return null;
        }

        return lvMonAn.SelectedItems[0].Tag as MonAn;
    }

    private void HienThiMonDangChon()
    {
        HienThiMon(LayMonDangChon());
    }

    private void HienThiMon(MonAn? mon)
    {
        if (IsDisposed)
        {
            return;
        }

        if (mon == null)
        {
            lblTenMon.Text = "Chưa chọn món.";
            lblNguoiDongGop.Text = "";
            lblNgayThem.Text = "";
            Image? hinhCu = picMonAn.Image;
            picMonAn.Image = null;
            hinhCu?.Dispose();
            return;
        }

        lblTenMon.Text = mon.TenMonAn;
        lblNguoiDongGop.Text = "Đóng góp bởi: " + mon.NguoiDongGop;
        lblNgayThem.Text = mon.NgayThem == DateTime.MinValue
            ? ""
            : "Thêm lúc: " + mon.NgayThem.ToString("dd/MM/yyyy HH:mm");

        Image? hinh = TaiHinhMon(mon.HinhAnh);
        Image? hinhDangHienThi = picMonAn.Image;
        picMonAn.Image = hinh;
        hinhDangHienThi?.Dispose();
    }

    private static Image? TaiHinhMon(string tenFile)
    {
        string duongDan = Path.Combine(LayThuMucHinh(), tenFile);
        if (!File.Exists(duongDan))
        {
            duongDan = Path.Combine(LayThuMucHinh(), "default.png");
        }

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

    private void CanChinhCot()
    {
        if (lvMonAn.Columns.Count < 3)
        {
            return;
        }

        int rong = lvMonAn.ClientSize.Width - 6;
        if (rong <= 0)
        {
            return;
        }

        colMonAn.Width = (int)(rong * 0.40);
        colNguoiDongGop.Width = (int)(rong * 0.33);
        colNgayThem.Width = rong - colMonAn.Width - colNguoiDongGop.Width;
    }

    private void CapNhatNut()
    {        if (IsDisposed)
        {
            return;
        }

        btnTaiDongGop.Enabled = dangTai == false;
        btnHuyTai.Enabled = dangTai;
        btnXoaMon.Enabled = dangTai == false && LayMonDangChon() != null;
        btnChonNgauNhien.Enabled = dangTai == false && tatCaMonAn.Count > 0;
    }

    private void txtTimKiem_TextChanged(object sender, EventArgs e)
    {
        HienThiDanhSach();
    }

    private async void btnChonNgauNhien_Click(object sender, EventArgs e)
    {
        if (tatCaMonAn.Count == 0)
        {
            MessageBox.Show(this, "Chưa có món ăn nào trong cơ sở dữ liệu.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        btnChonNgauNhien.Enabled = false;

        try
        {
            Random random = new Random();
            for (int i = 0; i < 10; i++)
            {
                MonAn tam = tatCaMonAn[random.Next(tatCaMonAn.Count)];
                HienThiMon(tam);
                lblTrangThai.Text = "Đang chọn món...";
                await Task.Delay(45);
            }

            MonAn monChon = tatCaMonAn[random.Next(tatCaMonAn.Count)];
            HienThiMon(monChon);
            ChonMonTrongDanhSach(monChon);
            lblTrangThai.Text = "Hôm nay ăn: " + monChon.TenMonAn + " (đóng góp bởi " + monChon.NguoiDongGop + ").";
        }
        finally
        {
            if (IsDisposed == false)
            {
                btnChonNgauNhien.Enabled = tatCaMonAn.Count > 0;
            }
        }
    }

    private void ChonMonTrongDanhSach(MonAn mon)
    {
        foreach (ListViewItem dong in lvMonAn.Items)
        {
            if (dong.Tag is MonAn monTrongDanhSach && monTrongDanhSach.IDMA == mon.IDMA)
            {
                dong.Selected = true;
                dong.Focused = true;
                lvMonAn.EnsureVisible(dong.Index);
                return;
            }
        }
    }

    private void btnXoaMon_Click(object sender, EventArgs e)
    {
        MonAn? mon = LayMonDangChon();
        if (mon == null)
        {
            MessageBox.Show(this, "Vui lòng chọn món ăn cần xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult luaChon = MessageBox.Show(
            this,
            "Xóa món \"" + mon.TenMonAn + "\" khỏi cơ sở dữ liệu?",
            "Xác nhận",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (luaChon != DialogResult.Yes)
        {
            return;
        }

        try
        {
            CoSoDuLieuMonAn.XoaMonAn(mon.IDMA);
            TaiDanhSachMonAn();
            lblTrangThai.Text = "Đã xóa món " + mon.TenMonAn + ".";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không xóa được món ăn.\n\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnTaiDongGop_Click(object sender, EventArgs e)
    {
        if (dangTai)
        {
            return;
        }

        string email = txtEmail.Text.Trim();
        string matKhau = txtPassword.Text.Replace(" ", "").Trim();

        if (KiemTraEmail.LaHopLe(email) == false)
        {
            MessageBox.Show(this, "Địa chỉ Gmail không hợp lệ.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtEmail.Focus();
            return;
        }

        if (matKhau.Length == 0)
        {
            MessageBox.Show(this, "Vui lòng nhập App Password của Gmail.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }

        await TaiDongGopAsync(
            email,
            matKhau,
            (int)numGioiHan.Value,
            chkChiChuaDoc.Checked,
            chkDanhDauDaDoc.Checked);
    }

    private async Task TaiDongGopAsync(
        string email,
        string matKhau,
        int gioiHan,
        bool chiChuaDoc,
        bool danhDauDaDoc)
    {
        CancellationTokenSource nguon = new CancellationTokenSource();
        nguonHuy = nguon;
        dangTai = true;
        CapNhatNut();
        lblTrangThai.Text = "Đang kết nối tới " + IMAP_HOST + ":" + IMAP_PORT + "...";

        int soEmailDongGop = 0;
        int soMonThem = 0;
        int soMonDaCo = 0;
        int soEmailLoi = 0;

        ImapClient client = new ImapClient();
        client.Timeout = 20000;

        try
        {
            await client.ConnectAsync(IMAP_HOST, IMAP_PORT, SecureSocketOptions.SslOnConnect, nguon.Token);

            lblTrangThai.Text = "Đang đăng nhập Gmail...";
            await client.AuthenticateAsync(email, matKhau, nguon.Token);

            IMailFolder inbox = client.Inbox;
            await inbox.OpenAsync(
                danhDauDaDoc ? FolderAccess.ReadWrite : FolderAccess.ReadOnly,
                nguon.Token);

            lblTrangThai.Text = "Đang tìm email đóng góp...";
            SearchQuery dieuKien = chiChuaDoc ? SearchQuery.NotSeen : SearchQuery.All;
            IList<UniqueId> dsUid = await inbox.SearchAsync(dieuKien, nguon.Token);

            int batDau = dsUid.Count - gioiHan;
            if (batDau < 0)
            {
                batDau = 0;
            }

            for (int i = dsUid.Count - 1; i >= batDau; i--)
            {
                if (nguon.Token.IsCancellationRequested)
                {
                    break;
                }

                UniqueId uid = dsUid[i];
                MimeMessage thu = await inbox.GetMessageAsync(uid, nguon.Token);
                if (IsDisposed)
                {
                    return;
                }

                if (DongGopHelper.TieuDeHopLe(thu.Subject) == false)
                {
                    continue;
                }

                string maEmail = LayMaEmail(thu, uid);
                if (CoSoDuLieuMonAn.DaXuLy(maEmail))
                {
                    continue;
                }

                string nguoiDongGop = DongGopHelper.LayTenNguoiDongGop(thu);
                string noiDung = DongGopHelper.LayNoiDung(thu);
                List<DongDongGop> dsDong = DongGopHelper.TachNoiDung(noiDung);

                if (dsDong.Count == 0)
                {
                    soEmailLoi++;
                    lblTrangThai.Text = "Bỏ qua email không đúng cấu trúc: " + (thu.Subject ?? "");
                    continue;
                }

                int soThemTrongEmail = 0;
                int soDaCoTrongEmail = 0;

                for (int j = 0; j < dsDong.Count; j++)
                {
                    DongDongGop dong = dsDong[j];
                    string tenHinh = await XuLyHinhAnhAsync(thu, dong.HinhAnh, nguon.Token);
                    bool themDuoc = CoSoDuLieuMonAn.ThemMonAn(
                        dong.TenMonAn, tenHinh, nguoiDongGop, maEmail);

                    if (themDuoc)
                    {
                        soThemTrongEmail++;
                        soMonThem++;
                    }
                    else
                    {
                        soDaCoTrongEmail++;
                        soMonDaCo++;
                    }
                }

                soEmailDongGop++;

                if (soThemTrongEmail > 0 || soDaCoTrongEmail > 0)
                {
                    CoSoDuLieuMonAn.DanhDauDaXuLy(maEmail);

                    if (danhDauDaDoc)
                    {
                        StoreFlagsRequest yeuCau = new StoreFlagsRequest(StoreAction.Add, MessageFlags.Seen);
                        await inbox.StoreAsync(uid, yeuCau, nguon.Token);
                    }
                }

                lblTrangThai.Text = "Đã xử lý " + soEmailDongGop + " email đóng góp...";
            }

            txtTimKiem.Clear();
            TaiDanhSachMonAn();

            lblTrangThai.Text = "Đã xử lý " + soEmailDongGop + " email: thêm " + soMonThem + " món, bỏ qua " + soMonDaCo + " món đã có.";
            MessageBox.Show(
                this,
                "Đã xử lý " + soEmailDongGop + " email đóng góp.\n" +
                "Thêm mới: " + soMonThem + " món.\n" +
                "Đã có trong cơ sở dữ liệu: " + soMonDaCo + " món.\n" +
                "Email không đúng cấu trúc: " + soEmailLoi + ".",
                "Kết quả tải đóng góp",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (OperationCanceledException)
        {
            lblTrangThai.Text = "Đã hủy tải đóng góp.";
        }
        catch (AuthenticationException ex)
        {
            lblTrangThai.Text = "Đăng nhập Gmail thất bại.";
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
            lblTrangThai.Text = "Tải đóng góp thất bại.";
            MessageBox.Show(
                this,
                "Không thể tải đóng góp.\n\n" + ex.Message,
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
            nguonHuy = null;
            nguon.Dispose();
            dangTai = false;

            if (IsDisposed == false)
            {
                TaiDanhSachMonAn();
                CapNhatNut();
            }
        }
    }

    private static string LayMaEmail(MimeMessage thu, UniqueId uid)
    {
        if (!string.IsNullOrWhiteSpace(thu.MessageId))
        {
            return thu.MessageId;
        }

        return "UID-" + uid.Id;
    }

    private static async Task<string> XuLyHinhAnhAsync(
        MimeMessage thu,
        string hinh,
        CancellationToken token)
    {
        string thuMuc = LayThuMucHinh();
        if (!Directory.Exists(thuMuc))
        {
            Directory.CreateDirectory(thuMuc);
        }

        if (!string.IsNullOrWhiteSpace(hinh))
        {
            Uri? diaChi;
            if (Uri.TryCreate(hinh, UriKind.Absolute, out diaChi) &&
                (diaChi.Scheme == Uri.UriSchemeHttp || diaChi.Scheme == Uri.UriSchemeHttps))
            {
                string? tenTai = await TaiAnhTuUrlAsync(hinh, token);
                if (tenTai != null)
                {
                    return tenTai;
                }
            }
            else
            {
                string tenFile = Path.GetFileName(hinh);
                if (File.Exists(Path.Combine(thuMuc, tenFile)))
                {
                    return tenFile;
                }
            }
        }

        string? tenDinhKem = await LuuAnhDinhKemAsync(thu, hinh, token);
        if (tenDinhKem != null)
        {
            return tenDinhKem;
        }

        return "default.png";
    }

    private static async Task<string?> TaiAnhTuUrlAsync(string url, CancellationToken token)
    {
        try
        {
            using HttpResponseMessage phanHoi = await http.GetAsync(
                url, HttpCompletionOption.ResponseHeadersRead, token);
            phanHoi.EnsureSuccessStatusCode();

            byte[] duLieu = await phanHoi.Content.ReadAsByteArrayAsync(token);
            string phanMoRong = Path.GetExtension(new Uri(url).AbsolutePath);
            string tenFile = TaoTenFileAnh(phanMoRong);
            string duongDan = Path.Combine(LayThuMucHinh(), tenFile);

            await File.WriteAllBytesAsync(duongDan, duLieu, token);
            if (LaAnhHopLe(duongDan))
            {
                return tenFile;
            }

            File.Delete(duongDan);
            return null;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return null;
        }
    }

    private static async Task<string?> LuuAnhDinhKemAsync(
        MimeMessage thu,
        string hinh,
        CancellationToken token)
    {
        string tenCanTim = Path.GetFileName(hinh);

        foreach (MimeEntity tep in thu.Attachments)
        {
            if (tep is MimePart phan == false)
            {
                continue;
            }

            string tenTep = phan.FileName ?? "";
            if (tenTep.Length == 0)
            {
                continue;
            }

            if (tenCanTim.Length > 0 &&
                tenTep.Equals(tenCanTim, StringComparison.OrdinalIgnoreCase) == false)
            {
                continue;
            }

            if (tenCanTim.Length == 0 && LaTenAnh(tenTep) == false)
            {
                continue;
            }

            if (phan.Content == null)
            {
                continue;
            }

            string tenFile = TaoTenFileAnh(Path.GetExtension(tenTep));
            string duongDan = Path.Combine(LayThuMucHinh(), tenFile);

            using (FileStream luong = new FileStream(duongDan, FileMode.Create, FileAccess.Write))
            {
                await phan.Content.DecodeToAsync(luong, token);
            }

            if (LaAnhHopLe(duongDan))
            {
                return tenFile;
            }

            File.Delete(duongDan);
        }

        return null;
    }

    private static string TaoTenFileAnh(string phanMoRong)
    {
        string moRong = phanMoRong.ToLowerInvariant();
        if (moRong != ".jpg" && moRong != ".jpeg" && moRong != ".png" &&
            moRong != ".gif" && moRong != ".bmp")
        {
            moRong = ".jpg";
        }

        string ngauNhien = Guid.NewGuid().ToString("N").Substring(0, 6);
        return "email-" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ngauNhien + moRong;
    }

    private static bool LaTenAnh(string tenFile)
    {
        string moRong = Path.GetExtension(tenFile).ToLowerInvariant();
        return moRong == ".jpg" || moRong == ".jpeg" || moRong == ".png" ||
               moRong == ".gif" || moRong == ".bmp";
    }

    private static bool LaAnhHopLe(string duongDan)
    {
        try
        {
            using FileStream luong = new FileStream(duongDan, FileMode.Open, FileAccess.Read);
            using Image hinh = Image.FromStream(luong);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private void btnHuyTai_Click(object sender, EventArgs e)
    {
        if (nguonHuy == null)
        {
            return;
        }

        btnHuyTai.Enabled = false;
        lblTrangThai.Text = "Đang hủy tải đóng góp...";
        nguonHuy.Cancel();
    }

    private void Bai05Form_FormClosing(object sender, FormClosingEventArgs e)
    {
        nguonHuy?.Cancel();
    }

    private void Bai05Form_FormClosed(object sender, FormClosedEventArgs e)
    {
        Image? hinh = picMonAn.Image;
        picMonAn.Image = null;
        hinh?.Dispose();
    }
}
