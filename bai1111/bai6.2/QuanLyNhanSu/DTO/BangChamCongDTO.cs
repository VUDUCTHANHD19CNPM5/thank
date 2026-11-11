namespace QuanLyNhanSu.DTO
{
    public class BangChamCongDTO
    {
        public int MaCong { get; set; }
        public int MaNV { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string TenPB { get; set; } = string.Empty;
        public string ThangNam { get; set; } = string.Empty;
        public double SoNgayCong { get; set; }
        public double SoGioOT { get; set; }
    }
}
