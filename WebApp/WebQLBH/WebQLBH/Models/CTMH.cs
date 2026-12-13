using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [PrimaryKey("MaDMH", "MaSP")]
    public class CTMH
    {
        [Required]
        [StringLength(7)]
        public string MaDMH { get; set; }

        [Required]
        [StringLength(9)]
        public string MaSP { get; set; }

        [Range(1, 32767, ErrorMessage = "Số lượng mua phải từ 1 đến 32767.")]
        public short SLM { get; set; }

        [Column(TypeName = "money")]
        [Range(typeof(decimal), "0", "922337203685477.5807", ErrorMessage = "Đơn giá mua phải lớn hơn hoặc bằng 0.")]
        public decimal DGM { get; set; }

        //Khai báo các bảng tham chiếu liên quan khóa ngoại
        [ForeignKey("MaDMH")]
        public virtual DonMH DonMH { get; set; }

        [ForeignKey("MaSP")]
        public virtual SanPham SanPham { get; set; }
    }
}