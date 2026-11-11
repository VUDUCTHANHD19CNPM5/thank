using System;
using System.Collections.Generic;
using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.BUS
{
    public class BanHangBUS
    {
        private BanHangDAL banHangDAL = new BanHangDAL();

        public bool ThanhToan(HoaDonDTO hd, List<ChiTietHoaDonDTO> dsChiTiet)
        {
            if (dsChiTiet == null || dsChiTiet.Count == 0)
            {
                throw new Exception("Giỏ hàng đang trống!");
            }

            if (hd.TongTien <= 0)
            {
                throw new Exception("Tổng tiền hóa đơn không hợp lệ!");
            }

            return banHangDAL.ThucHienThanhToan(hd, dsChiTiet);
        }
    }
}
