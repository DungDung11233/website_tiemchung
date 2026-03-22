using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("NHANVIENYTE")]
    public class NhanVienYTe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaNV")]
        public int MaNV { get; set; }

        [Column("TenNV")]
        [MaxLength(255)]
        public string? TenNV { get; set; }

        [Column("ChucVu")]
        [MaxLength(100)]
        public string? ChucVu { get; set; }

        [Required]
        [Column("MaBV")]
        public int MaBV { get; set; }

        // Navigation properties
        [ForeignKey("MaBV")]
        public virtual BenhVien? BenhVien { get; set; }

        // Note: PhieuTiems removed - relationship now through KetQuaTiem.MaNV
        public virtual ICollection<PhieuKhamBenh> PhieuKhamBenhs { get; set; } = new List<PhieuKhamBenh>();
        public virtual ICollection<BaoCao> BaoCaos { get; set; } = new List<BaoCao>();
        public virtual ICollection<KetQuaTiem> KetQuaTiems { get; set; } = new List<KetQuaTiem>();
    }
}

