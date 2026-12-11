namespace NT106.R14._1_Lab05_Nhom4.Bai04;

public static class KhoPhim
{
    public static List<Phim> LayDanhSach()
    {
        List<Phim> danhSach = new List<Phim>();

        Phim phim1 = new Phim();
        phim1.TenPhim = "Trại Giam Hạnh Phúc";
        phim1.TheLoai = "Hài hước, Tình cảm";
        phim1.ThoiLuong = "127 phút";
        phim1.DoTuoi = "T16";
        phim1.HinhAnh = "trai-giam-hanh-phuc.jpg";
        phim1.MoTa = "Câu chuyện ấm áp về những con người tìm lại niềm vui trong một trại giam đặc biệt.";
        danhSach.Add(phim1);

        Phim phim2 = new Phim();
        phim2.TenPhim = "Ngày Con Còn Mẹ";
        phim2.TheLoai = "Gia đình, Tâm lý";
        phim2.ThoiLuong = "107 phút";
        phim2.DoTuoi = "T13";
        phim2.HinhAnh = "ngay-con-con-me.jpg";
        phim2.MoTa = "Hành trình trở về của một người con và những điều chưa kịp nói với mẹ.";
        danhSach.Add(phim2);

        Phim phim3 = new Phim();
        phim3.TenPhim = "Hexed: Thế Giới Phép Thuật";
        phim3.TheLoai = "Hoạt hình, Phiêu lưu";
        phim3.ThoiLuong = "110 phút";
        phim3.DoTuoi = "P";
        phim3.HinhAnh = "hexed.jpg";
        phim3.MoTa = "Cô bé phù thủy nhỏ tuổi phải giải cứu thế giới phép thuật trước khi phép màu biến mất.";
        danhSach.Add(phim3);

        Phim phim4 = new Phim();
        phim4.TenPhim = "Người, Tựa Một Vì Sao";
        phim4.TheLoai = "Tình cảm, Lãng mạn";
        phim4.ThoiLuong = "135 phút";
        phim4.DoTuoi = "T16";
        phim4.HinhAnh = "nguoi-tua-mot-vi-sao.jpg";
        phim4.MoTa = "Một câu chuyện tình yêu nhẹ nhàng giữa những người trẻ tuổi.";
        danhSach.Add(phim4);

        Phim phim5 = new Phim();
        phim5.TenPhim = "Vỏ Bọc Tân Binh";
        phim5.TheLoai = "Tâm lý, Giật gân";
        phim5.ThoiLuong = "108 phút";
        phim5.DoTuoi = "T18";
        phim5.HinhAnh = "vo-boc-tan-binh.jpg";
        phim5.MoTa = "Một tân binh bước vào thế giới ngầm và phải chọn giữa lòng trung thành và sự thật.";
        danhSach.Add(phim5);

        Phim phim6 = new Phim();
        phim6.TenPhim = "Chị Chị Em Em 3";
        phim6.TheLoai = "Tâm lý, Tình cảm";
        phim6.ThoiLuong = "122 phút";
        phim6.DoTuoi = "T16";
        phim6.HinhAnh = "chi-chi-em-em-3.jpg";
        phim6.MoTa = "Những bí mật gia đình tiếp tục được mở ra trong phần mới của câu chuyện.";
        danhSach.Add(phim6);

        return danhSach;
    }
}
