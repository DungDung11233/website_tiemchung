using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("THUOC")]
    public class Thuoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaThuoc")]
        public int MaThuoc { get; set; }

        [Column("TenThuoc")]
        [MaxLength(255)]
        public string? TenThuoc { get; set; }

        [Column("DonVi")]
        [MaxLength(50)]
        public string? DonVi { get; set; }

        [Column("Gia", TypeName = "decimal(18,2)")]
        public decimal? Gia { get; set; }

        [Column("SoLuong")]
        public int? SoLuong { get; set; }

        [Required]
        [Column("MaKhoThuoc")]
        public int MaKhoThuoc { get; set; }

        // Navigation properties
        [ForeignKey("MaKhoThuoc")]
        public virtual KhoThuoc? KhoThuoc { get; set; }

        public virtual ICollection<CT_DonThuoc> CT_DonThuocs { get; set; } = new List<CT_DonThuoc>();
    }
}

