namespace NT106.R14._1_Lab05_Nhom4.Bai06
{
    partial class Bai06Form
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
            grpDangNhap = new GroupBox();
            lblTaiKhoan = new Label();
            txtTaiKhoan = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            btnDangNhap = new Button();
            btnGuiMail = new Button();
            btnRefresh = new Button();
            btnDangXuat = new Button();
            grpCaiDat = new GroupBox();
            lblImap = new Label();
            txtImapHost = new TextBox();
            lblImapPort = new Label();
            numImapPort = new NumericUpDown();
            lblSmtp = new Label();
            txtSmtpHost = new TextBox();
            lblSmtpPort = new Label();
            numSmtpPort = new NumericUpDown();
            lblSoLuong = new Label();
            numSoLuong = new NumericUpDown();
            grpHopThu = new GroupBox();
            lvEmail = new ListView();
            colViTri = new ColumnHeader();
            colFrom = new ColumnHeader();
            colSubject = new ColumnHeader();
            colThoiGian = new ColumnHeader();
            lblTrangThai = new Label();
            grpDangNhap.SuspendLayout();
            grpCaiDat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numImapPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSmtpPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            grpHopThu.SuspendLayout();
            SuspendLayout();
            //
            // lblTieuDe
            //
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(35, 78, 120);
            lblTieuDe.Location = new Point(24, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(932, 38);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "BÀI 06 - EMAIL CLIENT";
            //
            // lblMoTa
            //
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.ForeColor = Color.FromArgb(100, 100, 100);
            lblMoTa.Location = new Point(24, 54);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(932, 24);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Đăng nhập, duyệt mail (IMAP), đọc mail, trả lời, gửi mail kèm tệp đính kèm (SMTP).";
            //
            // grpDangNhap
            //
            grpDangNhap.Controls.Add(lblTaiKhoan);
            grpDangNhap.Controls.Add(txtTaiKhoan);
            grpDangNhap.Controls.Add(lblMatKhau);
            grpDangNhap.Controls.Add(txtMatKhau);
            grpDangNhap.Controls.Add(btnDangNhap);
            grpDangNhap.Controls.Add(btnGuiMail);
            grpDangNhap.Controls.Add(btnRefresh);
            grpDangNhap.Controls.Add(btnDangXuat);
            grpDangNhap.Font = new Font("Segoe UI", 10F);
            grpDangNhap.Location = new Point(24, 88);
            grpDangNhap.Name = "grpDangNhap";
            grpDangNhap.Size = new Size(470, 156);
            grpDangNhap.TabIndex = 2;
            grpDangNhap.TabStop = false;
            grpDangNhap.Text = "Đăng nhập";
            //
            // lblTaiKhoan
            //
            lblTaiKhoan.Font = new Font("Segoe UI", 10F);
            lblTaiKhoan.Location = new Point(16, 32);
            lblTaiKhoan.Name = "lblTaiKhoan";
            lblTaiKhoan.Size = new Size(90, 24);
            lblTaiKhoan.TabIndex = 0;
            lblTaiKhoan.Text = "Tài khoản:";
            //
            // txtTaiKhoan
            //
            txtTaiKhoan.Font = new Font("Segoe UI", 10F);
            txtTaiKhoan.Location = new Point(110, 28);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.PlaceholderText = "example@gmail.com";
            txtTaiKhoan.Size = new Size(340, 30);
            txtTaiKhoan.TabIndex = 1;
            //
            // lblMatKhau
            //
            lblMatKhau.Font = new Font("Segoe UI", 10F);
            lblMatKhau.Location = new Point(16, 70);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(90, 24);
            lblMatKhau.TabIndex = 2;
            lblMatKhau.Text = "Mật khẩu:";
            //
            // txtMatKhau
            //
            txtMatKhau.Font = new Font("Segoe UI", 10F);
            txtMatKhau.Location = new Point(110, 66);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PlaceholderText = "Gmail App Password";
            txtMatKhau.Size = new Size(340, 30);
            txtMatKhau.TabIndex = 3;
            txtMatKhau.UseSystemPasswordChar = true;
            //
            // btnDangNhap
            //
            btnDangNhap.BackColor = Color.FromArgb(51, 122, 183);
            btnDangNhap.Cursor = Cursors.Hand;
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnDangNhap.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(300, 106);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(150, 38);
            btnDangNhap.TabIndex = 4;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            //
            // btnGuiMail
            //
            btnGuiMail.BackColor = Color.FromArgb(51, 122, 183);
            btnGuiMail.Cursor = Cursors.Hand;
            btnGuiMail.FlatAppearance.BorderSize = 0;
            btnGuiMail.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnGuiMail.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnGuiMail.FlatStyle = FlatStyle.Flat;
            btnGuiMail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuiMail.ForeColor = Color.White;
            btnGuiMail.Location = new Point(16, 106);
            btnGuiMail.Name = "btnGuiMail";
            btnGuiMail.Size = new Size(140, 38);
            btnGuiMail.TabIndex = 5;
            btnGuiMail.Text = "Gửi mail";
            btnGuiMail.UseVisualStyleBackColor = false;
            btnGuiMail.Click += btnGuiMail_Click;
            //
            // btnRefresh
            //
            btnRefresh.BackColor = Color.FromArgb(240, 240, 240);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F);
            btnRefresh.Location = new Point(163, 106);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 38);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            //
            // btnDangXuat
            //
            btnDangXuat.BackColor = Color.FromArgb(240, 240, 240);
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 10F);
            btnDangXuat.ForeColor = Color.FromArgb(192, 57, 43);
            btnDangXuat.Location = new Point(310, 106);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(140, 38);
            btnDangXuat.TabIndex = 7;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            //
            // grpCaiDat
            //
            grpCaiDat.Controls.Add(lblImap);
            grpCaiDat.Controls.Add(txtImapHost);
            grpCaiDat.Controls.Add(lblImapPort);
            grpCaiDat.Controls.Add(numImapPort);
            grpCaiDat.Controls.Add(lblSmtp);
            grpCaiDat.Controls.Add(txtSmtpHost);
            grpCaiDat.Controls.Add(lblSmtpPort);
            grpCaiDat.Controls.Add(numSmtpPort);
            grpCaiDat.Controls.Add(lblSoLuong);
            grpCaiDat.Controls.Add(numSoLuong);
            grpCaiDat.Font = new Font("Segoe UI", 10F);
            grpCaiDat.Location = new Point(506, 88);
            grpCaiDat.Name = "grpCaiDat";
            grpCaiDat.Size = new Size(450, 156);
            grpCaiDat.TabIndex = 3;
            grpCaiDat.TabStop = false;
            grpCaiDat.Text = "Cài đặt";
            //
            // lblImap
            //
            lblImap.Font = new Font("Segoe UI", 10F);
            lblImap.Location = new Point(16, 32);
            lblImap.Name = "lblImap";
            lblImap.Size = new Size(56, 24);
            lblImap.TabIndex = 0;
            lblImap.Text = "IMAP:";
            //
            // txtImapHost
            //
            txtImapHost.Font = new Font("Segoe UI", 10F);
            txtImapHost.Location = new Point(76, 28);
            txtImapHost.Name = "txtImapHost";
            txtImapHost.Size = new Size(220, 30);
            txtImapHost.TabIndex = 1;
            txtImapHost.Text = "imap.gmail.com";
            //
            // lblImapPort
            //
            lblImapPort.Font = new Font("Segoe UI", 10F);
            lblImapPort.Location = new Point(306, 32);
            lblImapPort.Name = "lblImapPort";
            lblImapPort.Size = new Size(44, 24);
            lblImapPort.TabIndex = 2;
            lblImapPort.Text = "Port:";
            //
            // numImapPort
            //
            numImapPort.Font = new Font("Segoe UI", 10F);
            numImapPort.Location = new Point(354, 28);
            numImapPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numImapPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numImapPort.Name = "numImapPort";
            numImapPort.Size = new Size(80, 30);
            numImapPort.TabIndex = 3;
            numImapPort.Value = new decimal(new int[] { 993, 0, 0, 0 });
            //
            // lblSmtp
            //
            lblSmtp.Font = new Font("Segoe UI", 10F);
            lblSmtp.Location = new Point(16, 70);
            lblSmtp.Name = "lblSmtp";
            lblSmtp.Size = new Size(56, 24);
            lblSmtp.TabIndex = 4;
            lblSmtp.Text = "SMTP:";
            //
            // txtSmtpHost
            //
            txtSmtpHost.Font = new Font("Segoe UI", 10F);
            txtSmtpHost.Location = new Point(76, 66);
            txtSmtpHost.Name = "txtSmtpHost";
            txtSmtpHost.Size = new Size(220, 30);
            txtSmtpHost.TabIndex = 5;
            txtSmtpHost.Text = "smtp.gmail.com";
            //
            // lblSmtpPort
            //
            lblSmtpPort.Font = new Font("Segoe UI", 10F);
            lblSmtpPort.Location = new Point(306, 70);
            lblSmtpPort.Name = "lblSmtpPort";
            lblSmtpPort.Size = new Size(44, 24);
            lblSmtpPort.TabIndex = 6;
            lblSmtpPort.Text = "Port:";
            //
            // numSmtpPort
            //
            numSmtpPort.Font = new Font("Segoe UI", 10F);
            numSmtpPort.Location = new Point(354, 66);
            numSmtpPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numSmtpPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSmtpPort.Name = "numSmtpPort";
            numSmtpPort.Size = new Size(80, 30);
            numSmtpPort.TabIndex = 7;
            numSmtpPort.Value = new decimal(new int[] { 465, 0, 0, 0 });
            //
            // lblSoLuong
            //
            lblSoLuong.Font = new Font("Segoe UI", 10F);
            lblSoLuong.Location = new Point(16, 112);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(140, 24);
            lblSoLuong.TabIndex = 8;
            lblSoLuong.Text = "Số mail hiển thị:";
            //
            // numSoLuong
            //
            numSoLuong.Font = new Font("Segoe UI", 10F);
            numSoLuong.Location = new Point(160, 108);
            numSoLuong.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(80, 30);
            numSoLuong.TabIndex = 9;
            numSoLuong.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // grpHopThu
            //
            grpHopThu.Controls.Add(lvEmail);
            grpHopThu.Font = new Font("Segoe UI", 10F);
            grpHopThu.Location = new Point(24, 254);
            grpHopThu.Name = "grpHopThu";
            grpHopThu.Size = new Size(932, 376);
            grpHopThu.TabIndex = 4;
            grpHopThu.TabStop = false;
            grpHopThu.Text = "Hộp thư đến (Inbox) - double-click để đọc, thư in đậm là thư chưa đọc";
            //
            // lvEmail
            //
            lvEmail.Columns.AddRange(new ColumnHeader[] { colViTri, colFrom, colSubject, colThoiGian });
            lvEmail.Font = new Font("Segoe UI", 9.5F);
            lvEmail.FullRowSelect = true;
            lvEmail.GridLines = true;
            lvEmail.Location = new Point(14, 26);
            lvEmail.MultiSelect = false;
            lvEmail.Name = "lvEmail";
            lvEmail.Size = new Size(904, 338);
            lvEmail.TabIndex = 0;
            lvEmail.UseCompatibleStateImageBehavior = false;
            lvEmail.View = View.Details;
            lvEmail.ItemActivate += lvEmail_ItemActivate;
            //
            // colViTri
            //
            colViTri.Text = "#";
            colViTri.Width = 60;
            //
            // colFrom
            //
            colFrom.Text = "From";
            colFrom.Width = 270;
            //
            // colSubject
            //
            colSubject.Text = "Subject";
            colSubject.Width = 390;
            //
            // colThoiGian
            //
            colThoiGian.Text = "Datetime";
            colThoiGian.Width = 170;
            //
            // lblTrangThai
            //
            lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblTrangThai.ForeColor = Color.FromArgb(100, 100, 100);
            lblTrangThai.Location = new Point(24, 640);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(932, 24);
            lblTrangThai.TabIndex = 5;
            lblTrangThai.Text = "Chưa đăng nhập.";
            //
            // Bai06Form
            //
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(980, 680);
            Controls.Add(lblTrangThai);
            Controls.Add(grpHopThu);
            Controls.Add(grpCaiDat);
            Controls.Add(grpDangNhap);
            Controls.Add(lblMoTa);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Bai06Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bài 06 - Email Client";
            FormClosing += Bai06Form_FormClosing;
            FormClosed += Bai06Form_FormClosed;
            grpDangNhap.ResumeLayout(false);
            grpDangNhap.PerformLayout();
            grpCaiDat.ResumeLayout(false);
            grpCaiDat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numImapPort).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSmtpPort).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            grpHopThu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Label lblMoTa;
        private GroupBox grpDangNhap;
        private Label lblTaiKhoan;
        private TextBox txtTaiKhoan;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Button btnDangNhap;
        private Button btnGuiMail;
        private Button btnRefresh;
        private Button btnDangXuat;
        private GroupBox grpCaiDat;
        private Label lblImap;
        private TextBox txtImapHost;
        private Label lblImapPort;
        private NumericUpDown numImapPort;
        private Label lblSmtp;
        private TextBox txtSmtpHost;
        private Label lblSmtpPort;
        private NumericUpDown numSmtpPort;
        private Label lblSoLuong;
        private NumericUpDown numSoLuong;
        private GroupBox grpHopThu;
        private ListView lvEmail;
        private ColumnHeader colViTri;
        private ColumnHeader colFrom;
        private ColumnHeader colSubject;
        private ColumnHeader colThoiGian;
        private Label lblTrangThai;
    }
}
