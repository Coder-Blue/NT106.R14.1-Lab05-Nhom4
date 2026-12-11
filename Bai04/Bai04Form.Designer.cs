namespace NT106.R14._1_Lab05_Nhom4.Bai04
{
    partial class Bai04Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblMoTa = new Label();
            grpGuiMail = new GroupBox();
            lblGhiChuMail = new Label();
            txtAppPassword = new TextBox();
            lblAppPassword = new Label();
            txtGmail = new TextBox();
            lblGmail = new Label();
            grpPhim = new GroupBox();
            lvPhim = new ListView();
            grpDatVe = new GroupBox();
            btnLamMoi = new Button();
            btnDatVe = new Button();
            lblTongTien = new Label();
            txtLoiChuc = new TextBox();
            lblLoiChuc = new Label();
            txtSoGhe = new TextBox();
            lblSoGhe = new Label();
            numSoLuong = new NumericUpDown();
            lblSoLuong = new Label();
            cboLoaiGhe = new ComboBox();
            lblLoaiGhe = new Label();
            txtDienThoai = new TextBox();
            lblDienThoai = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            lblThongTinPhim = new Label();
            lblPhimChon = new Label();
            lblTrangThai = new Label();
            grpGuiMail.SuspendLayout();
            grpPhim.SuspendLayout();
            grpDatVe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            SuspendLayout();
            //
            // lblTieuDe
            //
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(35, 78, 120);
            lblTieuDe.Location = new Point(24, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(700, 38);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "BÀI 04 - QUẢN LÝ PHÒNG VÉ";
            //
            // lblMoTa
            //
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.ForeColor = Color.FromArgb(100, 100, 100);
            lblMoTa.Location = new Point(24, 54);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(1052, 24);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Chọn phim, nhập thông tin khách hàng và gửi email xác nhận vé kèm poster.";
            //
            // grpGuiMail
            //
            grpGuiMail.Controls.Add(lblGhiChuMail);
            grpGuiMail.Controls.Add(txtAppPassword);
            grpGuiMail.Controls.Add(lblAppPassword);
            grpGuiMail.Controls.Add(txtGmail);
            grpGuiMail.Controls.Add(lblGmail);
            grpGuiMail.Font = new Font("Segoe UI", 10F);
            grpGuiMail.Location = new Point(24, 90);
            grpGuiMail.Name = "grpGuiMail";
            grpGuiMail.Size = new Size(1052, 90);
            grpGuiMail.TabIndex = 2;
            grpGuiMail.TabStop = false;
            grpGuiMail.Text = "Tài khoản gửi email (Gmail)";
            //
            // lblGmail
            //
            lblGmail.Font = new Font("Segoe UI", 10F);
            lblGmail.Location = new Point(16, 28);
            lblGmail.Name = "lblGmail";
            lblGmail.Size = new Size(70, 24);
            lblGmail.TabIndex = 0;
            lblGmail.Text = "Gmail:";
            //
            // txtGmail
            //
            txtGmail.Font = new Font("Segoe UI", 10F);
            txtGmail.Location = new Point(92, 24);
            txtGmail.Name = "txtGmail";
            txtGmail.PlaceholderText = "example@gmail.com";
            txtGmail.Size = new Size(260, 28);
            txtGmail.TabIndex = 1;
            //
            // lblAppPassword
            //
            lblAppPassword.Font = new Font("Segoe UI", 10F);
            lblAppPassword.Location = new Point(370, 28);
            lblAppPassword.Name = "lblAppPassword";
            lblAppPassword.Size = new Size(110, 24);
            lblAppPassword.TabIndex = 2;
            lblAppPassword.Text = "App Password:";
            //
            // txtAppPassword
            //
            txtAppPassword.Font = new Font("Segoe UI", 10F);
            txtAppPassword.Location = new Point(486, 24);
            txtAppPassword.Name = "txtAppPassword";
            txtAppPassword.PlaceholderText = "Gmail App Password";
            txtAppPassword.Size = new Size(260, 28);
            txtAppPassword.TabIndex = 3;
            txtAppPassword.UseSystemPasswordChar = true;
            //
            // lblGhiChuMail
            //
            lblGhiChuMail.Font = new Font("Segoe UI", 9F);
            lblGhiChuMail.ForeColor = Color.FromArgb(120, 120, 120);
            lblGhiChuMail.Location = new Point(766, 20);
            lblGhiChuMail.Name = "lblGhiChuMail";
            lblGhiChuMail.Size = new Size(270, 44);
            lblGhiChuMail.TabIndex = 4;
            lblGhiChuMail.Text = "Dùng Gmail App Password 16 ký tự. Khoảng trắng sẽ được tự động bỏ.";
            //
            // grpPhim
            //
            grpPhim.Controls.Add(lvPhim);
            grpPhim.Font = new Font("Segoe UI", 10F);
            grpPhim.Location = new Point(24, 192);
            grpPhim.Name = "grpPhim";
            grpPhim.Size = new Size(600, 420);
            grpPhim.TabIndex = 3;
            grpPhim.TabStop = false;
            grpPhim.Text = "Danh sách phim";
            //
            // lvPhim
            //
            lvPhim.BorderStyle = BorderStyle.FixedSingle;
            lvPhim.Font = new Font("Segoe UI", 9F);
            lvPhim.HideSelection = false;
            lvPhim.LabelWrap = true;
            lvPhim.Location = new Point(14, 26);
            lvPhim.MultiSelect = false;
            lvPhim.Name = "lvPhim";
            lvPhim.Size = new Size(572, 382);
            lvPhim.TabIndex = 0;
            lvPhim.UseCompatibleStateImageBehavior = false;
            lvPhim.View = View.LargeIcon;
            lvPhim.SelectedIndexChanged += lvPhim_SelectedIndexChanged;
            //
            // grpDatVe
            //
            grpDatVe.Controls.Add(btnLamMoi);
            grpDatVe.Controls.Add(btnDatVe);
            grpDatVe.Controls.Add(lblTongTien);
            grpDatVe.Controls.Add(txtLoiChuc);
            grpDatVe.Controls.Add(lblLoiChuc);
            grpDatVe.Controls.Add(txtSoGhe);
            grpDatVe.Controls.Add(lblSoGhe);
            grpDatVe.Controls.Add(numSoLuong);
            grpDatVe.Controls.Add(lblSoLuong);
            grpDatVe.Controls.Add(cboLoaiGhe);
            grpDatVe.Controls.Add(lblLoaiGhe);
            grpDatVe.Controls.Add(txtDienThoai);
            grpDatVe.Controls.Add(lblDienThoai);
            grpDatVe.Controls.Add(txtEmail);
            grpDatVe.Controls.Add(lblEmail);
            grpDatVe.Controls.Add(txtHoTen);
            grpDatVe.Controls.Add(lblHoTen);
            grpDatVe.Controls.Add(lblThongTinPhim);
            grpDatVe.Controls.Add(lblPhimChon);
            grpDatVe.Font = new Font("Segoe UI", 10F);
            grpDatVe.Location = new Point(636, 192);
            grpDatVe.Name = "grpDatVe";
            grpDatVe.Size = new Size(440, 420);
            grpDatVe.TabIndex = 4;
            grpDatVe.TabStop = false;
            grpDatVe.Text = "Thông tin đặt vé";
            //
            // lblPhimChon
            //
            lblPhimChon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPhimChon.ForeColor = Color.FromArgb(35, 78, 120);
            lblPhimChon.Location = new Point(16, 24);
            lblPhimChon.Name = "lblPhimChon";
            lblPhimChon.Size = new Size(408, 26);
            lblPhimChon.TabIndex = 0;
            lblPhimChon.Text = "Chưa chọn phim.";
            //
            // lblThongTinPhim
            //
            lblThongTinPhim.Font = new Font("Segoe UI", 9F);
            lblThongTinPhim.ForeColor = Color.FromArgb(100, 100, 100);
            lblThongTinPhim.Location = new Point(16, 50);
            lblThongTinPhim.Name = "lblThongTinPhim";
            lblThongTinPhim.Size = new Size(408, 44);
            lblThongTinPhim.TabIndex = 1;
            //
            // lblHoTen
            //
            lblHoTen.Font = new Font("Segoe UI", 10F);
            lblHoTen.Location = new Point(16, 108);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(100, 24);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ tên:";
            //
            // txtHoTen
            //
            txtHoTen.Font = new Font("Segoe UI", 10F);
            txtHoTen.Location = new Point(120, 104);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(304, 28);
            txtHoTen.TabIndex = 3;
            //
            // lblEmail
            //
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.Location = new Point(16, 146);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(100, 24);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            //
            // txtEmail
            //
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(120, 142);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "email của khách hàng";
            txtEmail.Size = new Size(304, 28);
            txtEmail.TabIndex = 5;
            //
            // lblDienThoai
            //
            lblDienThoai.Font = new Font("Segoe UI", 10F);
            lblDienThoai.Location = new Point(16, 184);
            lblDienThoai.Name = "lblDienThoai";
            lblDienThoai.Size = new Size(100, 24);
            lblDienThoai.TabIndex = 6;
            lblDienThoai.Text = "Điện thoại:";
            //
            // txtDienThoai
            //
            txtDienThoai.Font = new Font("Segoe UI", 10F);
            txtDienThoai.Location = new Point(120, 180);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(304, 28);
            txtDienThoai.TabIndex = 7;
            //
            // lblLoaiGhe
            //
            lblLoaiGhe.Font = new Font("Segoe UI", 10F);
            lblLoaiGhe.Location = new Point(16, 222);
            lblLoaiGhe.Name = "lblLoaiGhe";
            lblLoaiGhe.Size = new Size(100, 24);
            lblLoaiGhe.TabIndex = 8;
            lblLoaiGhe.Text = "Loại ghế:";
            //
            // cboLoaiGhe
            //
            cboLoaiGhe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiGhe.Font = new Font("Segoe UI", 10F);
            cboLoaiGhe.FormattingEnabled = true;
            cboLoaiGhe.Items.AddRange(new object[] { "Ghế thường - 70.000đ", "Ghế VIP - 100.000đ", "Ghế đôi - 150.000đ" });
            cboLoaiGhe.Location = new Point(120, 218);
            cboLoaiGhe.Name = "cboLoaiGhe";
            cboLoaiGhe.Size = new Size(150, 28);
            cboLoaiGhe.TabIndex = 9;
            cboLoaiGhe.SelectedIndexChanged += cboLoaiGhe_SelectedIndexChanged;
            //
            // lblSoLuong
            //
            lblSoLuong.Font = new Font("Segoe UI", 10F);
            lblSoLuong.Location = new Point(286, 222);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(64, 24);
            lblSoLuong.TabIndex = 10;
            lblSoLuong.Text = "Số vé:";
            //
            // numSoLuong
            //
            numSoLuong.Font = new Font("Segoe UI", 10F);
            numSoLuong.Location = new Point(356, 218);
            numSoLuong.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(68, 28);
            numSoLuong.TabIndex = 11;
            numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.ValueChanged += numSoLuong_ValueChanged;
            //
            // lblSoGhe
            //
            lblSoGhe.Font = new Font("Segoe UI", 10F);
            lblSoGhe.Location = new Point(16, 260);
            lblSoGhe.Name = "lblSoGhe";
            lblSoGhe.Size = new Size(100, 24);
            lblSoGhe.TabIndex = 12;
            lblSoGhe.Text = "Số ghế:";
            //
            // txtSoGhe
            //
            txtSoGhe.Font = new Font("Segoe UI", 10F);
            txtSoGhe.Location = new Point(120, 256);
            txtSoGhe.Name = "txtSoGhe";
            txtSoGhe.Size = new Size(304, 28);
            txtSoGhe.TabIndex = 13;
            txtSoGhe.Text = "A1";
            //
            // lblLoiChuc
            //
            lblLoiChuc.Font = new Font("Segoe UI", 10F);
            lblLoiChuc.Location = new Point(16, 298);
            lblLoiChuc.Name = "lblLoiChuc";
            lblLoiChuc.Size = new Size(100, 24);
            lblLoiChuc.TabIndex = 14;
            lblLoiChuc.Text = "Lời chúc:";
            //
            // txtLoiChuc
            //
            txtLoiChuc.Font = new Font("Segoe UI", 10F);
            txtLoiChuc.Location = new Point(120, 294);
            txtLoiChuc.Name = "txtLoiChuc";
            txtLoiChuc.Size = new Size(304, 28);
            txtLoiChuc.TabIndex = 15;
            txtLoiChuc.Text = "Chúc bạn có một buổi xem phim thật vui vẻ!";
            //
            // lblTongTien
            //
            lblTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(190, 60, 60);
            lblTongTien.Location = new Point(16, 332);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(200, 26);
            lblTongTien.TabIndex = 16;
            lblTongTien.Text = "Tổng: 70.000 đ";
            //
            // btnDatVe
            //
            btnDatVe.BackColor = Color.FromArgb(51, 122, 183);
            btnDatVe.Cursor = Cursors.Hand;
            btnDatVe.FlatAppearance.BorderSize = 0;
            btnDatVe.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnDatVe.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnDatVe.FlatStyle = FlatStyle.Flat;
            btnDatVe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDatVe.ForeColor = Color.White;
            btnDatVe.Location = new Point(16, 368);
            btnDatVe.Name = "btnDatVe";
            btnDatVe.Size = new Size(200, 40);
            btnDatVe.TabIndex = 17;
            btnDatVe.Text = "ĐẶT VÉ & GỬI EMAIL";
            btnDatVe.UseVisualStyleBackColor = false;
            btnDatVe.Click += btnDatVe_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.BackColor = Color.FromArgb(140, 140, 140);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(232, 368);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(192, 40);
            btnLamMoi.TabIndex = 18;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // lblTrangThai
            //
            lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblTrangThai.ForeColor = Color.FromArgb(100, 100, 100);
            lblTrangThai.Location = new Point(24, 626);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(1052, 24);
            lblTrangThai.TabIndex = 5;
            lblTrangThai.Text = "Sẵn sàng. Chọn phim và nhập thông tin khách hàng.";
            //
            // Bai04Form
            //
            AcceptButton = btnDatVe;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1100, 680);
            Controls.Add(lblTrangThai);
            Controls.Add(grpDatVe);
            Controls.Add(grpPhim);
            Controls.Add(grpGuiMail);
            Controls.Add(lblMoTa);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Bai04Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bài 04 - Quản lý phòng vé";
            FormClosing += Bai04Form_FormClosing;
            FormClosed += Bai04Form_FormClosed;
            grpGuiMail.ResumeLayout(false);
            grpGuiMail.PerformLayout();
            grpPhim.ResumeLayout(false);
            grpDatVe.ResumeLayout(false);
            grpDatVe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Label lblMoTa;
        private GroupBox grpGuiMail;
        private Label lblGmail;
        private TextBox txtGmail;
        private Label lblAppPassword;
        private TextBox txtAppPassword;
        private Label lblGhiChuMail;
        private GroupBox grpPhim;
        private ListView lvPhim;
        private GroupBox grpDatVe;
        private Label lblPhimChon;
        private Label lblThongTinPhim;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblDienThoai;
        private TextBox txtDienThoai;
        private Label lblLoaiGhe;
        private ComboBox cboLoaiGhe;
        private Label lblSoLuong;
        private NumericUpDown numSoLuong;
        private Label lblSoGhe;
        private TextBox txtSoGhe;
        private Label lblLoiChuc;
        private TextBox txtLoiChuc;
        private Label lblTongTien;
        private Button btnDatVe;
        private Button btnLamMoi;
        private Label lblTrangThai;
    }
}
