using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNhanSu.BUS;
using QuanLyNhanSu.DTO;

namespace QuanLyNhanSu
{
    public partial class FormMain : Form
    {
        private NhanVienBUS nhanVienBUS = new NhanVienBUS();
        private PhongBanBUS phongBanBUS = new PhongBanBUS();
        private int selectedMaNV = -1;

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            try
            {
                LoadPhongBanCombobox();
                LoadDanhSachNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối MySQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPhongBanCombobox()
        {
            var listPB = phongBanBUS.LayDanhSachPhongBan();

            cboPhongBan.DataSource = new List<PhongBanDTO>(listPB);
            cboPhongBan.DisplayMember = "TenPB";
            cboPhongBan.ValueMember = "MaPB";
            cboPhongBan.SelectedIndex = -1;

            var listTimKiemPB = new List<PhongBanDTO>
            {
                new PhongBanDTO { MaPB = 0, TenPB = "-- Tất cả phòng ban --" }
            };
            listTimKiemPB.AddRange(listPB);

            cboTimKiemPB.DataSource = listTimKiemPB;
            cboTimKiemPB.DisplayMember = "TenPB";
            cboTimKiemPB.ValueMember = "MaPB";
            cboTimKiemPB.SelectedIndex = 0;
        }

        private void LoadDanhSachNhanVien()
        {
            string keyword = txtTimKiem.Text.Trim();
            int? maPB = cboTimKiemPB.SelectedValue != null && Convert.ToInt32(cboTimKiemPB.SelectedValue) > 0
                ? Convert.ToInt32(cboTimKiemPB.SelectedValue)
                : null;

            dgvNhanVien.DataSource = nhanVienBUS.LayDanhSachNhanVien(keyword, maPB);
            ResetForm();
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvNhanVien.CurrentRow != null)
            {
                DataGridViewRow row = dgvNhanVien.CurrentRow;
                selectedMaNV = Convert.ToInt32(row.Cells["MaNV"].Value);
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
                txtCCCD.Text = row.Cells["CCCD"].Value?.ToString();

                if (row.Cells["NgaySinh"].Value != null && row.Cells["NgaySinh"].Value != DBNull.Value)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

                if (row.Cells["MaPB"].Value != null && row.Cells["MaPB"].Value != DBNull.Value)
                    cboPhongBan.SelectedValue = Convert.ToInt32(row.Cells["MaPB"].Value);
                else
                    cboPhongBan.SelectedIndex = -1;

                txtLuongCoBan.Text = Convert.ToDecimal(row.Cells["LuongCoBan"].Value).ToString("G0");
                txtHeSoLuong.Text = row.Cells["HeSoLuong"].Value?.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                NhanVienDTO nv = new NhanVienDTO
                {
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value,
                    CCCD = txtCCCD.Text.Trim(),
                    MaPB = cboPhongBan.SelectedValue != null ? Convert.ToInt32(cboPhongBan.SelectedValue) : null,
                    LuongCoBan = decimal.Parse(txtLuongCoBan.Text.Trim()),
                    HeSoLuong = double.Parse(txtHeSoLuong.Text.Trim())
                };

                if (nhanVienBUS.ThemNhanVien(nv))
                {
                    MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachNhanVien();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedMaNV <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                NhanVienDTO nv = new NhanVienDTO
                {
                    MaNV = selectedMaNV,
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value,
                    CCCD = txtCCCD.Text.Trim(),
                    MaPB = cboPhongBan.SelectedValue != null ? Convert.ToInt32(cboPhongBan.SelectedValue) : null,
                    LuongCoBan = decimal.Parse(txtLuongCoBan.Text.Trim()),
                    HeSoLuong = double.Parse(txtHeSoLuong.Text.Trim())
                };

                if (nhanVienBUS.SuaNhanVien(nv))
                {
                    MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachNhanVien();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedMaNV <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (nhanVienBUS.XoaNhanVien(selectedMaNV))
                    {
                        MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachNhanVien();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSachNhanVien();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnMoChamCong_Click(object sender, EventArgs e)
        {
            FormChamCong frm = new FormChamCong();
            frm.ShowDialog();
        }

        private void btnMoBaoCaoLuong_Click(object sender, EventArgs e)
        {
            FormBaoCaoLuong frm = new FormBaoCaoLuong();
            frm.ShowDialog();
        }

        private void ResetForm()
        {
            selectedMaNV = -1;
            txtHoTen.Clear();
            txtCCCD.Clear();
            txtLuongCoBan.Text = "10000000";
            txtHeSoLuong.Text = "1.0";
            dtpNgaySinh.Value = DateTime.Now.AddYears(-25);
            cboPhongBan.SelectedIndex = -1;
        }
    }
}
