using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class DonMH
    {
        [Key]
        [StringLength(7)]
        public string MaDMH { get; set; }

        [Required]
        public DateTime NgayDat { get; set; }

        public DateTime? NgayGiao { get; set; }

        public byte MaNV { get; set; }

        public short MaNCC { get; set; }

        //Khai báo các bảng tham chiếu liên quan khóa ngoại
        [ForeignKey("MaNV")]
        public virtual NhanVien NhanVien { get; set; }

        [ForeignKey("MaNCC")]
        public virtual NhaCC NhaCC { get; set; }
    }
}