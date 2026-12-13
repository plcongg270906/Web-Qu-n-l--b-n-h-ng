using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class NhomSP
    {
        [Key]
        public byte MaNSP { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên nhóm sản phẩm.")]
        [StringLength(45,
            ErrorMessage = "Tên nhóm sản phẩm không được vượt quá 45 ký tự.")]
        [Column(TypeName = "nvarchar(45)")]
        public string TenNSP { get; set; } = null!;
    }
}