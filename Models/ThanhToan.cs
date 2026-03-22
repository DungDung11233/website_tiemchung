using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("THANHTOAN")]
    public class ThanhToan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaTT")]
        public int MaTT { get; set; }

        [Column("SoTien", TypeName = "decimal(18,2)")]
        public decimal? SoTien { get; set; }

        [Column("NgayTT")]
        public DateTime? NgayTT { get; set; }

        [Column("GhiChu")]
        public string? GhiChu { get; set; }

        [Required]
        [Column("MaTrangThaiTT")]
        public int MaTrangThaiTT { get; set; }

        [Required]
        [Column("MaPTTT")]
        public int MaPTTT { get; set; }

        [Column("MaPhieuTiem")]
        public int? MaPhieuTiem { get; set; }

        [Column("MaPhieuKham")]
        public int? MaPhieuKham { get; set; }

        // Navigation properties
        [ForeignKey("MaTrangThaiTT")]
        public virtual TrangThaiTT? TrangThaiTT { get; set; }

        [ForeignKey("MaPTTT")]
        public virtual PhuongThucThanhToan? PhuongThucThanhToan { get; set; }

        [ForeignKey("MaPhieuTiem")]
        public virtual PhieuTiem? PhieuTiem { get; set; }

        [ForeignKey("MaPhieuKham")]
        [InverseProperty(nameof(PhieuKhamBenh.ThanhToans))]
        public virtual PhieuKhamBenh? PhieuKhamBenh { get; set; }
    }
}

