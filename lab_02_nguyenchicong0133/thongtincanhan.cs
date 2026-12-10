namespace lab_02_nguyenchicong0133
{
    public partial class thongtincanhan : Form
    {
        public thongtincanhan()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void B_Xac_nhan_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu bắt buộc
            if (string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show(
                "Vui lòng nhập họ tên!",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                txtHoten.Focus();
                return;
            }
            if (txtHoten.Text.Any(char.IsDigit))
            {
                MessageBox.Show(
                    "Họ tên không được chứa số!",
                    "Thông tin không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtHoten.Focus();
                return;
            }
            // 2. Lấy giới tính từ RadioButton
            string gioiTinh = RB_Nam.Checked ? "Nam" : "Nữ";
            // 3. Tính tuổi từ DateTimePicker
            int tuoi = DateTime.Now.Year - dateTimePicker1.Value.Year;
            // 4. Gom các sở thích đã chọn từ CheckBox
            List<string> soThich = new List<string>();
            if (ckDoc_sach.Checked) soThich.Add("Đọc sách");
            if (ckThe_thao.Checked) soThich.Add("Thể thao");
            if (ckAm_nhac.Checked) soThich.Add("Âm nhạc");
            string chuoiSoThich = soThich.Count > 0
            ? string.Join(", ", soThich)
            : "chưa chọn sở thích nào";
            // 5. Hiển thị kết quả tổng hợp
            lblKetQua.Text = $"Xin chào {txtHoten.Text},giới tính  {gioiTinh} , {tuoi} tuổi.\n" +
            $"Sở thích: {chuoiSoThich}";
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
