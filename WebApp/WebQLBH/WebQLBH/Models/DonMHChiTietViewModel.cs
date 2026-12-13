using System.Linq;

namespace WebQLBH.Models
{
    public class DonMHChiTietViewModel
    {
        public DonMH DonMH { get; set; } = null!;

        public List<CTMH> ChiTietDonMH { get; set; }
            = new List<CTMH>();

        //Tinh tong tien don mua hang
        public decimal TongTien
        {
            get
            {
                return ChiTietDonMH.Sum(
                    ct => ct.SLM * ct.DGM);
            }
        }
    }
}