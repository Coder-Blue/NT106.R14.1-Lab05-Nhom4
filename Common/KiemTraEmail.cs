using MimeKit;

namespace NT106.R14._1_Lab05_Nhom4.Common;

public static class KiemTraEmail
{
    public static bool LaHopLe(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        if (email.Contains(' '))
        {
            return false;
        }

        MailboxAddress? diaChi;
        if (MailboxAddress.TryParse(email, out diaChi) == false || diaChi == null)
        {
            return false;
        }

        string chuoi = diaChi.Address;
        int viTriA = chuoi.IndexOf('@');
        if (viTriA <= 0)
        {
            return false;
        }

        if (viTriA == chuoi.Length - 1)
        {
            return false;
        }

        if (chuoi.EndsWith("."))
        {
            return false;
        }

        int viTriCham = chuoi.IndexOf('.', viTriA + 1);
        if (viTriCham <= viTriA + 1)
        {
            return false;
        }

        return true;
    }
}
