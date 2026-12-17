namespace WebQLBH.Models
{
    //Một dòng trong giỏ hàng của khách (không lưu trong database)
    public class GioHangDong
    {
        public SanPham SanPham { get; set; } = null!;

        public int SoLuong { get; set; }

        public decimal ThanhTien
        {
            get { return SanPham.DonGia * SoLuong; }
        }
    }
}
