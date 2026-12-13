using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class XaPhuong
    {
        [Key]
        [StringLength(5)]
        public string MaXP { get; set; }

        [StringLength(30)]
        public string TenXP { get; set; }

        [StringLength(2)]
        public string MaTinh { get; set; }

        [ForeignKey("MaTinh")]
        public virtual Tinh Tinh { get; set; }
    }
}