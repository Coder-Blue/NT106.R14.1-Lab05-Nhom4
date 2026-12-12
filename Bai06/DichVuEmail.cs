using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using NT106.R14._1_Lab05_Nhom4.Common;

namespace NT106.R14._1_Lab05_Nhom4.Bai06;

// Giữ kết nối IMAP (đọc mail) và thông tin SMTP (gửi mail) trong lúc đăng nhập.
// Tách riêng khỏi Form để code giao diện gọn hơn.
public class DichVuEmail : IDisposable
{
    private readonly ImapClient imap = new ImapClient();

    // MailKit không cho chạy 2 lệnh cùng lúc trên 1 kết nối nên dùng semaphore để xếp hàng
    private readonly SemaphoreSlim khoa = new SemaphoreSlim(1, 1);

    private string matKhau = "";
    private string imapHost = "";
    private int imapPort;

    public string TaiKhoan { get; private set; } = "";
    public string SmtpHost { get; private set; } = "";
    public int SmtpPort { get; private set; }
    public int TongSoEmail { get; private set; }

    // Đã đăng nhập = đã có tài khoản (nếu kết nối IMAP bị rớt sẽ tự kết nối lại)
    public bool DaDangNhap
    {
        get { return TaiKhoan != ""; }
    }

    public DichVuEmail()
    {
        imap.Timeout = 20000;
    }

    // ===================== Đăng nhập / Đăng xuất =====================

    public async Task DangNhap(string taiKhoan, string matKhau, string imapHost, int imapPort,
        string smtpHost, int smtpPort)
    {
        await khoa.WaitAsync();
        try
        {
            // SecureSocketOptions.Auto: port 993/465 -> SSL ngay, port khác (587) -> STARTTLS
            await imap.ConnectAsync(imapHost, imapPort, SecureSocketOptions.Auto);
            await imap.AuthenticateAsync(taiKhoan, matKhau);

            TaiKhoan = taiKhoan;
            this.matKhau = matKhau;
            this.imapHost = imapHost;
            this.imapPort = imapPort;
            SmtpHost = smtpHost;
            SmtpPort = smtpPort;
        }
        catch
        {
            if (imap.IsConnected)
            {
                await imap.DisconnectAsync(true);
            }
            throw;
        }
        finally
        {
            khoa.Release();
        }
    }

    public async Task DangXuat()
    {
        await khoa.WaitAsync();
        try
        {
            if (imap.IsConnected)
            {
                await imap.DisconnectAsync(true); // gửi lệnh LOGOUT rồi đóng kết nối
            }
        }
        finally
        {
            TaiKhoan = "";
            matKhau = "";
            TongSoEmail = 0;
            khoa.Release();
        }
    }

    // ===================== Duyệt mail =====================

    // Lấy "gioiHan" email mới nhất trong Inbox, thư mới nhất đứng đầu
    public async Task<List<ThongTinEmail>> LayDanhSachEmail(int gioiHan)
    {
        await khoa.WaitAsync();
        try
        {
            IMailFolder inbox = await MoInbox();
            TongSoEmail = inbox.Count;

            List<ThongTinEmail> danhSach = new List<ThongTinEmail>();
            if (inbox.Count == 0)
            {
                return danhSach;
            }

            int batDau = inbox.Count - gioiHan;
            if (batDau < 0)
            {
                batDau = 0;
            }

            // UniqueId: để mở đúng thư khi double-click
            // Envelope: From, Subject, Date - Flags: biết thư đã đọc (\Seen) hay chưa
            IList<IMessageSummary> dsTomTat = await inbox.FetchAsync(batDau, inbox.Count - 1,
                MessageSummaryItems.UniqueId | MessageSummaryItems.Envelope | MessageSummaryItems.Flags);

            for (int i = dsTomTat.Count - 1; i >= 0; i--)
            {
                IMessageSummary tomTat = dsTomTat[i];
                Envelope? thongTin = tomTat.Envelope;

                ThongTinEmail email = new ThongTinEmail();
                email.ViTri = tomTat.Index;
                email.Uid = tomTat.UniqueId;
                email.NguoiGui = DinhDangEmail.DiaChi(thongTin?.From);
                email.TieuDe = DinhDangEmail.TieuDe(thongTin?.Subject);
                email.ThoiGian = DinhDangEmail.ThoiGian(thongTin?.Date);
                email.DaDoc = tomTat.Flags.HasValue && tomTat.Flags.Value.HasFlag(MessageFlags.Seen);
                danhSach.Add(email);
            }

            return danhSach;
        }
        finally
        {
            khoa.Release();
        }
    }

    // Tải toàn bộ 1 email (header + nội dung + tệp đính kèm) và đánh dấu đã đọc
    public async Task<MimeMessage> LayEmail(UniqueId uid)
    {
        await khoa.WaitAsync();
        try
        {
            IMailFolder inbox = await MoInbox();
            MimeMessage thu = await inbox.GetMessageAsync(uid);
            await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true); // giống Gmail: mở thư = đã đọc
            return thu;
        }
        finally
        {
            khoa.Release();
        }
    }

    // Mở Inbox ở chế độ ReadWrite (cần để đánh dấu đã đọc).
    // Nếu server đã ngắt kết nối (để lâu không dùng) thì tự đăng nhập lại.
    private async Task<IMailFolder> MoInbox()
    {
        if (imap.IsConnected == false)
        {
            await imap.ConnectAsync(imapHost, imapPort, SecureSocketOptions.Auto);
            await imap.AuthenticateAsync(TaiKhoan, matKhau);
        }

        IMailFolder inbox = imap.Inbox;
        if (inbox.IsOpen == false || inbox.Access != FolderAccess.ReadWrite)
        {
            await inbox.OpenAsync(FolderAccess.ReadWrite);
        }
        else
        {
            await imap.NoOpAsync(); // lệnh NOOP: server báo lại số thư mới (nếu có)
        }

        return inbox;
    }

    // ===================== Gửi mail =====================

    // Mỗi lần gửi mở 1 kết nối SMTP mới rồi đóng lại
    public async Task GuiEmail(MimeMessage thu)
    {
        SmtpClient smtp = new SmtpClient();
        smtp.Timeout = 30000;

        try
        {
            await smtp.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.Auto);
            await smtp.AuthenticateAsync(TaiKhoan, matKhau);
            await smtp.SendAsync(thu);
        }
        finally
        {
            if (smtp.IsConnected)
            {
                try
                {
                    await smtp.DisconnectAsync(true);
                }
                catch
                {
                }
            }

            smtp.Dispose();
        }
    }

    public void Dispose()
    {
        imap.Dispose();
        khoa.Dispose();
    }
}
