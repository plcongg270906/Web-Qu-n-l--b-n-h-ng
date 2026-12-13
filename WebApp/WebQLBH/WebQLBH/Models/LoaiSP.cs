using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class LoaiSP
    {
        [Key]
        public short MaLSP { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên loại sản phẩm.")]
        [StringLength(50,
            ErrorMessage = "Tên loại sản phẩm không được vượt quá 50 ký tự.")]
        [Column(TypeName = "nvarchar(50)")]
        [Display(Name = "Tên loại sản phẩm")]
        public string TenLSP { get; set; } = null!;

        public byte MaNSP { get; set; }

        //Khai báo bảng tham chiếu liên quan khóa ngoại
        [ForeignKey("MaNSP")]
        public virtual NhomSP NhomSP { get; set; } = null!;
    }
}