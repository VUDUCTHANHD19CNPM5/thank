using System.Collections.Generic;
using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.BUS
{
    public class BaoCaoBUS
    {
        private BaoCaoDAL baoCaoDAL = new BaoCaoDAL();

        public decimal LayDoanhThuThang(int thang, int nam)
        {
            return baoCaoDAL.TinhDoanhThuThang(thang, nam);
        }

        public List<TopSanPhamDTO> LayTop5BanChay()
        {
            return baoCaoDAL.GetTop5SanPhamBanChay();
        }
    }
}
