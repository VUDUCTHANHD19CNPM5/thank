using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNhanSu.BUS;
using QuanLyNhanSu.DTO;

namespace QuanLyNhanSu
{
    public partial class FormBaoCaoLuong : Form
    {
        private BangLuongBUS bangLuongBUS = new BangLuongBUS();
        private List<BangLuongDTO> currentListLuong = new List<BangLuongDTO>();

        public FormBaoCaoLuong()
        {
            InitializeComponent();
        }

        private void FormBaoCaoLuong_Load(object sender, EventArgs e)
        {
            dtpThangNam.Value = DateTime.Now;
            TinhLuong();
        }

        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            TinhLuong();
        }

        private void TinhLuong()
        {
            try
            {
                string thangNam = dtpThangNam.Value.ToString("MM/yyyy");
                currentListLuong = bangLuongBUS.TinhLuongDukien(thangNam);

                dgvBangLuong.DataSource = null;
                dgvBangLuong.DataSource = currentListLuong;

                decimal tongChiTra = 0;
                foreach (var item in currentListLuong)
                {
                    tongChiTra += item.ThucLinh;
                }

                lblTongQuyLuong.Text = $"Tổng quỹ lương dự kiến tháng {thangNam}: {tongChiTra:N0} VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tính lương: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChotLuong_Click(object sender, EventArgs e)
        {
            if (currentListLuong == null || currentListLuong.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu bảng lương để chốt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string thangNam = dtpThangNam.Value.ToString("MM/yyyy");
            string msg = $"Xác nhận CHỐT LƯƠNG tháng {thangNam} cho {currentListLuong.Count} nhân viên?\nThao tác này sử dụng MySqlTransaction để đảm bảo toàn vẹn dữ liệu.";

            DialogResult confirm = MessageBox.Show(msg, "Xác nhận chốt lương", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    if (bangLuongBUS.ChotLuongThang(thangNam, currentListLuong))
                    {
                        MessageBox.Show($"Đã chốt và lưu bảng lương tháng {thangNam} thành công (MySqlTransaction đã Commit)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi chốt lương", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
