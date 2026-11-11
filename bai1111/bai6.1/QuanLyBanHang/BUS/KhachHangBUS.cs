using System.Collections.Generic;
using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.BUS
{
    public class KhachHangBUS
    {
        private KhachHangDAL khachHangDAL = new KhachHangDAL();

        public List<KhachHangDTO> LayDanhSachKhachHang()
        {
            return khachHangDAL.LayDanhSachKhachHang();
        }
    }
}
