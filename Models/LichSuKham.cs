using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("LICHSU")]
    public class LichSu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaLS")]
        public int MaLS { get; set; }

        [Column("NgayKham")]
        public DateTime? NgayKham { get; set; }

        [Column("TenBenhVien")]
        [MaxLength(255)]
        public string? TenBenhVien { get; set; }

        [Column("TenChuyenKhoa")]
        [MaxLength(255)]
        public string? TenChuyenKhoa { get; set; }

        [Column("TenBacSi")]
        [MaxLength(255)]
        public string? TenBacSi { get; set; }

        [Column("ChuanDoan")]
        public string? ChuanDoan { get; set; }

        [Column("KetQua")]
        public string? KetQua { get; set; }

        [Column("GhiChu")]
        public string? GhiChu { get; set; }

        [Column("TrieuChung")]
        public string? TrieuChung { get; set; }

        [Column("LyDoKham")]
        [MaxLength(500)]
        public string? LyDoKham { get; set; }

        [Column("MaPhieuKham")]
        public int? MaPhieuKham { get; set; }

        [Column("MaKQKham")]
        public int? MaKQKham { get; set; }

        [Required]
        [Column("MaND")]
        public int MaND { get; set; }

        // Navigation properties
        [ForeignKey("MaND")]
        public virtual NguoiDung? NguoiDung { get; set; }

        [ForeignKey("MaPhieuKham")]
        public virtual PhieuKhamBenh? PhieuKhamBenh { get; set; }

        [ForeignKey("MaKQKham")]
        public virtual KetQuaKham? KetQuaKham { get; set; }
    }
}

