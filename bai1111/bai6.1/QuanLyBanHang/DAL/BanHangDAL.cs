using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyBanHang.DTO;

namespace QuanLyBanHang.DAL
{
    public class BanHangDAL : DatabaseAccess
    {
        public bool ThucHienThanhToan(HoaDonDTO hd, List<ChiTietHoaDonDTO> dsChiTiet)
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();

                try
                {
                    string sqlInsertHD = @"INSERT INTO HoaDon (NgayLap, MaNV, MaKH, TongTien) 
                                           VALUES (@NgayLap, @MaNV, @MaKH, @TongTien);
                                           SELECT LAST_INSERT_ID();";

                    MySqlCommand cmdHD = new MySqlCommand(sqlInsertHD, conn, trans);
                    cmdHD.Parameters.AddWithValue("@NgayLap", hd.NgayLap);
                    cmdHD.Parameters.AddWithValue("@MaNV", hd.MaNV);
                    cmdHD.Parameters.AddWithValue("@MaKH", (object?)hd.MaKH ?? DBNull.Value);
                    cmdHD.Parameters.AddWithValue("@TongTien", hd.TongTien);

                    int newMaHD = Convert.ToInt32(cmdHD.ExecuteScalar());

                    foreach (var item in dsChiTiet)
                    {
                        string sqlUpdateTon = @"UPDATE SanPham 
                                                SET SoLuongTon = SoLuongTon - @SoLuong 
                                                WHERE MaSP = @MaSP AND SoLuongTon >= @SoLuong";

                        MySqlCommand cmdTon = new MySqlCommand(sqlUpdateTon, conn, trans);
                        cmdTon.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                        cmdTon.Parameters.AddWithValue("@MaSP", item.MaSP);

                        int rowsAffected = cmdTon.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new Exception($"Sản phẩm '{item.MaSP}' không đủ tồn kho!");
                        }

                        string sqlInsertCT = @"INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) 
                                               VALUES (@MaHD, @MaSP, @SoLuong, @DonGia)";

                        MySqlCommand cmdCT = new MySqlCommand(sqlInsertCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaHD", newMaHD);
                        cmdCT.Parameters.AddWithValue("@MaSP", item.MaSP);
                        cmdCT.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                        cmdCT.Parameters.AddWithValue("@DonGia", item.DonGia);
                        cmdCT.ExecuteNonQuery();
                    }

                    if (hd.MaKH.HasValue && hd.MaKH.Value > 0)
                    {
                        int diemCong = (int)(hd.TongTien / 100000);
                        if (diemCong > 0)
                        {
                            string sqlUpdateDiem = @"UPDATE KhachHang 
                                                     SET DiemTichLuy = DiemTichLuy + @Diem 
                                                     WHERE MaKH = @MaKH";

                            MySqlCommand cmdDiem = new MySqlCommand(sqlUpdateDiem, conn, trans);
                            cmdDiem.Parameters.AddWithValue("@Diem", diemCong);
                            cmdDiem.Parameters.AddWithValue("@MaKH", hd.MaKH.Value);
                            cmdDiem.ExecuteNonQuery();
                        }
                    }

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception("Thanh toán thất bại: " + ex.Message);
                }
            }
        }
    }
}
