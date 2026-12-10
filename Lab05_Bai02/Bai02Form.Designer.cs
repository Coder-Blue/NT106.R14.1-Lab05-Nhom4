namespace NT106.R14._1_Lab05_Nhom4.Bai02
{
    partial class Bai02Form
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
            grpHopThu = new GroupBox();
            lvEmail = new ListView();
            colEmail = new ColumnHeader();
            colFrom = new ColumnHeader();
            colThoiGian = new ColumnHeader();
            lblTrangThai = new Label();
            grpDangNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            grpHopThu.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(35, 78, 120);
            lblTieuDe.Location = new Point(34, 27);
            lblTieuDe.Margin = new Padding(4, 0, 4, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1000, 63);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "BÀI 02 - ĐỌC EMAIL QUA IMAP";
            // 
            // lblMoTa
            // 
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.ForeColor = Color.FromArgb(100, 100, 100);
            lblMoTa.Location = new Point(34, 90);
            lblMoTa.Margin = new Padding(4, 0, 4, 0);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(1303, 40);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Kết nối Gmail IMAP (imap.gmail.com:993, SSL) bằng MailKit để đọc danh sách email mới nhất trong Inbox.";
            // 
            // grpDangNhap
            // 
            grpDangNhap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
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
            grpDangNhap.Location = new Point(34, 147);
            grpDangNhap.Margin = new Padding(4, 5, 4, 5);
            grpDangNhap.Name = "grpDangNhap";
            grpDangNhap.Padding = new Padding(4, 5, 4, 5);
            grpDangNhap.Size = new Size(1303, 197);
            grpDangNhap.TabIndex = 2;
            grpDangNhap.TabStop = false;
            grpDangNhap.Text = "Đăng nhập Gmail (IMAP)";
            // 
            // btnLogin
            // 
            btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogin.BackColor = Color.FromArgb(51, 122, 183);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(1077, 47);
            btnLogin.Margin = new Padding(4, 5, 4, 5);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(203, 117);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblRecent
            // 
            lblRecent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRecent.ForeColor = Color.FromArgb(35, 78, 120);
            lblRecent.Location = new Point(611, 123);
            lblRecent.Margin = new Padding(4, 0, 4, 0);
            lblRecent.Name = "lblRecent";
            lblRecent.Size = new Size(266, 40);
            lblRecent.TabIndex = 7;
            lblRecent.Text = "Recent: 0";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(35, 78, 120);
            lblTotal.Location = new Point(323, 123);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(266, 40);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Total: 0";
            // 
            // numSoLuong
            // 
            numSoLuong.Font = new Font("Segoe UI", 10F);
            numSoLuong.Location = new Point(146, 117);
            numSoLuong.Margin = new Padding(4, 5, 4, 5);
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(126, 34);
            numSoLuong.TabIndex = 5;
            numSoLuong.Value = new decimal(new int[] { 36, 0, 0, 0 });
            numSoLuong.ValueChanged += numSoLuong_ValueChanged;
            // 
            // lblSoLuong
            // 
            lblSoLuong.Font = new Font("Segoe UI", 10F);
            lblSoLuong.Location = new Point(23, 123);
            lblSoLuong.Margin = new Padding(4, 0, 4, 0);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(114, 40);
            lblSoLuong.TabIndex = 4;
            lblSoLuong.Text = "Giới hạn:";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(740, 47);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Gmail App Password";
            txtPassword.Size = new Size(313, 34);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(611, 53);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(120, 40);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(146, 47);
            txtEmail.Margin = new Padding(4, 5, 4, 5);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "example@gmail.com";
            txtEmail.Size = new Size(441, 34);
            txtEmail.TabIndex = 1;
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.Location = new Point(23, 53);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(114, 40);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";
            // 
            // grpHopThu
            // 
            grpHopThu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpHopThu.Controls.Add(lvEmail);
            grpHopThu.Font = new Font("Segoe UI", 10F);
            grpHopThu.Location = new Point(34, 363);
            grpHopThu.Margin = new Padding(4, 5, 4, 5);
            grpHopThu.Name = "grpHopThu";
            grpHopThu.Padding = new Padding(4, 5, 4, 5);
            grpHopThu.Size = new Size(1303, 637);
            grpHopThu.TabIndex = 3;
            grpHopThu.TabStop = false;
            grpHopThu.Text = "Hộp thư đến (Inbox)";
            // 
            // lvEmail
            // 
            lvEmail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvEmail.Columns.AddRange(new ColumnHeader[] { colEmail, colFrom, colThoiGian });
            lvEmail.Font = new Font("Segoe UI", 9.5F);
            lvEmail.FullRowSelect = true;
            lvEmail.GridLines = true;
            lvEmail.Location = new Point(20, 43);
            lvEmail.Margin = new Padding(4, 5, 4, 5);
            lvEmail.MultiSelect = false;
            lvEmail.Name = "lvEmail";
            lvEmail.Size = new Size(1261, 567);
            lvEmail.TabIndex = 0;
            lvEmail.UseCompatibleStateImageBehavior = false;
            lvEmail.View = View.Details;
            // 
            // colEmail
            // 
            colEmail.Text = "Email";
            colEmail.Width = 420;
            // 
            // colFrom
            // 
            colFrom.Text = "From";
            colFrom.Width = 280;
            // 
            // colThoiGian
            // 
            colThoiGian.Text = "Thời gian";
            colThoiGian.Width = 160;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblTrangThai.ForeColor = Color.FromArgb(100, 100, 100);
            lblTrangThai.Location = new Point(34, 987);
            lblTrangThai.Margin = new Padding(4, 0, 4, 0);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(1303, 40);
            lblTrangThai.TabIndex = 4;
            lblTrangThai.Text = "Sẵn sàng.";
            // 
            // Bai02Form
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1371, 1050);
            Controls.Add(lblTrangThai);
            Controls.Add(grpHopThu);
            Controls.Add(grpDangNhap);
            Controls.Add(lblMoTa);
            Controls.Add(lblTieuDe);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1276, 929);
            Name = "Bai02Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bài 02 - Đọc Email qua IMAP";
            FormClosing += Bai02Form_FormClosing;
            grpDangNhap.ResumeLayout(false);
            grpDangNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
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
        private GroupBox grpHopThu;
        private ListView lvEmail;
        private ColumnHeader colEmail;
        private ColumnHeader colFrom;
        private ColumnHeader colThoiGian;
        private Label lblTrangThai;
    }
}
