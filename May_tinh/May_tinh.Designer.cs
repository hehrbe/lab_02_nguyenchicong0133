namespace May_tinh
{
    partial class May_tinh
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            label1 = new Label();
            label2 = new Label();
            txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            lblKetQua = new Label();
            lstLichSu = new ListBox();
            lblLichSu = new Label();
            btnXoaLichSu = new Button();
            SuspendLayout();
            // 
            // btnCong
            // 
            btnCong.Font = new Font("Segoe UI", 21.75F);
            btnCong.Location = new Point(138, 146);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(75, 74);
            btnCong.TabIndex = 0;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnCong_Click;
            // 
            // btnTru
            // 
            btnTru.Font = new Font("Segoe UI", 21.75F);
            btnTru.Location = new Point(302, 146);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(75, 74);
            btnTru.TabIndex = 0;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnTru_Click;
            // 
            // btnNhan
            // 
            btnNhan.Font = new Font("Segoe UI", 21.75F);
            btnNhan.Location = new Point(440, 148);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(75, 74);
            btnNhan.TabIndex = 0;
            btnNhan.Text = "*";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnNhan_Click;
            // 
            // btnChia
            // 
            btnChia.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChia.ForeColor = SystemColors.ControlText;
            btnChia.Location = new Point(575, 146);
            btnChia.Name = "btnChia";
            btnChia.RightToLeft = RightToLeft.No;
            btnChia.Size = new Size(75, 74);
            btnChia.TabIndex = 0;
            btnChia.Text = "÷";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnChia_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(109, 56);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 1;
            label1.Text = "Số thứ 1:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(109, 100);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 2;
            label2.Text = "Số thứ 2:";
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(246, 53);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(269, 23);
            txtSo1.TabIndex = 3;
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(246, 95);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(269, 23);
            txtSo2.TabIndex = 3;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKetQua.ForeColor = SystemColors.ActiveCaption;
            lblKetQua.Location = new Point(109, 251);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(89, 30);
            lblKetQua.TabIndex = 4;
            lblKetQua.Text = "Kết quả:";
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(109, 344);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(667, 94);
            lstLichSu.TabIndex = 5;
            lstLichSu.SelectedIndexChanged += lstLichSu_SelectedIndexChanged;
            // 
            // lblLichSu
            // 
            lblLichSu.AutoSize = true;
            lblLichSu.Location = new Point(109, 314);
            lblLichSu.Name = "lblLichSu";
            lblLichSu.Size = new Size(98, 15);
            lblLichSu.TabIndex = 6;
            lblLichSu.Text = "Lịch sử tính toán:";
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Location = new Point(476, 267);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(132, 49);
            btnXoaLichSu.TabIndex = 7;
            btnXoaLichSu.Text = "Xóa lịch sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // May_tinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnXoaLichSu);
            Controls.Add(lblLichSu);
            Controls.Add(lstLichSu);
            Controls.Add(lblKetQua);
            Controls.Add(txtSo2);
            Controls.Add(txtSo1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Name = "May_tinh";
            Text = "Máy tính 4 phép tính";
            Load += May_tinh_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private void BtnTru_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BtnCong_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BtnNhan_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BtnChia_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void BtnXoaLichSu_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void LstLichSu_SelectedIndexChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void May_tinh_Load(object sender, EventArgs e)
        {
        }

        #endregion

        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Label label1;
        private Label label2;
        private TextBox txtSo1;
        private TextBox txtSo2;
        private Label lblKetQua;
        private ListBox lstLichSu;
        private Label lblLichSu;
        private Button btnXoaLichSu;
    }
}