namespace NT106.R14._1_Lab05_Nhom4.Bai06
{
    partial class SoanEmailForm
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
            lblFrom = new Label();
            txtFrom = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblTo = new Label();
            txtTo = new TextBox();
            lblSubject = new Label();
            txtSubject = new TextBox();
            lblBody = new Label();
            chkHtml = new CheckBox();
            txtBody = new TextBox();
            lblAttachment = new Label();
            lstTepDinhKem = new ListBox();
            btnBrowse = new Button();
            btnXoaTep = new Button();
            lblTrangThai = new Label();
            btnSend = new Button();
            SuspendLayout();
            //
            // lblTieuDe
            //
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(35, 78, 120);
            lblTieuDe.Location = new Point(20, 12);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(640, 34);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "SOẠN EMAIL MỚI";
            //
            // lblFrom
            //
            lblFrom.Font = new Font("Segoe UI", 10F);
            lblFrom.Location = new Point(20, 60);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(84, 24);
            lblFrom.TabIndex = 1;
            lblFrom.Text = "From:";
            //
            // txtFrom
            //
            txtFrom.BackColor = Color.FromArgb(245, 247, 250);
            txtFrom.Font = new Font("Segoe UI", 10F);
            txtFrom.Location = new Point(110, 56);
            txtFrom.Name = "txtFrom";
            txtFrom.ReadOnly = true;
            txtFrom.Size = new Size(550, 30);
            txtFrom.TabIndex = 2;
            txtFrom.TabStop = false;
            //
            // lblName
            //
            lblName.Font = new Font("Segoe UI", 10F);
            lblName.Location = new Point(20, 96);
            lblName.Name = "lblName";
            lblName.Size = new Size(84, 24);
            lblName.TabIndex = 3;
            lblName.Text = "Name:";
            //
            // txtName
            //
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(110, 92);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Tên hiển thị của người gửi";
            txtName.Size = new Size(550, 30);
            txtName.TabIndex = 4;
            //
            // lblTo
            //
            lblTo.Font = new Font("Segoe UI", 10F);
            lblTo.Location = new Point(20, 132);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(84, 24);
            lblTo.TabIndex = 5;
            lblTo.Text = "To:";
            //
            // txtTo
            //
            txtTo.Font = new Font("Segoe UI", 10F);
            txtTo.Location = new Point(110, 128);
            txtTo.Name = "txtTo";
            txtTo.PlaceholderText = "a@gmail.com, b@gm.uit.edu.vn";
            txtTo.Size = new Size(550, 30);
            txtTo.TabIndex = 6;
            //
            // lblSubject
            //
            lblSubject.Font = new Font("Segoe UI", 10F);
            lblSubject.Location = new Point(20, 168);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(84, 24);
            lblSubject.TabIndex = 7;
            lblSubject.Text = "Subject:";
            //
            // txtSubject
            //
            txtSubject.Font = new Font("Segoe UI", 10F);
            txtSubject.Location = new Point(110, 164);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(550, 30);
            txtSubject.TabIndex = 8;
            //
            // lblBody
            //
            lblBody.Font = new Font("Segoe UI", 10F);
            lblBody.Location = new Point(20, 204);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(84, 24);
            lblBody.TabIndex = 9;
            lblBody.Text = "Body:";
            //
            // chkHtml
            //
            chkHtml.Font = new Font("Segoe UI", 10F);
            chkHtml.Location = new Point(110, 202);
            chkHtml.Name = "chkHtml";
            chkHtml.Size = new Size(260, 28);
            chkHtml.TabIndex = 10;
            chkHtml.Text = "HTML (gửi nội dung dạng HTML)";
            chkHtml.UseVisualStyleBackColor = true;
            //
            // txtBody
            //
            txtBody.AcceptsReturn = true;
            txtBody.AcceptsTab = true;
            txtBody.Font = new Font("Segoe UI", 10F);
            txtBody.Location = new Point(110, 234);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(550, 228);
            txtBody.TabIndex = 11;
            //
            // lblAttachment
            //
            lblAttachment.Font = new Font("Segoe UI", 10F);
            lblAttachment.Location = new Point(20, 478);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(88, 24);
            lblAttachment.TabIndex = 12;
            lblAttachment.Text = "Attachment:";
            //
            // lstTepDinhKem
            //
            lstTepDinhKem.Font = new Font("Segoe UI", 9.5F);
            lstTepDinhKem.FormattingEnabled = true;
            lstTepDinhKem.Location = new Point(110, 476);
            lstTepDinhKem.Name = "lstTepDinhKem";
            lstTepDinhKem.Size = new Size(430, 84);
            lstTepDinhKem.TabIndex = 13;
            //
            // btnBrowse
            //
            btnBrowse.BackColor = Color.FromArgb(240, 240, 240);
            btnBrowse.Cursor = Cursors.Hand;
            btnBrowse.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI", 10F);
            btnBrowse.Location = new Point(550, 476);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(110, 38);
            btnBrowse.TabIndex = 14;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            //
            // btnXoaTep
            //
            btnXoaTep.BackColor = Color.FromArgb(240, 240, 240);
            btnXoaTep.Cursor = Cursors.Hand;
            btnXoaTep.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnXoaTep.FlatStyle = FlatStyle.Flat;
            btnXoaTep.Font = new Font("Segoe UI", 10F);
            btnXoaTep.ForeColor = Color.FromArgb(192, 57, 43);
            btnXoaTep.Location = new Point(550, 522);
            btnXoaTep.Name = "btnXoaTep";
            btnXoaTep.Size = new Size(110, 38);
            btnXoaTep.TabIndex = 15;
            btnXoaTep.Text = "Xóa tệp";
            btnXoaTep.UseVisualStyleBackColor = false;
            btnXoaTep.Click += btnXoaTep_Click;
            //
            // lblTrangThai
            //
            lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblTrangThai.ForeColor = Color.FromArgb(100, 100, 100);
            lblTrangThai.Location = new Point(20, 584);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(490, 24);
            lblTrangThai.TabIndex = 16;
            lblTrangThai.Text = "Sẵn sàng.";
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
            btnSend.Location = new Point(530, 574);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(130, 44);
            btnSend.TabIndex = 17;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            //
            // SoanEmailForm
            //
            AcceptButton = btnSend;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(680, 634);
            Controls.Add(btnSend);
            Controls.Add(lblTrangThai);
            Controls.Add(btnXoaTep);
            Controls.Add(btnBrowse);
            Controls.Add(lstTepDinhKem);
            Controls.Add(lblAttachment);
            Controls.Add(txtBody);
            Controls.Add(chkHtml);
            Controls.Add(lblBody);
            Controls.Add(txtSubject);
            Controls.Add(lblSubject);
            Controls.Add(txtTo);
            Controls.Add(lblTo);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtFrom);
            Controls.Add(lblFrom);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SoanEmailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Send Mail";
            FormClosing += SoanEmailForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblFrom;
        private TextBox txtFrom;
        private Label lblName;
        private TextBox txtName;
        private Label lblTo;
        private TextBox txtTo;
        private Label lblSubject;
        private TextBox txtSubject;
        private Label lblBody;
        private CheckBox chkHtml;
        private TextBox txtBody;
        private Label lblAttachment;
        private ListBox lstTepDinhKem;
        private Button btnBrowse;
        private Button btnXoaTep;
        private Label lblTrangThai;
        private Button btnSend;
    }
}
