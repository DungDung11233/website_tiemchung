using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("PHUONGTHUCTHANHTOAN")]
    public class PhuongThucThanhToan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaPTTT")]
        public int MaPTTT { get; set; }

        [Column("TenPTTT")]
        [MaxLength(255)]
        public string? TenPTTT { get; set; }    

        [Column("CODDescription")]
        [MaxLength(500)]
        public string? CODDescription { get; set; }

        // Navigation properties
        public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();
    }
}

    