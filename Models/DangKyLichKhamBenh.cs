using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("DANGKYLICHKHAMBENH")]
    public class DangKyLichKhamBenh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaLichKB")]
        public int MaLichKB { get; set; }

        [Column("NgayKham")]
        public DateTime? NgayKham { get; set; }

        [Column("GioKham")]
        public TimeSpan? GioKham { get; set; }

        [Column("CaKham")]
        [MaxLength(50)]
        public string? CaKham { get; set; } // "Sáng" hoặc "Chiều"

        [Column("TrieuChung")]
        public string? TrieuChung { get; set; }

        [Column("LyDoKham")]
        [MaxLength(500)]
        public string? LyDoKham { get; set; }

        [Column("BookingCode")]
        [MaxLength(50)]
        public string? BookingCode { get; set; }

        [Required]
        [Column("MaHS")]
        public int MaHS { get; set; }

        [Required]
        [Column("MaLoaiKham")]
        public int MaLoaiKham { get; set; }

        [Required]
        [Column("MaCK")]
        public int MaCK { get; set; }

        [Column("MaBS")]
        public int? MaBS { get; set; }

        [Column("MaBV")]
        public int? MaBV { get; set; }

        // Navigation properties
        [ForeignKey("MaHS")]
        public virtual HoSoSucKhoe HoSoSucKhoe { get; set; } = null!;

        [ForeignKey("MaLoaiKham")]
        public virtual LoaiKhamBenh? LoaiKhamBenh { get; set; }

        [ForeignKey("MaCK")]
        public virtual ChuyenKhoa? ChuyenKhoa { get; set; }

        [ForeignKey("MaBS")]
        public virtual BacSi? BacSi { get; set; }

        [ForeignKey("MaBV")]
        public virtual BenhVien? BenhVien { get; set; }

        public virtual ICollection<PhieuKhamBenh> PhieuKhamBenhs { get; set; } = new List<PhieuKhamBenh>();
    }
}

