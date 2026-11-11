using System.Collections.Generic;
using QuanLyNhanSu.DAL;
using QuanLyNhanSu.DTO;

namespace QuanLyNhanSu.BUS
{
    public class PhongBanBUS
    {
        private PhongBanDAL phongBanDAL = new PhongBanDAL();

        public List<PhongBanDTO> LayDanhSachPhongBan()
        {
            return phongBanDAL.LayDanhSachPhongBan();
        }
    }
}
