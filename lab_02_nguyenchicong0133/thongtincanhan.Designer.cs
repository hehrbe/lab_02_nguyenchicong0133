
namespace lab_02_nguyenchicong0133
{
    partial class thongtincanhan
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHo_ten;
        private Label lblGioi_tinh;
        private Label lblNgay_sinh;
        private Label lblSo_thich;

        private CheckBox ckDoc_sach;
        private CheckBox ckThe_thao;
        private CheckBox ckAm_nhac;

        private TextBox txtHoten;

        private RadioButton RB_Nam;
        private RadioButton RB_Nu;

        private DateTimePicker dateTimePicker1;
        private Button B_Xac_nhan;
        private PictureBox pictureBox1;

        private Label label1;
        private Label label2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(thongtincanhan));
            lblHo_ten = new Label();
            lblGioi_tinh = new Label();
            lblNgay_sinh = new Label();
            lblSo_thich = new Label();
            ckDoc_sach = new CheckBox();
            ckThe_thao = new CheckBox();
            ckAm_nhac = new CheckBox();
            txtHoten = new TextBox();
            RB_Nam = new RadioButton();
            RB_Nu = new RadioButton();
            dateTimePicker1 = new DateTimePicker();
            B_Xac_nhan = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            lblKetQua = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblHo_ten
            // 
            lblHo_ten.AutoSize = true;
            lblHo_ten.Location = new Point(103, 77);
            lblHo_ten.Name = "lblHo_ten";
            lblHo_ten.Size = new Size(58, 15);
            lblHo_ten.TabIndex = 0;
            lblHo_ten.Text = "Họ và tên";
            // 
            // lblGioi_tinh
            // 
            lblGioi_tinh.AutoSize = true;
            lblGioi_tinh.Location = new Point(103, 113);
            lblGioi_tinh.Name = "lblGioi_tinh";
            lblGioi_tinh.Size = new Size(52, 15);
            lblGioi_tinh.TabIndex = 2;
            lblGioi_tinh.Text = "Giới tính";
            // 
            // lblNgay_sinh
            // 
            lblNgay_sinh.AutoSize = true;
            lblNgay_sinh.Location = new Point(103, 173);
            lblNgay_sinh.Name = "lblNgay_sinh";
            lblNgay_sinh.Size = new Size(60, 15);
            lblNgay_sinh.TabIndex = 5;
            lblNgay_sinh.Text = "Ngày sinh";
            // 
            // lblSo_thich
            // 
            lblSo_thich.AutoSize = true;
            lblSo_thich.Location = new Point(103, 224);
            lblSo_thich.Name = "lblSo_thich";
            lblSo_thich.Size = new Size(50, 15);
            lblSo_thich.TabIndex = 7;
            lblSo_thich.Text = "Sở thích";
            // 
            // ckDoc_sach
            // 
            ckDoc_sach.AutoSize = true;
            ckDoc_sach.Location = new Point(209, 224);
            ckDoc_sach.Name = "ckDoc_sach";
            ckDoc_sach.Size = new Size(74, 19);
            ckDoc_sach.TabIndex = 8;
            ckDoc_sach.Text = "Đọc sách";
            // 
            // ckThe_thao
            // 
            ckThe_thao.AutoSize = true;
            ckThe_thao.Location = new Point(209, 249);
            ckThe_thao.Name = "ckThe_thao";
            ckThe_thao.Size = new Size(73, 19);
            ckThe_thao.TabIndex = 9;
            ckThe_thao.Text = "Thể thao";
            // 
            // ckAm_nhac
            // 
            ckAm_nhac.AutoSize = true;
            ckAm_nhac.Location = new Point(209, 274);
            ckAm_nhac.Name = "ckAm_nhac";
            ckAm_nhac.Size = new Size(74, 19);
            ckAm_nhac.TabIndex = 10;
            ckAm_nhac.Text = "Âm nhạc";
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(209, 77);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(207, 23);
            txtHoten.TabIndex = 1;
            // 
            // RB_Nam
            // 
            RB_Nam.AutoSize = true;
            RB_Nam.Location = new Point(213, 118);
            RB_Nam.Name = "RB_Nam";
            RB_Nam.Size = new Size(51, 19);
            RB_Nam.TabIndex = 3;
            RB_Nam.Text = "Nam";
            // 
            // RB_Nu
            // 
            RB_Nu.AutoSize = true;
            RB_Nu.Location = new Point(334, 118);
            RB_Nu.Name = "RB_Nu";
            RB_Nu.Size = new Size(41, 19);
            RB_Nu.TabIndex = 4;
            RB_Nu.Text = "Nữ";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(209, 173);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 6;
            dateTimePicker1.Value = new DateTime(2006, 10, 12, 0, 0, 0, 0);
            // 
            // B_Xac_nhan
            // 
            B_Xac_nhan.BackColor = Color.Crimson;
            B_Xac_nhan.ForeColor = Color.YellowGreen;
            B_Xac_nhan.Location = new Point(209, 323);
            B_Xac_nhan.Name = "B_Xac_nhan";
            B_Xac_nhan.Size = new Size(138, 46);
            B_Xac_nhan.TabIndex = 11;
            B_Xac_nhan.Text = "Xác nhận";
            B_Xac_nhan.UseVisualStyleBackColor = false;
            B_Xac_nhan.Click += B_Xac_nhan_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(503, 81);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(152, 162);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 356);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 392);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 14;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(85, 392);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(0, 15);
            lblKetQua.TabIndex = 15;
            lblKetQua.Click += label3_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(66, 392);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 16;
            // 
            // thongtincanhan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(lblKetQua);
            Controls.Add(lblHo_ten);
            Controls.Add(txtHoten);
            Controls.Add(lblGioi_tinh);
            Controls.Add(RB_Nam);
            Controls.Add(RB_Nu);
            Controls.Add(lblNgay_sinh);
            Controls.Add(dateTimePicker1);
            Controls.Add(lblSo_thich);
            Controls.Add(ckDoc_sach);
            Controls.Add(ckThe_thao);
            Controls.Add(ckAm_nhac);
            Controls.Add(B_Xac_nhan);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(label2);
            Name = "thongtincanhan";
            Text = "Thông tin cá nhân";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblKetQua;
        private Label label3;
    }
}
