namespace NT106.R14._1_Lab05_Nhom4
{
    partial class NavigationMenu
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
            lblPhuDe = new Label();
            lblHuongDan = new Label();
            lblGhiChu = new Label();
            btnBai01 = new Button();
            btnBai02 = new Button();
            btnBai04 = new Button();
            btnBai05 = new Button();
            SuspendLayout();
            //
            // lblTieuDe
            //
            lblTieuDe.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(35, 78, 120);
            lblTieuDe.Location = new Point(0, 26);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(980, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "LAB 05 - GỬI VÀ NHẬN EMAIL TRONG C#";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblPhuDe
            //
            lblPhuDe.Font = new Font("Segoe UI", 11F);
            lblPhuDe.ForeColor = Color.FromArgb(100, 100, 100);
            lblPhuDe.Location = new Point(0, 78);
            lblPhuDe.Name = "lblPhuDe";
            lblPhuDe.Size = new Size(980, 28);
            lblPhuDe.TabIndex = 1;
            lblPhuDe.Text = "NT106.R14.1 - Nhóm 4";
            lblPhuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblHuongDan
            //
            lblHuongDan.Font = new Font("Segoe UI", 10F);
            lblHuongDan.ForeColor = Color.FromArgb(70, 70, 70);
            lblHuongDan.Location = new Point(0, 128);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(980, 26);
            lblHuongDan.TabIndex = 2;
            lblHuongDan.Text = "Chọn một bài thực hành để mở form điều hướng.";
            lblHuongDan.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblGhiChu
            //
            lblGhiChu.Font = new Font("Segoe UI", 9F);
            lblGhiChu.ForeColor = Color.FromArgb(120, 120, 120);
            lblGhiChu.Location = new Point(0, 468);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(980, 40);
            lblGhiChu.TabIndex = 8;
            lblGhiChu.Text = "Lưu ý: cần bật xác minh 2 bước và tạo App Password trước khi đăng nhập Gmail.";
            lblGhiChu.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnBai01
            //
            btnBai01.BackColor = Color.FromArgb(51, 122, 183);
            btnBai01.Cursor = Cursors.Hand;
            btnBai01.FlatAppearance.BorderSize = 0;
            btnBai01.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnBai01.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnBai01.FlatStyle = FlatStyle.Flat;
            btnBai01.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnBai01.ForeColor = Color.White;
            btnBai01.Location = new Point(205, 200);
            btnBai01.Name = "btnBai01";
            btnBai01.Size = new Size(270, 105);
            btnBai01.TabIndex = 3;
            btnBai01.Text = "Bài 01\nGửi Email qua SMTP";
            btnBai01.UseVisualStyleBackColor = false;
            btnBai01.Click += btnBai01_Click;
            //
            // btnBai02
            //
            btnBai02.BackColor = Color.FromArgb(51, 122, 183);
            btnBai02.Cursor = Cursors.Hand;
            btnBai02.FlatAppearance.BorderSize = 0;
            btnBai02.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnBai02.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnBai02.FlatStyle = FlatStyle.Flat;
            btnBai02.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnBai02.ForeColor = Color.White;
            btnBai02.Location = new Point(505, 200);
            btnBai02.Name = "btnBai02";
            btnBai02.Size = new Size(270, 105);
            btnBai02.TabIndex = 4;
            btnBai02.Text = "Bài 02\nĐọc Email qua IMAP";
            btnBai02.UseVisualStyleBackColor = false;
            btnBai02.Click += btnBai02_Click;
            //
            // btnBai04
            //
            btnBai04.BackColor = Color.FromArgb(51, 122, 183);
            btnBai04.Cursor = Cursors.Hand;
            btnBai04.FlatAppearance.BorderSize = 0;
            btnBai04.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnBai04.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnBai04.FlatStyle = FlatStyle.Flat;
            btnBai04.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnBai04.ForeColor = Color.White;
            btnBai04.Location = new Point(205, 330);
            btnBai04.Name = "btnBai04";
            btnBai04.Size = new Size(270, 105);
            btnBai04.TabIndex = 5;
            btnBai04.Text = "Bài 04\nQuản lý phòng vé";
            btnBai04.UseVisualStyleBackColor = false;
            btnBai04.Click += btnBai04_Click;
            //
            // btnBai05
            //
            btnBai05.BackColor = Color.FromArgb(51, 122, 183);
            btnBai05.Cursor = Cursors.Hand;
            btnBai05.FlatAppearance.BorderSize = 0;
            btnBai05.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnBai05.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnBai05.FlatStyle = FlatStyle.Flat;
            btnBai05.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnBai05.ForeColor = Color.White;
            btnBai05.Location = new Point(505, 330);
            btnBai05.Name = "btnBai05";
            btnBai05.Size = new Size(270, 105);
            btnBai05.TabIndex = 6;
            btnBai05.Text = "Bài 05\nHôm nay ăn gì?";
            btnBai05.UseVisualStyleBackColor = false;
            btnBai05.Click += btnBai05_Click;
            //
            // NavigationMenu
            //
            AcceptButton = btnBai01;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(980, 540);
            Controls.Add(btnBai05);
            Controls.Add(btnBai04);
            Controls.Add(btnBai02);
            Controls.Add(btnBai01);
            Controls.Add(lblGhiChu);
            Controls.Add(lblHuongDan);
            Controls.Add(lblPhuDe);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "NavigationMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NT106.R14.1-Lab05-Nhom4";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Label lblPhuDe;
        private Label lblHuongDan;
        private Label lblGhiChu;
        private Button btnBai01;
        private Button btnBai02;
        private Button btnBai04;
        private Button btnBai05;
    }
}
