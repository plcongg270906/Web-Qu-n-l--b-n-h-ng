using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class DonBH
    {
        [Key]
        [StringLength(9)]
        public string MaDBH { get; set; }

        [Required]
        public DateTime NgayDat { get; set; }

        public DateTime? NgayGiao { get; set; }

        [Required]
        [StringLength(50)]
        public string DCGH { get; set; }

        [Required]
        [StringLength(5)]
        public string MaXP { get; set; }

        public byte MaNV { get; set; }

        public short MaKH { get; set; }

        //Khai báo các bảng tham chiếu liên quan khóa ngoại
        [ForeignKey("MaXP")]
        public virtual XaPhuong XaPhuong { get; set; }

        [ForeignKey("MaNV")]
        public virtual NhanVien NhanVien { get; set; }

        [ForeignKey("MaKH")]
        public virtual KhachHang KhachHang { get; set; }
    }
}