using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace QuanLyNhanSu.DAL
{
    public class ChamCongDAL : DatabaseAccess
    {
        public DataTable LayBangChamCongThang(string thangNam)
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();

                string sqlInit = @"INSERT INTO BangChamCong (MaNV, ThangNam, SoNgayCong, SoGioOT)
                                   SELECT nv.MaNV, @ThangNam, 22, 0 
                                   FROM NhanVien nv
                                   WHERE NOT EXISTS (
                                       SELECT 1 FROM BangChamCong bcc 
                                       WHERE bcc.MaNV = nv.MaNV AND bcc.ThangNam = @ThangNam
                                   )";

                MySqlCommand cmdInit = new MySqlCommand(sqlInit, conn);
                cmdInit.Parameters.AddWithValue("@ThangNam", thangNam);
                cmdInit.ExecuteNonQuery();
            }

            DataTable dt = new DataTable();
            string sqlSelect = @"SELECT bcc.MaCong, bcc.MaNV, nv.HoTen, pb.TenPB, bcc.ThangNam, bcc.SoNgayCong, bcc.SoGioOT
                                 FROM BangChamCong bcc
                                 JOIN NhanVien nv ON bcc.MaNV = nv.MaNV
                                 LEFT JOIN PhongBan pb ON nv.MaPB = pb.MaPB
                                 WHERE bcc.ThangNam = @ThangNam";

            using (MySqlConnection selectConn = GetConnection())
            {
                MySqlCommand selectCmd = new MySqlCommand(sqlSelect, selectConn);
                selectCmd.Parameters.AddWithValue("@ThangNam", thangNam);

                MySqlDataAdapter adapter = new MySqlDataAdapter(selectCmd);
                adapter.Fill(dt);
            }
            return dt;
        }

        public bool LuuBangChamCong(DataTable dt, string thangNam)
        {
            using (MySqlConnection conn = GetConnection())
            {
                string sql = "SELECT MaCong, MaNV, ThangNam, SoNgayCong, SoGioOT FROM BangChamCong WHERE ThangNam = @ThangNam";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ThangNam", thangNam);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                MySqlCommandBuilder cb = new MySqlCommandBuilder(da);

                conn.Open();

                if (dt.Columns.Contains("MaCong") && dt.PrimaryKey.Length == 0)
                {
                    dt.PrimaryKey = new DataColumn[] { dt.Columns["MaCong"]! };
                }

                da.Update(dt);
                return true;
            }
        }
    }
}
