using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyNhanSu.DTO;

namespace QuanLyNhanSu.DAL
{
    public class NhanVienDAL : DatabaseAccess
    {
        public List<NhanVienDTO> LayDanhSachNhanVien(string keyword = "", int? maPB = null)
        {
            List<NhanVienDTO> list = new List<NhanVienDTO>();
            string sql = @"SELECT nv.MaNV, nv.HoTen, nv.NgaySinh, nv.CCCD, nv.MaPB, pb.TenPB, nv.LuongCoBan, nv.HeSoLuong
                           FROM NhanVien nv
                           LEFT JOIN PhongBan pb ON nv.MaPB = pb.MaPB
                           WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND (nv.HoTen LIKE @Keyword OR nv.CCCD LIKE @Keyword)";
            }
            if (maPB.HasValue && maPB.Value > 0)
            {
                sql += " AND nv.MaPB = @MaPB";
            }

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(keyword))
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                if (maPB.HasValue && maPB.Value > 0)
                    cmd.Parameters.AddWithValue("@MaPB", maPB.Value);

                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new NhanVienDTO
                        {
                            MaNV = Convert.ToInt32(reader["MaNV"]),
                            HoTen = reader["HoTen"].ToString()!,
                            NgaySinh = reader["NgaySinh"] != DBNull.Value ? Convert.ToDateTime(reader["NgaySinh"]) : null,
                            CCCD = reader["CCCD"].ToString()!,
                            MaPB = reader["MaPB"] != DBNull.Value ? Convert.ToInt32(reader["MaPB"]) : null,
                            TenPB = reader["TenPB"]?.ToString() ?? "Chưa phân bổ",
                            LuongCoBan = Convert.ToDecimal(reader["LuongCoBan"]),
                            HeSoLuong = Convert.ToDouble(reader["HeSoLuong"])
                        });
                    }
                }
            }
            return list;
        }

        public bool ThemNhanVien(NhanVienDTO nv)
        {
            string sql = @"INSERT INTO NhanVien (HoTen, NgaySinh, CCCD, MaPB, LuongCoBan, HeSoLuong)
                           VALUES (@HoTen, @NgaySinh, @CCCD, @MaPB, @LuongCoBan, @HeSoLuong)";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                cmd.Parameters.AddWithValue("@NgaySinh", (object?)nv.NgaySinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CCCD", nv.CCCD);
                cmd.Parameters.AddWithValue("@MaPB", (object?)nv.MaPB ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LuongCoBan", nv.LuongCoBan);
                cmd.Parameters.AddWithValue("@HeSoLuong", nv.HeSoLuong);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaNhanVien(NhanVienDTO nv)
        {
            string sql = @"UPDATE NhanVien 
                           SET HoTen = @HoTen, NgaySinh = @NgaySinh, CCCD = @CCCD, MaPB = @MaPB, LuongCoBan = @LuongCoBan, HeSoLuong = @HeSoLuong
                           WHERE MaNV = @MaNV";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
                cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                cmd.Parameters.AddWithValue("@NgaySinh", (object?)nv.NgaySinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CCCD", nv.CCCD);
                cmd.Parameters.AddWithValue("@MaPB", (object?)nv.MaPB ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LuongCoBan", nv.LuongCoBan);
                cmd.Parameters.AddWithValue("@HeSoLuong", nv.HeSoLuong);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaNhanVien(int maNV)
        {
            string sql = "DELETE FROM NhanVien WHERE MaNV = @MaNV";

            using (MySqlConnection conn = GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
