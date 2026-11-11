using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyNhanSu.DTO;

namespace QuanLyNhanSu.DAL
{
    public class PhongBanDAL : DatabaseAccess
    {
        public List<PhongBanDTO> LayDanhSachPhongBan()
        {
            List<PhongBanDTO> list = new List<PhongBanDTO>();
            string sql = "SELECT MaPB, TenPB, MoTa FROM PhongBan";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PhongBanDTO
                        {
                            MaPB = Convert.ToInt32(reader["MaPB"]),
                            TenPB = reader["TenPB"].ToString()!,
                            MoTa = reader["MoTa"]?.ToString() ?? ""
                        });
                    }
                }
            }
            return list;
        }
    }
}
