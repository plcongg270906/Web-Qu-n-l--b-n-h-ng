namespace WebQLBH.Models
{
    public class DashboardViewModel
    {
        public int SoSanPham { get; set; }

        public int SoKhachHang { get; set; }

        public int SoDonBH { get; set; }

        public int SoNhanVien { get; set; }

        public int SoDonDaGiao { get; set; }

        public int SoDonChuaGiao { get; set; }

        public decimal TongGiaTriDonBan { get; set; }

        public List<DonBHGanDay> DonBHGanDays { get; set; }
            = new List<DonBHGanDay>();
    }

    public class DonBHGanDay
    {
        public string MaDBH { get; set; } = "";

        public DateTime NgayDat { get; set; }

        public DateTime? NgayGiao { get; set; }

        public string HoTenKH { get; set; } = "";

        public decimal TongTien { get; set; }
    }
}