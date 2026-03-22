using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("HOSOSUCKHOE")]
    public class HoSoSucKhoe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaHS")]
        public int MaHS { get; set; }

        [Column("HoTen")]
        [MaxLength(255)]
        public string? HoTen { get; set; }

        [Column("NgaySinh", TypeName = "datetime2")]
        public DateTime? NgaySinh { get; set; }

        [Column("GioiTinh")]
        [MaxLength(10)]
        public string? GioiTinh { get; set; }

        [Column("SDT")]
        [MaxLength(20)]
        public string? SDT { get; set; }

        [Column("DiaChi")]
        [MaxLength(500)]
        public string? DiaChi { get; set; }

        [Column("SoCCCD")]
        [MaxLength(20)]
        public string? SoCCCD { get; set; }

        [Column("MoiQuanHe")]
        [MaxLength(50)]
        public string? MoiQuanHe { get; set; }

        [Column("ChieuCao", TypeName = "decimal(5,2)")]
        public decimal? ChieuCao { get; set; }

        [Column("CanNang", TypeName = "decimal(5,2)")]
        public decimal? CanNang { get; set; }

        [Column("BenhNen")]
        public string? BenhNen { get; set; }

        [Column("NhomMau")]
        [MaxLength(10)]
        public string? NhomMau { get; set; }

        [Column("DiUng")]
        [MaxLength(500)]
        public string? DiUng { get; set; }

        [Required]
        [Column("MaND")]
        public int MaND { get; set; }

        // Navigation properties
        [ForeignKey("MaND")]
        public virtual NguoiDung? NguoiDung { get; set; }

        public virtual ICollection<DangKyLichKhamBenh> DangKyLichKhamBenhs { get; set; } = new List<DangKyLichKhamBenh>();
        public virtual ICollection<DangKyLichTiem> DangKyLichTiems { get; set; } = new List<DangKyLichTiem>();
    }
}

