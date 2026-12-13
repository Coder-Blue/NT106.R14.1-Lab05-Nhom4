# NT106.R14.1-Lab05-Nhom4

Bài thực hành Lab 05 môn NT106.R14.1 - nhóm 4: Gửi và nhận email trong C#.

## Cấu trúc project

- `Bai01/`: form gửi email qua Gmail SMTP.
- `Bai02/`: form đọc danh sách email qua Gmail IMAP.
- `Bai03/`: form đọc danh sách email qua Gmail POP3 (có thể chọn IMAP để so sánh).
- `Bai04/`: quản lý phòng vé, gửi email xác nhận vé cho khách hàng.
- `Bai05/`: Hôm nay ăn gì? - nhận đóng góp món ăn qua email.
- `Bai06/`: Email Client - đăng nhập, đăng xuất, duyệt mail, đọc mail, Reply, gửi mail kèm tệp đính kèm.
- `Common/`: hàm kiểm tra địa chỉ email và định dạng thông tin email dùng chung.
- `NavigationMenu`: form chọn bài thực hành.

## Cách chạy

Mở file `NT106.R14.1-Lab05-Nhom4.slnx` bằng Visual Studio, hoặc chạy:

```bash
dotnet run --project NT106.R14.1-Lab05-Nhom4.csproj
```

Cần bật xác minh 2 bước cho tài khoản Gmail và tạo App Password trước khi đăng nhập.

Riêng Bài 03 (POP3): vào Gmail > Settings > Forwarding and POP/IMAP > bật POP. Gmail POP mặc định
chỉ trả về những thư chưa từng được tải bằng POP; nếu lần sau thấy Total = 0 thì tick
"Gmail recent mode" (đăng nhập bằng `recent:email` để lấy thư 30 ngày gần nhất).
