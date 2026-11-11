using System.Collections.Generic;
using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.BUS
{
    public class SanPhamBUS
    {
        private SanPhamDAL sanPhamDAL = new SanPhamDAL();

        public List<SanPhamDTO> TimKiemSanPham(string keyword)
        {
            return sanPhamDAL.TimKiemSanPham(keyword);
        }
    }
}
