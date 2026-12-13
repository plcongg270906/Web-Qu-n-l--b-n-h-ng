using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [PrimaryKey("MaDBH", "MaSP")]
    public class CTBH
    {
        [Required]
        [StringLength(9)]
        public string MaDBH { get; set; }

        [Required]
        [StringLength(9)]
        public string MaSP { get; set; }

        [Range(1, 255)]
        public byte SLB { get; set; }

        [Column(TypeName = "money")]
        [Range(typeof(decimal), "0", "922337203685477.5807")]
        public decimal DGB { get; set; }

        //Khai báo các bảng tham chiếu liên quan khóa ngoại
        [ForeignKey("MaDBH")]
        public virtual DonBH DonBH { get; set; }

        [ForeignKey("MaSP")]
        public virtual SanPham SanPham { get; set; }
    }
}