using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Keyless] //Keyless: Không có khóa chính
    public class TonKhoViewModel
    {
        [Column(TypeName = "char(9)")]
        public string MaSP { get; set; } = "";

        [Column(TypeName = "nvarchar(50)")]
        public string TenSP { get; set; } = "";

        [Column(TypeName = "nvarchar(50)")]
        public string TenLSP { get; set; } = "";

        [Column(TypeName = "nvarchar(20)")]
        public string TenDVT { get; set; } = "";

        [Column(TypeName = "money")]
        public decimal DonGia { get; set; }

        public int SoLuongNhap { get; set; }

        public int SoLuongDaGiao { get; set; }

        public int SoLuongChoGiao { get; set; }

        public int TonKho { get; set; }

        public int SoLuongCoTheBan { get; set; }
    }
}