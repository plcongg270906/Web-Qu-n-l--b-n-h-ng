using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [PrimaryKey("MaQuyen", "MaNV")]
    public class PhanQuyen
    {
        public byte MaQuyen { get; set; }
        public byte MaNV { get; set; }

        [ForeignKey("MaQuyen")]
        public virtual Quyen Quyen { get; set; }

        [ForeignKey("MaNV")]
        public virtual NhanVien NhanVien { get; set; }
    }
}