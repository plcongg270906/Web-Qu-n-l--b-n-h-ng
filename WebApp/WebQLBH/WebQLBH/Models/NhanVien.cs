using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class NhanVien
    {
        [Key]
        public byte MaNV { get; set; }

        [Required]
        [StringLength(30)]
        public string HoNV { get; set; }

        [Required]
        [StringLength(20)]
        public string TenNV { get; set; }

        [Required]
        [StringLength(11)]
        public string DienThoai { get; set; }

        [Required]
        [StringLength(40)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(50)]
        public string TenDN { get; set; }

        public byte[] MatKhau { get; set; }

        [StringLength(250)]
        public string? AnhNV { get; set; }

        public byte MaPB { get; set; }

        //Khai báo các bảng tham chiếu liên quan khóa ngoại
        [ForeignKey("MaPB")]
        public virtual PhongBan PhongBan { get; set; }
    }
}