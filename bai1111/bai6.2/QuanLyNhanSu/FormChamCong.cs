using System;
using System.Data;
using System.Windows.Forms;
using QuanLyNhanSu.BUS;

namespace QuanLyNhanSu
{
    public partial class FormChamCong : Form
    {
        private ChamCongBUS chamCongBUS = new ChamCongBUS();
        private DataTable? dtChamCong;

        public FormChamCong()
        {
            InitializeComponent();
        }

        private void FormChamCong_Load(object sender, EventArgs e)
        {
            dtpThangNam.Value = DateTime.Now;
            LoadBangChamCong();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadBangChamCong();
        }

        private void LoadBangChamCong()
        {
            try
            {
                string thangNam = dtpThangNam.Value.ToString("MM/yyyy");
                dtChamCong = chamCongBUS.LayBangChamCongThang(thangNam);

                dgvChamCong.ReadOnly = false;
                dgvChamCong.DataSource = dtChamCong;

                if (dgvChamCong.Columns["MaCong"] != null) dgvChamCong.Columns["MaCong"].ReadOnly = true;
                if (dgvChamCong.Columns["MaNV"] != null) dgvChamCong.Columns["MaNV"].ReadOnly = true;
                if (dgvChamCong.Columns["HoTen"] != null) dgvChamCong.Columns["HoTen"].ReadOnly = true;
                if (dgvChamCong.Columns["TenPB"] != null) dgvChamCong.Columns["TenPB"].ReadOnly = true;
                if (dgvChamCong.Columns["ThangNam"] != null) dgvChamCong.Columns["ThangNam"].ReadOnly = true;

                if (dgvChamCong.Columns["SoNgayCong"] != null) dgvChamCong.Columns["SoNgayCong"].ReadOnly = false;
                if (dgvChamCong.Columns["SoGioOT"] != null) dgvChamCong.Columns["SoGioOT"].ReadOnly = false;

                lblTrangThai.Text = $"Đã tải {dtChamCong.Rows.Count} bản ghi chấm công tháng {thangNam}. Có thể click trực tiếp để sửa!";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu chấm công: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuuChamCong_Click(object sender, EventArgs e)
        {
            if (dtChamCong == null) return;

            try
            {
                string thangNam = dtpThangNam.Value.ToString("MM/yyyy");
                
                if (chamCongBUS.LuuBangChamCong(dtChamCong, thangNam))
                {
                    MessageBox.Show($"Đồng bộ bảng chấm công tháng {thangNam} về MySQL thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBangChamCong();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu chấm công: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
