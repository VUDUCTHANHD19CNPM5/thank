using System;
using System.Collections.Generic;
using QuanLyNhanSu.DAL;
using QuanLyNhanSu.DTO;

namespace QuanLyNhanSu.BUS
{
    public class BangLuongBUS
    {
        private BangLuongDAL bangLuongDAL = new BangLuongDAL();

        public List<BangLuongDTO> TinhLuongDukien(string thangNam)
        {
            if (string.IsNullOrWhiteSpace(thangNam))
                throw new Exception("Tháng/Năm không hợp lệ!");

            return bangLuongDAL.TinhLuongDukien(thangNam);
        }

        public bool ChotLuongThang(string thangNam, List<BangLuongDTO> dsBangLuong)
        {
            if (dsBangLuong == null || dsBangLuong.Count == 0)
                throw new Exception("Chưa có dữ liệu chấm công / bảng lương để chốt!");

            return bangLuongDAL.ChotLuongThang(thangNam, dsBangLuong);
        }
    }
}
