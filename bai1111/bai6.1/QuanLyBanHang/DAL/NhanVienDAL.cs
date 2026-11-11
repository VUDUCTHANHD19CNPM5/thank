using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.DAL
{
    public class NhanVienDAL : DatabaseAccess
    {
        public List<NhanVienDTO> LayDanhSachNhanVien()
        {
            List<NhanVienDTO> list = new List<NhanVienDTO>();
            string sql = "SELECT MaNV, TenNV, SoDienThoai, ChucVu FROM NhanVien";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new NhanVienDTO
                        {
                            MaNV = Convert.ToInt32(reader["MaNV"]),
                            TenNV = reader["TenNV"].ToString()!,
                            SoDienThoai = reader["SoDienThoai"]?.ToString() ?? "",
                            ChucVu = reader["ChucVu"]?.ToString() ?? ""
                        });
                    }
                }
            }
            return list;
        }
    }
}
