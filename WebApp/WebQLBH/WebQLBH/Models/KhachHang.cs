using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class KhachHang
    {
        [Key]
        public short MaKH { get; set; }

        [Required]
        [StringLength(30)]
        public string HoKH { get; set; }

        [Required]
        [StringLength(20)]
        public string TenKH { get; set; }

        [StringLength(11)]
        public string? DienThoai { get; set; }

        [StringLength(40)]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [StringLength(50)]
        public string DiaChi { get; set; }

        [Required]
        [StringLength(5)]
        public string MaXP { get; set; }

        [Required]
        [StringLength(50)]
        public string TenDN { get; set; }

        public byte[] MatKhau { get; set; }

        //Khai báo các bảng tham chiếu liên quan khóa ngoại
        [ForeignKey("MaXP")]
        public virtual XaPhuong XaPhuong { get; set; }
    }
}