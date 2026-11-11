using System.Collections.Generic;
using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.BUS
{
    public class NhanVienBUS
    {
        private NhanVienDAL nhanVienDAL = new NhanVienDAL();

        public List<NhanVienDTO> LayDanhSachNhanVien()
        {
            return nhanVienDAL.LayDanhSachNhanVien();
        }
    }
}
