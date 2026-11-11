using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuanLyBanHang.BUS;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang
{
    public partial class Form1 : Form
    {
        private BanHangBUS banHangBUS = new BanHangBUS();
        private SanPhamBUS sanPhamBUS = new SanPhamBUS();
        private KhachHangBUS khachHangBUS = new KhachHangBUS();
        private NhanVienBUS nhanVienBUS = new NhanVienBUS();

        private List<ChiTietHoaDonDTO> gioHang = new List<ChiTietHoaDonDTO>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDanhSachSanPham("");
                LoadComboBoxKhachHang();
                LoadComboBoxThuNgan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối MySQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachSanPham(string keyword)
        {
            dgvSanPham.DataSource = sanPhamBUS.TimKiemSanPham(keyword);
        }

        private void LoadComboBoxKhachHang()
        {
            var dsKhachHang = khachHangBUS.LayDanhSachKhachHang();
            cboKhachHang.DataSource = dsKhachHang;
            cboKhachHang.DisplayMember = "TenKH";
            cboKhachHang.ValueMember = "MaKH";
            cboKhachHang.SelectedIndex = -1;
        }

        private void LoadComboBoxThuNgan()
        {
            var dsThuNgan = nhanVienBUS.LayDanhSachNhanVien();
            cboThuNgan.DataSource = dsThuNgan;
            cboThuNgan.DisplayMember = "TenNV";
            cboThuNgan.ValueMember = "MaNV";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LoadDanhSachSanPham(txtTimKiem.Text.Trim());
        }

        private void btnThemGioHang_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn 1 sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSP = dgvSanPham.CurrentRow.Cells["MaSP"].Value.ToString()!;
            decimal donGia = Convert.ToDecimal(dgvSanPham.CurrentRow.Cells["GiaBan"].Value);
            int soLuongTon = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["SoLuongTon"].Value);
            int soLuongMua = (int)nudSoLuong.Value;

            var itemTrongGio = gioHang.FirstOrDefault(x => x.MaSP == maSP);
            int tongSoLuong = (itemTrongGio != null ? itemTrongGio.SoLuong : 0) + soLuongMua;

            if (tongSoLuong > soLuongTon)
            {
                MessageBox.Show($"Số lượng tồn kho không đủ! (Kho còn: {soLuongTon})", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (itemTrongGio != null)
            {
                itemTrongGio.SoLuong += soLuongMua;
            }
            else
            {
                gioHang.Add(new ChiTietHoaDonDTO
                {
                    MaSP = maSP,
                    SoLuong = soLuongMua,
                    DonGia = donGia
                });
            }

            CapNhatGioHangUI();
            nudSoLuong.Value = 1;
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSPXoa = dgvGioHang.CurrentRow.Cells["MaSP"].Value.ToString()!;
            var itemXoa = gioHang.FirstOrDefault(x => x.MaSP == maSPXoa);

            if (itemXoa != null)
            {
                gioHang.Remove(itemXoa);
                CapNhatGioHangUI();
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboThuNgan.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Nhân viên thu ngân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Xác nhận thanh toán hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                HoaDonDTO hd = new HoaDonDTO
                {
                    NgayLap = DateTime.Now,
                    MaNV = Convert.ToInt32(cboThuNgan.SelectedValue),
                    MaKH = cboKhachHang.SelectedValue != null ? (int?)cboKhachHang.SelectedValue : null,
                    TongTien = gioHang.Sum(x => x.ThanhTien)
                };

                if (banHangBUS.ThanhToan(hd, gioHang))
                {
                    MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    gioHang.Clear();
                    CapNhatGioHangUI();
                    LoadDanhSachSanPham(txtTimKiem.Text.Trim());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi giao dịch", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMoBaoCao_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.ShowDialog();
        }

        private void CapNhatGioHangUI()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = gioHang;
            lblTongTien.Text = "Tổng tiền: " + gioHang.Sum(x => x.ThanhTien).ToString("N0") + " VNĐ";
        }
    }
}
