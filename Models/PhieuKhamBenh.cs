using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("PHIEUKHAMBENH")]
    public class PhieuKhamBenh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaPhieuKham")]
        public int MaPhieuKham { get; set; }

        [Column("HinhThucKham")]
        [MaxLength(100)]
        public string? HinhThucKham { get; set; }

        [Column("NgayKham")]
        public DateTime? NgayKham { get; set; }

        [Column("KhoaKham")]
        [MaxLength(255)]
        public string? KhoaKham { get; set; }

        [Column("PhongKham")]
        [MaxLength(255)]
        public string? PhongKham { get; set; }

        [Column("SoThuTuKham")]
        public int? SoThuTuKham { get; set; }

        [Column("TGKhamDuKien", TypeName = "time")]
        public TimeSpan? TGKhamDuKien { get; set; }

        [Column("TrangThai")]
        [MaxLength(50)]
        public string? TrangThai { get; set; } // "Chờ khám", "Đang khám", "Đã hoàn thành", "Đã hủy"

        [Required]
        [Column("MaLichKB")]
        public int MaLichKB { get; set; }

        [Required]
        [Column("MaPK")]
        public int MaPK { get; set; }

        [Required]
        [Column("MaCK")]
        public int MaCK { get; set; }

        [Required]
        [Column("MaNV")]
        public int MaNV { get; set; }

        [Column("MaTT")]
        public int? MaTT { get; set; }

        // Navigation properties
        [ForeignKey("MaLichKB")]
        public virtual DangKyLichKhamBenh? DangKyLichKhamBenh { get; set; }

        [ForeignKey("MaPK")]
        public virtual PhongKham PhongKhamEntity { get; set; } = null!;

        [ForeignKey("MaCK")]
        public virtual ChuyenKhoa? ChuyenKhoa { get; set; }

        [ForeignKey("MaNV")]
        public virtual NhanVienYTe? NhanVienYTe { get; set; }

        [ForeignKey("MaTT")]
        public virtual ThanhToan? ThanhToanLienKet { get; set; }

        public virtual ICollection<KetQuaKham> KetQuaKhams { get; set; } = new List<KetQuaKham>();

        [InverseProperty(nameof(ThanhToan.PhieuKhamBenh))]
        public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();
    }
}

