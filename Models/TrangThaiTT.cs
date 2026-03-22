using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("TRANGTHAITT")]
    public class TrangThaiTT
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaTrangThaiTT")]
        public int MaTrangThaiTT { get; set; }

        [Column("TenTrangThaiTT")]
        [MaxLength(255)]
        public string? TenTrangThaiTT { get; set; }

        // Navigation properties
        public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();
    }
}

