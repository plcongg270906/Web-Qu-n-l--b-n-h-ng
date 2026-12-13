
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class SanPham
    {
        [Key]
        [Display(Name = "Mã sản phẩm")]
        [Required(ErrorMessage = "Vui lòng nhập mã sản phẩm.")]
        [StringLength(9,
            ErrorMessage = "Mã sản phẩm không được vượt quá 9 ký tự.")]
        [Column(TypeName = "char(9)")]
        public string MaSP { get; set; } = null!;

        [Display(Name = "Tên sản phẩm")]
        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        [StringLength(50,
            ErrorMessage = "Tên sản phẩm không được vượt quá 50 ký tự.")]
        [Column(TypeName = "nvarchar(50)")]
        public string TenSP { get; set; } = null!;

        [Display(Name = "Đơn giá")]
        [Column(TypeName = "money")]
        [Range(typeof(decimal),
            "-922337203685477.5808",
            "922337203685477.5807",
            ErrorMessage = "Đơn giá vượt quá phạm vi cho phép của kiểu money.")]
        public decimal DonGia { get; set; }

        [Display(Name = "Ảnh sản phẩm")]
        [StringLength(100,
            ErrorMessage = "Đường dẫn ảnh không được vượt quá 100 ký tự.")]
        [Column(TypeName = "nvarchar(100)")]
        public string? AnhSP { get; set; }

        [Display(Name = "Mô tả chi tiết")]
        [Column(TypeName = "ntext")]
        public string? MoTaCT { get; set; }

        [Display(Name = "Mã loại sản phẩm")]
        public short MaLSP { get; set; }

        [Display(Name = "Mã đơn vị tính")]
        public byte MaDVT { get; set; }

        //Khai báo bảng tham chiếu liên quan khóa ngoại
        [Display(Name = "Loại sản phẩm")]
        [ForeignKey("MaLSP")]
        public virtual LoaiSP LoaiSP { get; set; } = null!;

        [Display(Name = "Đơn vị tính")]
        [ForeignKey("MaDVT")]
        public virtual DonViTinh DonViTinh { get; set; } = null!;

        [NotMapped]
        public int TonKho { get; set; }
    }
}
