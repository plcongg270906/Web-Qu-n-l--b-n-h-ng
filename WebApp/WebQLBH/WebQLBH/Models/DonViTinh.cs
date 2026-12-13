using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class DonViTinh
    {
        [Key]
        public byte MaDVT { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đơn vị tính.")]
        [StringLength(20,
            ErrorMessage = "Tên đơn vị tính không được vượt quá 20 ký tự.")]
        [Column(TypeName = "nvarchar(20)")]
        [Display(Name = "Đơn vị tính")]
        public string TenDVT { get; set; } = null!;
    }
}