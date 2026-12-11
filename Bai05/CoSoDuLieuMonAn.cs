using Microsoft.Data.Sqlite;

namespace NT106.R14._1_Lab05_Nhom4.Bai05;

public static class CoSoDuLieuMonAn
{
    private const string TEN_DB = "homnayangi.db";

    private static string LayDuongDanDb()
    {
        return Path.Combine(AppContext.BaseDirectory, TEN_DB);
    }

    private static SqliteConnection MoKetNoi()
    {
        SqliteConnection ketNoi = new SqliteConnection("Data Source=" + LayDuongDanDb());
        ketNoi.Open();
        return ketNoi;
    }

    public static void KhoiTao()
    {
        using SqliteConnection ketNoi = MoKetNoi();

        using (SqliteCommand lenh = ketNoi.CreateCommand())
        {
            lenh.CommandText =
                "CREATE TABLE IF NOT EXISTS MonAn (" +
                "IDMA INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "TenMonAn TEXT NOT NULL UNIQUE COLLATE NOCASE, " +
                "HinhAnh TEXT NOT NULL, " +
                "NguoiDongGop TEXT NOT NULL, " +
                "NgayThem TEXT NOT NULL, " +
                "MessageId TEXT);";
            lenh.ExecuteNonQuery();
        }

        using (SqliteCommand lenh = ketNoi.CreateCommand())
        {
            lenh.CommandText =
                "CREATE TABLE IF NOT EXISTS DaXuLy (" +
                "MessageId TEXT PRIMARY KEY, " +
                "NgayXuLy TEXT NOT NULL);";
            lenh.ExecuteNonQuery();
        }

        if (DemMonAn(ketNoi) == 0)
        {
            TaoDuLieuMau(ketNoi);
        }
    }

    private static int DemMonAn(SqliteConnection ketNoi)
    {
        using SqliteCommand lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT COUNT(*) FROM MonAn;";
        return Convert.ToInt32(lenh.ExecuteScalar());
    }

    public static int DemMonAn()
    {
        using SqliteConnection ketNoi = MoKetNoi();
        return DemMonAn(ketNoi);
    }

    private static void TaoDuLieuMau(SqliteConnection ketNoi)
    {
        ThemMonAn(ketNoi, "Bún riêu", "bun-rieu.jpg", "Nguyễn Văn A", "seed-1");
        ThemMonAn(ketNoi, "Bún thịt nướng", "bun-thit-nuong.jpg", "Trần Thị B", "seed-2");
        ThemMonAn(ketNoi, "Cơm tấm sườn trứng", "com-tam.jpg", "Lê Văn C", "seed-3");
        ThemMonAn(ketNoi, "Phở", "pho.jpg", "Nguyễn Văn A", "seed-4");
        ThemMonAn(ketNoi, "Gỏi cuốn", "goi-cuon.jpg", "Trần Thị B", "seed-5");
    }

    private static bool ThemMonAn(
        SqliteConnection ketNoi,
        string tenMon,
        string hinhAnh,
        string nguoiDongGop,
        string messageId)
    {
        using SqliteCommand lenh = ketNoi.CreateCommand();
        lenh.CommandText =
            "INSERT OR IGNORE INTO MonAn (TenMonAn, HinhAnh, NguoiDongGop, NgayThem, MessageId) " +
            "VALUES ($ten, $hinh, $nguoi, $ngay, $message);";
        lenh.Parameters.AddWithValue("$ten", tenMon);
        lenh.Parameters.AddWithValue("$hinh", hinhAnh);
        lenh.Parameters.AddWithValue("$nguoi", nguoiDongGop);
        lenh.Parameters.AddWithValue("$ngay", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        lenh.Parameters.AddWithValue("$message", messageId);
        return lenh.ExecuteNonQuery() > 0;
    }

    public static bool ThemMonAn(
        string tenMon,
        string hinhAnh,
        string nguoiDongGop,
        string messageId)
    {
        using SqliteConnection ketNoi = MoKetNoi();
        return ThemMonAn(ketNoi, tenMon, hinhAnh, nguoiDongGop, messageId);
    }

    public static List<MonAn> LayDanhSach()
    {
        List<MonAn> ketQua = new List<MonAn>();

        using SqliteConnection ketNoi = MoKetNoi();
        using SqliteCommand lenh = ketNoi.CreateCommand();
        lenh.CommandText =
            "SELECT IDMA, TenMonAn, HinhAnh, NguoiDongGop, NgayThem, MessageId " +
            "FROM MonAn ORDER BY TenMonAn COLLATE NOCASE;";

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            MonAn mon = new MonAn();
            mon.IDMA = doc.GetInt32(0);
            mon.TenMonAn = doc.GetString(1);
            mon.HinhAnh = doc.GetString(2);
            mon.NguoiDongGop = doc.GetString(3);

            string ngay = doc.GetString(4);
            DateTime ngayThem;
            if (DateTime.TryParse(ngay, out ngayThem))
            {
                mon.NgayThem = ngayThem;
            }

            mon.MessageId = doc.IsDBNull(5) ? "" : doc.GetString(5);
            ketQua.Add(mon);
        }

        return ketQua;
    }

    public static bool DaXuLy(string messageId)
    {
        if (string.IsNullOrWhiteSpace(messageId))
        {
            return false;
        }

        using SqliteConnection ketNoi = MoKetNoi();
        using SqliteCommand lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT COUNT(*) FROM DaXuLy WHERE MessageId = $message;";
        lenh.Parameters.AddWithValue("$message", messageId);
        return Convert.ToInt32(lenh.ExecuteScalar()) > 0;
    }

    public static void DanhDauDaXuLy(string messageId)
    {
        if (string.IsNullOrWhiteSpace(messageId))
        {
            return;
        }

        using SqliteConnection ketNoi = MoKetNoi();
        using SqliteCommand lenh = ketNoi.CreateCommand();
        lenh.CommandText =
            "INSERT OR IGNORE INTO DaXuLy (MessageId, NgayXuLy) VALUES ($message, $ngay);";
        lenh.Parameters.AddWithValue("$message", messageId);
        lenh.Parameters.AddWithValue("$ngay", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        lenh.ExecuteNonQuery();
    }

    public static void XoaMonAn(int idMonAn)
    {
        using SqliteConnection ketNoi = MoKetNoi();
        using SqliteCommand lenh = ketNoi.CreateCommand();
        lenh.CommandText = "DELETE FROM MonAn WHERE IDMA = $id;";
        lenh.Parameters.AddWithValue("$id", idMonAn);
        lenh.ExecuteNonQuery();
    }
}
