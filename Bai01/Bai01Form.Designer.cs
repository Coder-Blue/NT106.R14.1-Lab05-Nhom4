namespace NT106.R14._1_Lab05_Nhom4.Bai01
{
    partial class Bai01Form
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
            grpTaiKhoan = new GroupBox();
            lblFrom = new Label();
            txtFrom = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblGhiChu = new Label();
            grpNoiDung = new GroupBox();
            lblTo = new Label();
            txtTo = new TextBox();
            lblSubject = new Label();
            txtSubject = new TextBox();
            btnSend = new Button();
            lblBody = new Label();
            txtBody = new TextBox();
            lblTrangThai = new Label();
            grpTaiKhoan.SuspendLayout();
            grpNoiDung.SuspendLayout();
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
            lblTieuDe.Text = "BÀI 01 - GỬI EMAIL QUA SMTP";
            //
            // lblMoTa
            //
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.ForeColor = Color.FromArgb(100, 100, 100);
            lblMoTa.Location = new Point(24, 54);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(852, 24);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Gửi email văn bản qua máy chủ Gmail SMTP (smtp.gmail.com:465, SSL) bằng MailKit.";
            //
            // grpTaiKhoan
            //
            grpTaiKhoan.Controls.Add(lblGhiChu);
            grpTaiKhoan.Controls.Add(txtPassword);
            grpTaiKhoan.Controls.Add(lblPassword);
            grpTaiKhoan.Controls.Add(txtFrom);
            grpTaiKhoan.Controls.Add(lblFrom);
            grpTaiKhoan.Font = new Font("Segoe UI", 10F);
            grpTaiKhoan.Location = new Point(24, 90);
            grpTaiKhoan.Name = "grpTaiKhoan";
            grpTaiKhoan.Size = new Size(852, 106);
            grpTaiKhoan.TabIndex = 2;
            grpTaiKhoan.TabStop = false;
            grpTaiKhoan.Text = "Tài khoản gửi (Gmail)";
            //
            // lblFrom
            //
            lblFrom.Font = new Font("Segoe UI", 10F);
            lblFrom.Location = new Point(16, 32);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(86, 24);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From:";
            //
            // txtFrom
            //
            txtFrom.Font = new Font("Segoe UI", 10F);
            txtFrom.Location = new Point(108, 28);
            txtFrom.Name = "txtFrom";
            txtFrom.PlaceholderText = "example@gmail.com";
            txtFrom.Size = new Size(306, 28);
            txtFrom.TabIndex = 1;
            //
            // lblPassword
            //
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(434, 32);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(86, 24);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            //
            // txtPassword
            //
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(526, 28);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Gmail App Password";
            txtPassword.Size = new Size(310, 28);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblGhiChu
            //
            lblGhiChu.Font = new Font("Segoe UI", 9F);
            lblGhiChu.ForeColor = Color.FromArgb(120, 120, 120);
            lblGhiChu.Location = new Point(108, 66);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(728, 24);
            lblGhiChu.TabIndex = 4;
            lblGhiChu.Text = "Sử dụng Gmail App Password (16 ký tự); khoảng trắng sẽ được tự động loại bỏ khi đăng nhập.";
            //
            // grpNoiDung
            //
            grpNoiDung.Controls.Add(txtBody);
            grpNoiDung.Controls.Add(lblBody);
            grpNoiDung.Controls.Add(btnSend);
            grpNoiDung.Controls.Add(txtSubject);
            grpNoiDung.Controls.Add(lblSubject);
            grpNoiDung.Controls.Add(txtTo);
            grpNoiDung.Controls.Add(lblTo);
            grpNoiDung.Font = new Font("Segoe UI", 10F);
            grpNoiDung.Location = new Point(24, 208);
            grpNoiDung.Name = "grpNoiDung";
            grpNoiDung.Size = new Size(852, 356);
            grpNoiDung.TabIndex = 3;
            grpNoiDung.TabStop = false;
            grpNoiDung.Text = "Nội dung email";
            //
            // lblTo
            //
            lblTo.Font = new Font("Segoe UI", 10F);
            lblTo.Location = new Point(16, 32);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(86, 24);
            lblTo.TabIndex = 0;
            lblTo.Text = "To:";
            //
            // txtTo
            //
            txtTo.Font = new Font("Segoe UI", 10F);
            txtTo.Location = new Point(108, 28);
            txtTo.Name = "txtTo";
            txtTo.PlaceholderText = "nguoinhan@gmail.com";
            txtTo.Size = new Size(568, 28);
            txtTo.TabIndex = 1;
            //
            // lblSubject
            //
            lblSubject.Font = new Font("Segoe UI", 10F);
            lblSubject.Location = new Point(16, 72);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(86, 24);
            lblSubject.TabIndex = 2;
            lblSubject.Text = "Subject:";
            //
            // txtSubject
            //
            txtSubject.Font = new Font("Segoe UI", 10F);
            txtSubject.Location = new Point(108, 68);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(568, 28);
            txtSubject.TabIndex = 3;
            //
            // btnSend
            //
            btnSend.BackColor = Color.FromArgb(51, 122, 183);
            btnSend.Cursor = Cursors.Hand;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnSend.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(690, 28);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(146, 68);
            btnSend.TabIndex = 4;
            btnSend.Text = "SEND";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            //
            // lblBody
            //
            lblBody.Font = new Font("Segoe UI", 10F);
            lblBody.Location = new Point(16, 114);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(86, 24);
            lblBody.TabIndex = 5;
            lblBody.Text = "Body:";
            //
            // txtBody
            //
            txtBody.AcceptsReturn = true;
            txtBody.Font = new Font("Segoe UI", 10F);
            txtBody.Location = new Point(108, 112);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(728, 228);
            txtBody.TabIndex = 6;
            //
            // lblTrangThai
            //
            lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblTrangThai.ForeColor = Color.FromArgb(100, 100, 100);
            lblTrangThai.Location = new Point(24, 578);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(852, 24);
            lblTrangThai.TabIndex = 4;
            lblTrangThai.Text = "Sẵn sàng.";
            //
            // Bai01Form
            //
            AcceptButton = btnSend;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 620);
            Controls.Add(lblTrangThai);
            Controls.Add(grpNoiDung);
            Controls.Add(grpTaiKhoan);
            Controls.Add(lblMoTa);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Bai01Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bài 01 - Gửi Email qua SMTP";
            FormClosing += Bai01Form_FormClosing;
            grpTaiKhoan.ResumeLayout(false);
            grpTaiKhoan.PerformLayout();
            grpNoiDung.ResumeLayout(false);
            grpNoiDung.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Label lblMoTa;
        private GroupBox grpTaiKhoan;
        private Label lblFrom;
        private TextBox txtFrom;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblGhiChu;
        private GroupBox grpNoiDung;
        private Label lblTo;
        private TextBox txtTo;
        private Label lblSubject;
        private TextBox txtSubject;
        private Button btnSend;
        private Label lblBody;
        private TextBox txtBody;
        private Label lblTrangThai;
    }
}
