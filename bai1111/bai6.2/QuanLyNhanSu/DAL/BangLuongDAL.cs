using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyNhanSu.DTO;

namespace QuanLyNhanSu.DAL
{
    public class BangLuongDAL : DatabaseAccess
    {
        public List<BangLuongDTO> TinhLuongDukien(string thangNam)
        {
            List<BangLuongDTO> list = new List<BangLuongDTO>();
            string sql = @"SELECT nv.MaNV, nv.HoTen, pb.TenPB, nv.LuongCoBan, nv.HeSoLuong, 
                                  IFNULL(bcc.SoNgayCong, 0) AS SoNgayCong, IFNULL(bcc.SoGioOT, 0) AS SoGioOT
                           FROM NhanVien nv
                           LEFT JOIN PhongBan pb ON nv.MaPB = pb.MaPB
                           INNER JOIN BangChamCong bcc ON nv.MaNV = bcc.MaNV AND bcc.ThangNam = @ThangNam";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ThangNam", thangNam);

                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        decimal luongCoBan = Convert.ToDecimal(reader["LuongCoBan"]);
                        double heSoLuong = Convert.ToDouble(reader["HeSoLuong"]);
                        double soNgayCong = Convert.ToDouble(reader["SoNgayCong"]);
                        double soGioOT = Convert.ToDouble(reader["SoGioOT"]);

                        decimal thucLinh = (decimal)((double)luongCoBan * heSoLuong / 22.0 * soNgayCong) + (decimal)(soGioOT * 50000.0);

                        list.Add(new BangLuongDTO
                        {
                            MaNV = Convert.ToInt32(reader["MaNV"]),
                            HoTen = reader["HoTen"].ToString()!,
                            TenPB = reader["TenPB"]?.ToString() ?? "Chưa phân bổ",
                            ThangNam = thangNam,
                            LuongCoBan = luongCoBan,
                            HeSoLuong = heSoLuong,
                            SoNgayCong = soNgayCong,
                            SoGioOT = soGioOT,
                            ThucLinh = Math.Round(thucLinh, 0)
                        });
                    }
                }
            }
            return list;
        }

        public bool ChotLuongThang(string thangNam, List<BangLuongDTO> dsBangLuong)
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();

                try
                {
                    foreach (var item in dsBangLuong)
                    {
                        string sqlUpsert = @"INSERT INTO BangLuong (MaNV, ThangNam, ThucLinh) 
                                             VALUES (@MaNV, @ThangNam, @ThucLinh)
                                             ON DUPLICATE KEY UPDATE ThucLinh = @ThucLinh";

                        MySqlCommand cmd = new MySqlCommand(sqlUpsert, conn, trans);
                        cmd.Parameters.AddWithValue("@MaNV", item.MaNV);
                        cmd.Parameters.AddWithValue("@ThangNam", thangNam);
                        cmd.Parameters.AddWithValue("@ThucLinh", item.ThucLinh);

                        cmd.ExecuteNonQuery();
                    }

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception("Lỗi trong quá trình chốt lương (Rollback): " + ex.Message);
                }
            }
        }
    }
}
