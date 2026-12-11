namespace NT106.R14._1_Lab05_Nhom4.Bai05
{
    partial class Bai05Form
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
            grpTaiEmail = new GroupBox();
            lblGhiChu = new Label();
            btnHuyTai = new Button();
            btnTaiDongGop = new Button();
            chkDanhDauDaDoc = new CheckBox();
            chkChiChuaDoc = new CheckBox();
            numGioiHan = new NumericUpDown();
            lblGioiHan = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            grpMonAn = new GroupBox();
            lvMonAn = new ListView();
            colMonAn = new ColumnHeader();
            colNguoiDongGop = new ColumnHeader();
            colNgayThem = new ColumnHeader();
            lblTongMon = new Label();
            btnXoaMon = new Button();
            txtTimKiem = new TextBox();
            grpKetQua = new GroupBox();
            btnChonNgauNhien = new Button();
            lblNgayThem = new Label();
            lblNguoiDongGop = new Label();
            lblTenMon = new Label();
            picMonAn = new PictureBox();
            lblTrangThai = new Label();
            grpTaiEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGioiHan).BeginInit();
            grpMonAn.SuspendLayout();
            grpKetQua.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMonAn).BeginInit();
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
            lblTieuDe.Text = "BÀI 05 - HÔM NAY ĂN GÌ?";
            //
            // lblMoTa
            //
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.ForeColor = Color.FromArgb(100, 100, 100);
            lblMoTa.Location = new Point(24, 54);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(1052, 24);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Tải món ăn cộng đồng từ Gmail, lưu vào cơ sở dữ liệu và chọn ngẫu nhiên món hôm nay.";
            //
            // grpTaiEmail
            //
            grpTaiEmail.Controls.Add(lblGhiChu);
            grpTaiEmail.Controls.Add(btnHuyTai);
            grpTaiEmail.Controls.Add(btnTaiDongGop);
            grpTaiEmail.Controls.Add(chkDanhDauDaDoc);
            grpTaiEmail.Controls.Add(chkChiChuaDoc);
            grpTaiEmail.Controls.Add(numGioiHan);
            grpTaiEmail.Controls.Add(lblGioiHan);
            grpTaiEmail.Controls.Add(txtPassword);
            grpTaiEmail.Controls.Add(lblPassword);
            grpTaiEmail.Controls.Add(txtEmail);
            grpTaiEmail.Controls.Add(lblEmail);
            grpTaiEmail.Font = new Font("Segoe UI", 10F);
            grpTaiEmail.Location = new Point(24, 90);
            grpTaiEmail.Name = "grpTaiEmail";
            grpTaiEmail.Size = new Size(1052, 130);
            grpTaiEmail.TabIndex = 2;
            grpTaiEmail.TabStop = false;
            grpTaiEmail.Text = "Tải đóng góp từ Gmail (IMAP)";
            //
            // lblEmail
            //
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.Location = new Point(16, 32);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(70, 24);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";
            //
            // txtEmail
            //
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(92, 28);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "example@gmail.com";
            txtEmail.Size = new Size(260, 28);
            txtEmail.TabIndex = 1;
            //
            // lblPassword
            //
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(370, 32);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(90, 24);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            //
            // txtPassword
            //
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(466, 28);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Gmail App Password";
            txtPassword.Size = new Size(260, 28);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblGioiHan
            //
            lblGioiHan.Font = new Font("Segoe UI", 10F);
            lblGioiHan.Location = new Point(746, 32);
            lblGioiHan.Name = "lblGioiHan";
            lblGioiHan.Size = new Size(70, 24);
            lblGioiHan.TabIndex = 4;
            lblGioiHan.Text = "Giới hạn:";
            //
            // numGioiHan
            //
            numGioiHan.Font = new Font("Segoe UI", 10F);
            numGioiHan.Location = new Point(820, 28);
            numGioiHan.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numGioiHan.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numGioiHan.Name = "numGioiHan";
            numGioiHan.Size = new Size(60, 28);
            numGioiHan.TabIndex = 5;
            numGioiHan.Value = new decimal(new int[] { 50, 0, 0, 0 });
            //
            // chkChiChuaDoc
            //
            chkChiChuaDoc.Checked = true;
            chkChiChuaDoc.CheckState = CheckState.Checked;
            chkChiChuaDoc.Font = new Font("Segoe UI", 9.5F);
            chkChiChuaDoc.Location = new Point(16, 74);
            chkChiChuaDoc.Name = "chkChiChuaDoc";
            chkChiChuaDoc.Size = new Size(200, 24);
            chkChiChuaDoc.TabIndex = 6;
            chkChiChuaDoc.Text = "Chỉ tải email chưa đọc";
            chkChiChuaDoc.UseVisualStyleBackColor = true;
            //
            // chkDanhDauDaDoc
            //
            chkDanhDauDaDoc.Checked = true;
            chkDanhDauDaDoc.CheckState = CheckState.Checked;
            chkDanhDauDaDoc.Font = new Font("Segoe UI", 9.5F);
            chkDanhDauDaDoc.Location = new Point(230, 74);
            chkDanhDauDaDoc.Name = "chkDanhDauDaDoc";
            chkDanhDauDaDoc.Size = new Size(260, 24);
            chkDanhDauDaDoc.TabIndex = 7;
            chkDanhDauDaDoc.Text = "Đánh dấu đã đọc sau khi tải";
            chkDanhDauDaDoc.UseVisualStyleBackColor = true;
            //
            // btnTaiDongGop
            //
            btnTaiDongGop.BackColor = Color.FromArgb(51, 122, 183);
            btnTaiDongGop.Cursor = Cursors.Hand;
            btnTaiDongGop.FlatAppearance.BorderSize = 0;
            btnTaiDongGop.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnTaiDongGop.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnTaiDongGop.FlatStyle = FlatStyle.Flat;
            btnTaiDongGop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTaiDongGop.ForeColor = Color.White;
            btnTaiDongGop.Location = new Point(700, 68);
            btnTaiDongGop.Name = "btnTaiDongGop";
            btnTaiDongGop.Size = new Size(160, 40);
            btnTaiDongGop.TabIndex = 8;
            btnTaiDongGop.Text = "TẢI ĐÓNG GÓP";
            btnTaiDongGop.UseVisualStyleBackColor = false;
            btnTaiDongGop.Click += btnTaiDongGop_Click;
            //
            // btnHuyTai
            //
            btnHuyTai.BackColor = Color.FromArgb(140, 140, 140);
            btnHuyTai.Cursor = Cursors.Hand;
            btnHuyTai.Enabled = false;
            btnHuyTai.FlatAppearance.BorderSize = 0;
            btnHuyTai.FlatStyle = FlatStyle.Flat;
            btnHuyTai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuyTai.ForeColor = Color.White;
            btnHuyTai.Location = new Point(870, 68);
            btnHuyTai.Name = "btnHuyTai";
            btnHuyTai.Size = new Size(160, 40);
            btnHuyTai.TabIndex = 9;
            btnHuyTai.Text = "HỦY";
            btnHuyTai.UseVisualStyleBackColor = false;
            btnHuyTai.Click += btnHuyTai_Click;
            //
            // lblGhiChu
            //
            lblGhiChu.Font = new Font("Segoe UI", 9F);
            lblGhiChu.ForeColor = Color.FromArgb(120, 120, 120);
            lblGhiChu.Location = new Point(16, 102);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(660, 20);
            lblGhiChu.TabIndex = 10;
            lblGhiChu.Text = "Tiêu đề: Đóng góp món ăn. Mỗi dòng: Tên món; tên file ảnh hoặc URL.";
            //
            // grpMonAn
            //
            grpMonAn.Controls.Add(lvMonAn);
            grpMonAn.Controls.Add(lblTongMon);
            grpMonAn.Controls.Add(btnXoaMon);
            grpMonAn.Controls.Add(txtTimKiem);
            grpMonAn.Font = new Font("Segoe UI", 10F);
            grpMonAn.Location = new Point(24, 232);
            grpMonAn.Name = "grpMonAn";
            grpMonAn.Size = new Size(650, 360);
            grpMonAn.TabIndex = 3;
            grpMonAn.TabStop = false;
            grpMonAn.Text = "Danh sách món ăn";
            //
            // txtTimKiem
            //
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(14, 26);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tìm món ăn hoặc người đóng góp...";
            txtTimKiem.Size = new Size(300, 28);
            txtTimKiem.TabIndex = 0;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            //
            // btnXoaMon
            //
            btnXoaMon.BackColor = Color.FromArgb(140, 140, 140);
            btnXoaMon.Cursor = Cursors.Hand;
            btnXoaMon.Enabled = false;
            btnXoaMon.FlatAppearance.BorderSize = 0;
            btnXoaMon.FlatStyle = FlatStyle.Flat;
            btnXoaMon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoaMon.ForeColor = Color.White;
            btnXoaMon.Location = new Point(326, 26);
            btnXoaMon.Name = "btnXoaMon";
            btnXoaMon.Size = new Size(130, 28);
            btnXoaMon.TabIndex = 1;
            btnXoaMon.Text = "Xóa món";
            btnXoaMon.UseVisualStyleBackColor = false;
            btnXoaMon.Click += btnXoaMon_Click;
            //
            // lblTongMon
            //
            lblTongMon.Font = new Font("Segoe UI", 9F);
            lblTongMon.ForeColor = Color.FromArgb(100, 100, 100);
            lblTongMon.Location = new Point(470, 30);
            lblTongMon.Name = "lblTongMon";
            lblTongMon.Size = new Size(166, 24);
            lblTongMon.TabIndex = 2;
            lblTongMon.Text = "0 món ăn";
            lblTongMon.TextAlign = ContentAlignment.MiddleRight;
            //
            // lvMonAn
            //
            lvMonAn.Columns.AddRange(new ColumnHeader[] { colMonAn, colNguoiDongGop, colNgayThem });
            lvMonAn.Font = new Font("Segoe UI", 9.5F);
            lvMonAn.FullRowSelect = true;
            lvMonAn.GridLines = true;
            lvMonAn.Location = new Point(14, 62);
            lvMonAn.MultiSelect = false;
            lvMonAn.Name = "lvMonAn";
            lvMonAn.Size = new Size(622, 284);
            lvMonAn.TabIndex = 3;
            lvMonAn.UseCompatibleStateImageBehavior = false;
            lvMonAn.View = View.Details;
            lvMonAn.SelectedIndexChanged += lvMonAn_SelectedIndexChanged;
            //
            // colMonAn
            //
            colMonAn.Text = "Món ăn";
            colMonAn.Width = 250;
            //
            // colNguoiDongGop
            //
            colNguoiDongGop.Text = "Người đóng góp";
            colNguoiDongGop.Width = 190;
            //
            // colNgayThem
            //
            colNgayThem.Text = "Ngày thêm";
            colNgayThem.Width = 160;
            //
            // grpKetQua
            //
            grpKetQua.Controls.Add(btnChonNgauNhien);
            grpKetQua.Controls.Add(lblNgayThem);
            grpKetQua.Controls.Add(lblNguoiDongGop);
            grpKetQua.Controls.Add(lblTenMon);
            grpKetQua.Controls.Add(picMonAn);
            grpKetQua.Font = new Font("Segoe UI", 10F);
            grpKetQua.Location = new Point(686, 232);
            grpKetQua.Name = "grpKetQua";
            grpKetQua.Size = new Size(390, 360);
            grpKetQua.TabIndex = 4;
            grpKetQua.TabStop = false;
            grpKetQua.Text = "Hôm nay ăn gì?";
            //
            // picMonAn
            //
            picMonAn.BackColor = Color.FromArgb(245, 245, 245);
            picMonAn.BorderStyle = BorderStyle.FixedSingle;
            picMonAn.Location = new Point(20, 26);
            picMonAn.Name = "picMonAn";
            picMonAn.Size = new Size(350, 180);
            picMonAn.SizeMode = PictureBoxSizeMode.Zoom;
            picMonAn.TabIndex = 0;
            picMonAn.TabStop = false;
            //
            // lblTenMon
            //
            lblTenMon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTenMon.ForeColor = Color.FromArgb(35, 78, 120);
            lblTenMon.Location = new Point(20, 214);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new Size(350, 28);
            lblTenMon.TabIndex = 1;
            lblTenMon.Text = "Chưa chọn món.";
            //
            // lblNguoiDongGop
            //
            lblNguoiDongGop.Font = new Font("Segoe UI", 9.5F);
            lblNguoiDongGop.ForeColor = Color.FromArgb(100, 100, 100);
            lblNguoiDongGop.Location = new Point(20, 244);
            lblNguoiDongGop.Name = "lblNguoiDongGop";
            lblNguoiDongGop.Size = new Size(350, 24);
            lblNguoiDongGop.TabIndex = 2;
            //
            // lblNgayThem
            //
            lblNgayThem.Font = new Font("Segoe UI", 9F);
            lblNgayThem.ForeColor = Color.FromArgb(120, 120, 120);
            lblNgayThem.Location = new Point(20, 268);
            lblNgayThem.Name = "lblNgayThem";
            lblNgayThem.Size = new Size(350, 20);
            lblNgayThem.TabIndex = 3;
            //
            // btnChonNgauNhien
            //
            btnChonNgauNhien.BackColor = Color.FromArgb(51, 122, 183);
            btnChonNgauNhien.Cursor = Cursors.Hand;
            btnChonNgauNhien.FlatAppearance.BorderSize = 0;
            btnChonNgauNhien.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnChonNgauNhien.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnChonNgauNhien.FlatStyle = FlatStyle.Flat;
            btnChonNgauNhien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnChonNgauNhien.ForeColor = Color.White;
            btnChonNgauNhien.Location = new Point(20, 296);
            btnChonNgauNhien.Name = "btnChonNgauNhien";
            btnChonNgauNhien.Size = new Size(350, 46);
            btnChonNgauNhien.TabIndex = 4;
            btnChonNgauNhien.Text = "CHỌN MÓN NGẪU NHIÊN";
            btnChonNgauNhien.UseVisualStyleBackColor = false;
            btnChonNgauNhien.Click += btnChonNgauNhien_Click;
            //
            // lblTrangThai
            //
            lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblTrangThai.ForeColor = Color.FromArgb(100, 100, 100);
            lblTrangThai.Location = new Point(24, 606);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(1052, 24);
            lblTrangThai.TabIndex = 5;
            lblTrangThai.Text = "Sẵn sàng.";
            //
            // Bai05Form
            //
            AcceptButton = btnTaiDongGop;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1100, 660);
            Controls.Add(lblTrangThai);
            Controls.Add(grpKetQua);
            Controls.Add(grpMonAn);
            Controls.Add(grpTaiEmail);
            Controls.Add(lblMoTa);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Bai05Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bài 05 - Hôm nay ăn gì?";
            FormClosing += Bai05Form_FormClosing;
            FormClosed += Bai05Form_FormClosed;
            grpTaiEmail.ResumeLayout(false);
            grpTaiEmail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGioiHan).EndInit();
            grpMonAn.ResumeLayout(false);
            grpMonAn.PerformLayout();
            grpKetQua.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picMonAn).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Label lblMoTa;
        private GroupBox grpTaiEmail;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblGioiHan;
        private NumericUpDown numGioiHan;
        private CheckBox chkChiChuaDoc;
        private CheckBox chkDanhDauDaDoc;
        private Button btnTaiDongGop;
        private Button btnHuyTai;
        private Label lblGhiChu;
        private GroupBox grpMonAn;
        private TextBox txtTimKiem;
        private Button btnXoaMon;
        private Label lblTongMon;
        private ListView lvMonAn;
        private ColumnHeader colMonAn;
        private ColumnHeader colNguoiDongGop;
        private ColumnHeader colNgayThem;
        private GroupBox grpKetQua;
        private PictureBox picMonAn;
        private Label lblTenMon;
        private Label lblNguoiDongGop;
        private Label lblNgayThem;
        private Button btnChonNgauNhien;
        private Label lblTrangThai;
    }
}
