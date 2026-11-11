using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.DAL
{
    public class BaoCaoDAL : DatabaseAccess
    {
        public decimal TinhDoanhThuThang(int thang, int nam)
        {
            string sql = @"SELECT IFNULL(SUM(TongTien), 0) 
                           FROM HoaDon 
                           WHERE MONTH(NgayLap) = @Thang AND YEAR(NgayLap) = @Nam";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);

                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public List<TopSanPhamDTO> GetTop5SanPhamBanChay()
        {
            List<TopSanPhamDTO> list = new List<TopSanPhamDTO>();
            string sql = @"SELECT sp.MaSP, sp.TenSP, SUM(ct.SoLuong) AS TongDaBan
                           FROM ChiTietHoaDon ct
                           JOIN SanPham sp ON ct.MaSP = sp.MaSP
                           GROUP BY sp.MaSP, sp.TenSP
                           ORDER BY TongDaBan DESC
                           LIMIT 5";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new TopSanPhamDTO
                        {
                            MaSP = reader["MaSP"].ToString()!,
                            TenSP = reader["TenSP"].ToString()!,
                            TongDaBan = Convert.ToInt32(reader["TongDaBan"])
                        });
                    }
                }
            }
            return list;
        }
    }
}
