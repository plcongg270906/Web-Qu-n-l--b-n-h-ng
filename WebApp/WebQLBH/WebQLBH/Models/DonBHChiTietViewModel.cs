using System.Linq;

namespace WebQLBH.Models
{
    public class DonBHChiTietViewModel
    {
        public DonBH DonBH { get; set; } = null!;

        public List<CTBH> ChiTietDonBH { get; set; }
            = new List<CTBH>();

        //Tinh tong tien don ban hang
        public decimal TongTien
        {
            get
            {
                return ChiTietDonBH.Sum(
                    ct => ct.SLB * ct.DGB);
            }
        }
    }
}
