namespace NT106.R14._1_Lab05_Nhom4.Bai03
{
    partial class Bai03Form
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
            btnLogin = new Button();
            lblRecent = new Label();
            lblTotal = new Label();
            numSoLuong = new NumericUpDown();
            lblSoLuong = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            grpGiaoThuc = new GroupBox();
            rdoPop3 = new RadioButton();
            rdoImap = new RadioButton();
            chkRecentMode = new CheckBox();
            lblMayChu = new Label();
            grpHopThu = new GroupBox();
            lvEmail = new ListView();
            colEmail = new ColumnHeader();
            colFrom = new ColumnHeader();
            colThoiGian = new ColumnHeader();
            lblTrangThai = new Label();
            grpDangNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            grpGiaoThuc.SuspendLayout();
            grpHopThu.SuspendLayout();
            SuspendLayout();
            //
            // lblTieuDe
            //
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(35, 78, 120);
            lblTieuDe.Location = new Point(24, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(852, 38);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "BÀI 03 - ĐỌC EMAIL QUA POP3 / IMAP";
            //
            // lblMoTa
            //
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.ForeColor = Color.FromArgb(100, 100, 100);
            lblMoTa.Location = new Point(24, 54);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(852, 24);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Chọn giao thức POP3 (pop.gmail.com:995) hoặc IMAP (imap.gmail.com:993) để đọc danh sách email mới nhất.";
            //
            // grpDangNhap
            //
            grpDangNhap.Controls.Add(btnLogin);
            grpDangNhap.Controls.Add(lblRecent);
            grpDangNhap.Controls.Add(lblTotal);
            grpDangNhap.Controls.Add(numSoLuong);
            grpDangNhap.Controls.Add(lblSoLuong);
            grpDangNhap.Controls.Add(txtPassword);
            grpDangNhap.Controls.Add(lblPassword);
            grpDangNhap.Controls.Add(txtEmail);
            grpDangNhap.Controls.Add(lblEmail);
            grpDangNhap.Font = new Font("Segoe UI", 10F);
            grpDangNhap.Location = new Point(24, 90);
            grpDangNhap.Name = "grpDangNhap";
            grpDangNhap.Size = new Size(852, 130);
            grpDangNhap.TabIndex = 2;
            grpDangNhap.TabStop = false;
            grpDangNhap.Text = "Đăng nhập Gmail";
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
            txtEmail.Size = new Size(300, 30);
            txtEmail.TabIndex = 1;
            //
            // lblPassword
            //
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(410, 32);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(90, 24);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            //
            // txtPassword
            //
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(506, 28);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Gmail App Password";
            txtPassword.Size = new Size(330, 30);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblSoLuong
            //
            lblSoLuong.Font = new Font("Segoe UI", 10F);
            lblSoLuong.Location = new Point(16, 78);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(86, 24);
            lblSoLuong.TabIndex = 4;
            lblSoLuong.Text = "Giới hạn:";
            //
            // numSoLuong
            //
            numSoLuong.Font = new Font("Segoe UI", 10F);
            numSoLuong.Location = new Point(108, 74);
            numSoLuong.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(80, 30);
            numSoLuong.TabIndex = 5;
            numSoLuong.Value = new decimal(new int[] { 20, 0, 0, 0 });
            //
            // lblTotal
            //
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(35, 78, 120);
            lblTotal.Location = new Point(220, 78);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(120, 24);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Total: 0";
            //
            // lblRecent
            //
            lblRecent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRecent.ForeColor = Color.FromArgb(35, 78, 120);
            lblRecent.Location = new Point(350, 78);
            lblRecent.Name = "lblRecent";
            lblRecent.Size = new Size(140, 24);
            lblRecent.TabIndex = 7;
            lblRecent.Text = "Recent: 0";
            //
            // btnLogin
            //
            btnLogin.BackColor = Color.FromArgb(51, 122, 183);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(690, 62);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(146, 52);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            //
            // grpGiaoThuc
            //
            grpGiaoThuc.Controls.Add(lblMayChu);
            grpGiaoThuc.Controls.Add(chkRecentMode);
            grpGiaoThuc.Controls.Add(rdoImap);
            grpGiaoThuc.Controls.Add(rdoPop3);
            grpGiaoThuc.Font = new Font("Segoe UI", 10F);
            grpGiaoThuc.Location = new Point(24, 228);
            grpGiaoThuc.Name = "grpGiaoThuc";
            grpGiaoThuc.Size = new Size(852, 64);
            grpGiaoThuc.TabIndex = 3;
            grpGiaoThuc.TabStop = false;
            grpGiaoThuc.Text = "Giao thức đọc mail";
            //
            // rdoPop3
            //
            rdoPop3.Checked = true;
            rdoPop3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rdoPop3.Location = new Point(16, 26);
            rdoPop3.Name = "rdoPop3";
            rdoPop3.Size = new Size(80, 28);
            rdoPop3.TabIndex = 0;
            rdoPop3.TabStop = true;
            rdoPop3.Text = "POP3";
            rdoPop3.UseVisualStyleBackColor = true;
            rdoPop3.CheckedChanged += rdoGiaoThuc_CheckedChanged;
            //
            // rdoImap
            //
            rdoImap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rdoImap.Location = new Point(106, 26);
            rdoImap.Name = "rdoImap";
            rdoImap.Size = new Size(80, 28);
            rdoImap.TabIndex = 1;
            rdoImap.Text = "IMAP";
            rdoImap.UseVisualStyleBackColor = true;
            rdoImap.CheckedChanged += rdoGiaoThuc_CheckedChanged;
            //
            // chkRecentMode
            //
            chkRecentMode.Font = new Font("Segoe UI", 9.5F);
            chkRecentMode.Location = new Point(206, 26);
            chkRecentMode.Name = "chkRecentMode";
            chkRecentMode.Size = new Size(340, 28);
            chkRecentMode.TabIndex = 2;
            chkRecentMode.Text = "Gmail recent mode (lấy thư 30 ngày gần nhất)";
            chkRecentMode.UseVisualStyleBackColor = true;
            //
            // lblMayChu
            //
            lblMayChu.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblMayChu.ForeColor = Color.FromArgb(100, 100, 100);
            lblMayChu.Location = new Point(556, 30);
            lblMayChu.Name = "lblMayChu";
            lblMayChu.Size = new Size(280, 24);
            lblMayChu.TabIndex = 3;
            lblMayChu.Text = "Máy chủ:";
            lblMayChu.TextAlign = ContentAlignment.MiddleRight;
            //
            // grpHopThu
            //
            grpHopThu.Controls.Add(lvEmail);
            grpHopThu.Font = new Font("Segoe UI", 10F);
            grpHopThu.Location = new Point(24, 300);
            grpHopThu.Name = "grpHopThu";
            grpHopThu.Size = new Size(852, 300);
            grpHopThu.TabIndex = 4;
            grpHopThu.TabStop = false;
            grpHopThu.Text = "Hộp thư đến (Inbox)";
            //
            // lvEmail
            //
            lvEmail.Columns.AddRange(new ColumnHeader[] { colEmail, colFrom, colThoiGian });
            lvEmail.Font = new Font("Segoe UI", 9.5F);
            lvEmail.FullRowSelect = true;
            lvEmail.GridLines = true;
            lvEmail.Location = new Point(14, 26);
            lvEmail.MultiSelect = false;
            lvEmail.Name = "lvEmail";
            lvEmail.Size = new Size(824, 262);
            lvEmail.TabIndex = 0;
            lvEmail.UseCompatibleStateImageBehavior = false;
            lvEmail.View = View.Details;
            //
            // colEmail
            //
            colEmail.Text = "Email";
            colEmail.Width = 380;
            //
            // colFrom
            //
            colFrom.Text = "From";
            colFrom.Width = 240;
            //
            // colThoiGian
            //
            colThoiGian.Text = "Thời gian";
            colThoiGian.Width = 170;
            //
            // lblTrangThai
            //
            lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblTrangThai.ForeColor = Color.FromArgb(100, 100, 100);
            lblTrangThai.Location = new Point(24, 612);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(852, 24);
            lblTrangThai.TabIndex = 5;
            lblTrangThai.Text = "Sẵn sàng.";
            //
            // Bai03Form
            //
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 650);
            Controls.Add(lblTrangThai);
            Controls.Add(grpHopThu);
            Controls.Add(grpGiaoThuc);
            Controls.Add(grpDangNhap);
            Controls.Add(lblMoTa);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Bai03Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bài 03 - Đọc Email qua POP3 / IMAP";
            FormClosing += Bai03Form_FormClosing;
            grpDangNhap.ResumeLayout(false);
            grpDangNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            grpGiaoThuc.ResumeLayout(false);
            grpHopThu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Label lblMoTa;
        private GroupBox grpDangNhap;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblSoLuong;
        private NumericUpDown numSoLuong;
        private Label lblTotal;
        private Label lblRecent;
        private Button btnLogin;
        private GroupBox grpGiaoThuc;
        private RadioButton rdoPop3;
        private RadioButton rdoImap;
        private CheckBox chkRecentMode;
        private Label lblMayChu;
        private GroupBox grpHopThu;
        private ListView lvEmail;
        private ColumnHeader colEmail;
        private ColumnHeader colFrom;
        private ColumnHeader colThoiGian;
        private Label lblTrangThai;
    }
}
