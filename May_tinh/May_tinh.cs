using System;
using System.Globalization;
using System.Windows.Forms;

namespace May_tinh
{
    public partial class May_tinh : Form
    {
        public May_tinh()
        {
            InitializeComponent();
        }



        private bool LayHaiSo(out double so1, out double so2)
        {
            so1 = 0;
            so2 = 0;

            string text1 = txtSo1.Text.Trim().Replace(',', '.');
            string text2 = txtSo2.Text.Trim().Replace(',', '.');

            bool ok1 = double.TryParse(text1, NumberStyles.Float, CultureInfo.InvariantCulture, out so1);
            bool ok2 = double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out so2);

            if (!ok1 || !ok2)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ cho cả 2 ô!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void HienThiKetQua(double so1, string phepToan, double so2, double ketQua)
        {
            lblKetQua.Text = $"Kết quả: {ketQua} {DateTime.Now}";
            lstLichSu.Items.Add($"{so1} {phepToan} {so2} = {ketQua}{DateTime.Now}");
        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            if (LayHaiSo(out double so1, out double so2))
            {
                HienThiKetQua(so1, "+", so2, so1 + so2);
            }
        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            if (LayHaiSo(out double so1, out double so2))
            {
                HienThiKetQua(so1, "-", so2, so1 - so2);
            }
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            if (LayHaiSo(out double so1, out double so2))
            {
                HienThiKetQua(so1, "*", so2, so1 * so2);
            }
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            if (LayHaiSo(out double so1, out double so2))
            {
                if (so2 == 0)
                {
                    MessageBox.Show("Không thể chia cho 0!", "Lỗi phép chia",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                HienThiKetQua(so1, "÷", so2, so1 / so2);
            }
        }

        private void btnXoaLichSu_Click(object sender, EventArgs e)
        {
            lstLichSu.Items.Clear();
            lblKetQua.Text = "Kết quả:";
        }

        private void lstLichSu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstLichSu.SelectedItem != null)
            {
                lblKetQua.Text = $"Kết quả: {lstLichSu.SelectedItem}{DateTime.Now}";
            }
        }
    }
}