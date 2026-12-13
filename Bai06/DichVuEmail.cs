using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using NT106.R14._1_Lab05_Nhom4.Common;

namespace NT106.R14._1_Lab05_Nhom4.Bai06;

public class DichVuEmail : IDisposable
{
    public string TaiKhoan = "";
    public string SmtpHost = "";
    public int SmtpPort = 0;
    public int TongSoEmail = 0;

    private readonly ImapClient imap = new ImapClient();
    private readonly SemaphoreSlim khoa = new SemaphoreSlim(1, 1);

    private string matKhau = "";
    private string imapHost = "";
    private int imapPort = 0;

    public DichVuEmail()
    {
        imap.Timeout = 20000;
    }

    public bool DaDangNhap()
    {
        return TaiKhoan != "";
    }

    public async Task DangNhap(
        string taiKhoan,
        string matKhau,
        string imapHost,
        int imapPort,
        string smtpHost,
        int smtpPort)
    {
        await khoa.WaitAsync();
        try
        {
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
                await imap.DisconnectAsync(true);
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

            IList<IMessageSummary> dsTomTat = await inbox.FetchAsync(
                batDau,
                inbox.Count - 1,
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

    public async Task<MimeMessage> LayEmail(UniqueId uid)
    {
        await khoa.WaitAsync();
        try
        {
            IMailFolder inbox = await MoInbox();
            MimeMessage thu = await inbox.GetMessageAsync(uid);
            await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true);
            return thu;
        }
        finally
        {
            khoa.Release();
        }
    }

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
            await imap.NoOpAsync();
        }

        return inbox;
    }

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
