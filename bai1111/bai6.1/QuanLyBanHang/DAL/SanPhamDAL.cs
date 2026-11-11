using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.DAL
{
    public class SanPhamDAL : DatabaseAccess
    {
        public List<SanPhamDTO> TimKiemSanPham(string keyword)
        {
            List<SanPhamDTO> list = new List<SanPhamDTO>();
            string sql = @"SELECT MaSP, TenSP, GiaBan, SoLuongTon 
                           FROM SanPham 
                           WHERE MaSP LIKE @Keyword OR TenSP LIKE @Keyword";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SanPhamDTO
                        {
                            MaSP = reader["MaSP"].ToString()!,
                            TenSP = reader["TenSP"].ToString()!,
                            GiaBan = Convert.ToDecimal(reader["GiaBan"]),
                            SoLuongTon = Convert.ToInt32(reader["SoLuongTon"])
                        });
                    }
                }
            }
            return list;
        }
    }
}
