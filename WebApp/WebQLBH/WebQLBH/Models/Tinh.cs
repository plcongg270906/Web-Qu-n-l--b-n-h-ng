using System.ComponentModel.DataAnnotations;

namespace WebQLBH.Models
{
    public class Tinh
    {
        [Key]
        [StringLength(2)]
        public string MaTinh { get; set; }

        [StringLength(15)]
        public string TenTinh { get; set; }
    }
}