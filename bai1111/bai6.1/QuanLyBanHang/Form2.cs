using System;
using System.Windows.Forms;
using QuanLyBanHang.BUS;

namespace QuanLyBanHang
{
    public partial class Form2 : Form
    {
        private BaoCaoBUS baoCaoBUS = new BaoCaoBUS();

        public Form2()
        {
            InitializeComponent();
        }

        private void btnXemDoanhThu_Click(object sender, EventArgs e)
        {
            try
            {
                int thang = dtpThangNam.Value.Month;
                int nam = dtpThangNam.Value.Year;

                decimal doanhThu = baoCaoBUS.LayDoanhThuThang(thang, nam);
                lblDoanhThu.Text = $"Tổng doanh thu tháng {thang}/{nam}: {doanhThu:N0} VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tính doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTopBanChay_Click(object sender, EventArgs e)
        {
            try
            {
                var listTop = baoCaoBUS.LayTop5BanChay();
                dgvTopSanPham.DataSource = listTop;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
