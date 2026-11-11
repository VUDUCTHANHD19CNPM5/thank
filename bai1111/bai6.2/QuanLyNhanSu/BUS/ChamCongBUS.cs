using System;
using System.Data;
using QuanLyNhanSu.DAL;

namespace QuanLyNhanSu.BUS
{
    public class ChamCongBUS
    {
        private ChamCongDAL chamCongDAL = new ChamCongDAL();

        public DataTable LayBangChamCongThang(string thangNam)
        {
            if (string.IsNullOrWhiteSpace(thangNam))
                throw new Exception("Vui lòng chọn Tháng/Năm!");

            return chamCongDAL.LayBangChamCongThang(thangNam);
        }

        public bool LuuBangChamCong(DataTable dt, string thangNam)
        {
            if (dt == null)
                throw new Exception("Dữ liệu chấm công không hợp lệ!");

            foreach (DataRow row in dt.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                {
                    if (row["SoNgayCong"] != DBNull.Value)
                    {
                        double ngayCong = Convert.ToDouble(row["SoNgayCong"]);
                        if (ngayCong < 0 || ngayCong > 31)
                        {
                            throw new Exception($"Số ngày công của NV ID {row["MaNV"]} không hợp lệ (phải từ 0 đến 31)!");
                        }
                    }
                }
            }

            return chamCongDAL.LuuBangChamCong(dt, thangNam);
        }
    }
}
