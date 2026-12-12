namespace NT106.R14._1_Lab05_Nhom4.Bai06
{
    partial class DocEmailForm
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
            pnlThongTin = new Panel();
            lblFrom = new Label();
            lblFromGiaTri = new Label();
            lblTo = new Label();
            lblToGiaTri = new Label();
            lblDate = new Label();
            lblDateGiaTri = new Label();
            lblTieuDeEmail = new Label();
            btnTraLoi = new Button();
            pnlTepDinhKem = new Panel();
            flpTepDinhKem = new FlowLayoutPanel();
            lblTepDinhKem = new Label();
            webNoiDung = new WebBrowser();
            pnlThongTin.SuspendLayout();
            pnlTepDinhKem.SuspendLayout();
            SuspendLayout();
            //
            // pnlThongTin
            //
            pnlThongTin.BackColor = Color.FromArgb(245, 247, 250);
            pnlThongTin.Controls.Add(lblFrom);
            pnlThongTin.Controls.Add(lblFromGiaTri);
            pnlThongTin.Controls.Add(lblTo);
            pnlThongTin.Controls.Add(lblToGiaTri);
            pnlThongTin.Controls.Add(lblDate);
            pnlThongTin.Controls.Add(lblDateGiaTri);
            pnlThongTin.Controls.Add(lblTieuDeEmail);
            pnlThongTin.Controls.Add(btnTraLoi);
            pnlThongTin.Dock = DockStyle.Top;
            pnlThongTin.Location = new Point(0, 0);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(900, 132);
            pnlThongTin.TabIndex = 2;
            //
            // lblFrom
            //
            lblFrom.Font = new Font("Segoe UI", 10F);
            lblFrom.Location = new Point(16, 12);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(56, 24);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From:";
            //
            // lblFromGiaTri
            //
            lblFromGiaTri.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblFromGiaTri.AutoEllipsis = true;
            lblFromGiaTri.Font = new Font("Segoe UI", 10F);
            lblFromGiaTri.Location = new Point(76, 12);
            lblFromGiaTri.Name = "lblFromGiaTri";
            lblFromGiaTri.Size = new Size(660, 24);
            lblFromGiaTri.TabIndex = 1;
            //
            // lblTo
            //
            lblTo.Font = new Font("Segoe UI", 10F);
            lblTo.Location = new Point(16, 38);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(56, 24);
            lblTo.TabIndex = 2;
            lblTo.Text = "To:";
            //
            // lblToGiaTri
            //
            lblToGiaTri.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblToGiaTri.AutoEllipsis = true;
            lblToGiaTri.Font = new Font("Segoe UI", 10F);
            lblToGiaTri.Location = new Point(76, 38);
            lblToGiaTri.Name = "lblToGiaTri";
            lblToGiaTri.Size = new Size(660, 24);
            lblToGiaTri.TabIndex = 3;
            //
            // lblDate
            //
            lblDate.Font = new Font("Segoe UI", 10F);
            lblDate.Location = new Point(16, 64);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(56, 24);
            lblDate.TabIndex = 4;
            lblDate.Text = "Date:";
            //
            // lblDateGiaTri
            //
            lblDateGiaTri.Font = new Font("Segoe UI", 10F);
            lblDateGiaTri.Location = new Point(76, 64);
            lblDateGiaTri.Name = "lblDateGiaTri";
            lblDateGiaTri.Size = new Size(300, 24);
            lblDateGiaTri.TabIndex = 5;
            //
            // lblTieuDeEmail
            //
            lblTieuDeEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDeEmail.AutoEllipsis = true;
            lblTieuDeEmail.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTieuDeEmail.ForeColor = Color.FromArgb(35, 78, 120);
            lblTieuDeEmail.Location = new Point(16, 94);
            lblTieuDeEmail.Name = "lblTieuDeEmail";
            lblTieuDeEmail.Size = new Size(868, 32);
            lblTieuDeEmail.TabIndex = 6;
            //
            // btnTraLoi
            //
            btnTraLoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTraLoi.BackColor = Color.FromArgb(51, 122, 183);
            btnTraLoi.Cursor = Cursors.Hand;
            btnTraLoi.FlatAppearance.BorderSize = 0;
            btnTraLoi.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
            btnTraLoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
            btnTraLoi.FlatStyle = FlatStyle.Flat;
            btnTraLoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTraLoi.ForeColor = Color.White;
            btnTraLoi.Location = new Point(754, 12);
            btnTraLoi.Name = "btnTraLoi";
            btnTraLoi.Size = new Size(130, 38);
            btnTraLoi.TabIndex = 7;
            btnTraLoi.Text = "Reply";
            btnTraLoi.UseVisualStyleBackColor = false;
            btnTraLoi.Click += btnTraLoi_Click;
            //
            // pnlTepDinhKem
            //
            pnlTepDinhKem.BackColor = Color.FromArgb(245, 247, 250);
            pnlTepDinhKem.Controls.Add(flpTepDinhKem);
            pnlTepDinhKem.Controls.Add(lblTepDinhKem);
            pnlTepDinhKem.Dock = DockStyle.Bottom;
            pnlTepDinhKem.Location = new Point(0, 616);
            pnlTepDinhKem.Name = "pnlTepDinhKem";
            pnlTepDinhKem.Size = new Size(900, 54);
            pnlTepDinhKem.TabIndex = 1;
            //
            // flpTepDinhKem
            //
            flpTepDinhKem.AutoScroll = true;
            flpTepDinhKem.Dock = DockStyle.Fill;
            flpTepDinhKem.Location = new Point(110, 0);
            flpTepDinhKem.Name = "flpTepDinhKem";
            flpTepDinhKem.Size = new Size(790, 54);
            flpTepDinhKem.TabIndex = 1;
            //
            // lblTepDinhKem
            //
            lblTepDinhKem.Dock = DockStyle.Left;
            lblTepDinhKem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTepDinhKem.Location = new Point(0, 0);
            lblTepDinhKem.Name = "lblTepDinhKem";
            lblTepDinhKem.Padding = new Padding(16, 0, 0, 0);
            lblTepDinhKem.Size = new Size(110, 54);
            lblTepDinhKem.TabIndex = 0;
            lblTepDinhKem.Text = "Đính kèm:";
            lblTepDinhKem.TextAlign = ContentAlignment.MiddleLeft;
            //
            // webNoiDung
            //
            webNoiDung.Dock = DockStyle.Fill;
            webNoiDung.Location = new Point(0, 132);
            webNoiDung.MinimumSize = new Size(20, 20);
            webNoiDung.Name = "webNoiDung";
            webNoiDung.ScriptErrorsSuppressed = true;
            webNoiDung.Size = new Size(900, 484);
            webNoiDung.TabIndex = 0;
            webNoiDung.Navigating += webNoiDung_Navigating;
            //
            // DocEmailForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 670);
            Controls.Add(webNoiDung);
            Controls.Add(pnlTepDinhKem);
            Controls.Add(pnlThongTin);
            MinimumSize = new Size(700, 500);
            Name = "DocEmailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đọc email";
            pnlThongTin.ResumeLayout(false);
            pnlTepDinhKem.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlThongTin;
        private Label lblFrom;
        private Label lblFromGiaTri;
        private Label lblTo;
        private Label lblToGiaTri;
        private Label lblDate;
        private Label lblDateGiaTri;
        private Label lblTieuDeEmail;
        private Button btnTraLoi;
        private Panel pnlTepDinhKem;
        private FlowLayoutPanel flpTepDinhKem;
        private Label lblTepDinhKem;
        private WebBrowser webNoiDung;
    }
}
