using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.DAL
{
    public class KhachHangDAL : DatabaseAccess
    {
        public List<KhachHangDTO> LayDanhSachKhachHang()
        {
            List<KhachHangDTO> list = new List<KhachHangDTO>();
            string sql = "SELECT MaKH, TenKH, DienThoai, DiemTichLuy FROM KhachHang";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new KhachHangDTO
                        {
                            MaKH = Convert.ToInt32(reader["MaKH"]),
                            TenKH = reader["TenKH"].ToString()!,
                            DienThoai = reader["DienThoai"]?.ToString() ?? "",
                            DiemTichLuy = Convert.ToInt32(reader["DiemTichLuy"])
                        });
                    }
                }
            }
            return list;
        }
    }
}
