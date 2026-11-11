using System;
using System.Collections.Generic;
using QuanLyNhanSu.DAL;
using QuanLyNhanSu.DTO;

namespace QuanLyNhanSu.BUS
{
    public class NhanVienBUS
    {
        private NhanVienDAL nhanVienDAL = new NhanVienDAL();

        public List<NhanVienDTO> LayDanhSachNhanVien(string keyword = "", int? maPB = null)
        {
            return nhanVienDAL.LayDanhSachNhanVien(keyword, maPB);
        }

        public bool ThemNhanVien(NhanVienDTO nv)
        {
            if (string.IsNullOrWhiteSpace(nv.HoTen))
                throw new Exception("Họ tên không được để trống!");

            if (string.IsNullOrWhiteSpace(nv.CCCD))
                throw new Exception("Mã CCCD không được để trống!");

            if (nv.LuongCoBan <= 0)
                throw new Exception("Lương cơ bản phải lớn hơn 0!");

            if (nv.HeSoLuong <= 0)
                throw new Exception("Hệ số lương phải lớn hơn 0!");

            return nhanVienDAL.ThemNhanVien(nv);
        }

        public bool SuaNhanVien(NhanVienDTO nv)
        {
            if (nv.MaNV <= 0)
                throw new Exception("Vui lòng chọn nhân viên cần sửa!");

            if (string.IsNullOrWhiteSpace(nv.HoTen))
                throw new Exception("Họ tên không được để trống!");

            if (nv.LuongCoBan <= 0)
                throw new Exception("Lương cơ bản phải lớn hơn 0!");

            return nhanVienDAL.SuaNhanVien(nv);
        }

        public bool XoaNhanVien(int maNV)
        {
            if (maNV <= 0)
                throw new Exception("Vui lòng chọn nhân viên cần xóa!");

            return nhanVienDAL.XoaNhanVien(maNV);
        }
    }
}
