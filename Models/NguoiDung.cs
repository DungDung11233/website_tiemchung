using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("NGUOIDUNG")]
    public class NguoiDung
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaND")]
        public int MaND { get; set; }

        [Column("HoTen")]
        [MaxLength(255)]
        public string? HoTen { get; set; }

        [Column("NgaySinh")]
        public DateTime? NgaySinh { get; set; }

        [Column("GioiTinh")]
        [MaxLength(10)]
        public string? GioiTinh { get; set; }

        [Column("DiaChi")]
        [MaxLength(500)]
        public string? DiaChi { get; set; }

        [Column("SDT")]
        [MaxLength(20)]
        public string? SDT { get; set; }

        [Column("Email")]
        [MaxLength(255)]
        public string? Email { get; set; }

        // Navigation properties
        public virtual TaiKhoan? TaiKhoan { get; set; }
        public virtual ICollection<HoSoSucKhoe> HoSoSucKhoes { get; set; } = new List<HoSoSucKhoe>();
        public virtual ICollection<LichSu> LichSus { get; set; } = new List<LichSu>();
        public virtual ICollection<ThongBao> ThongBaos { get; set; } = new List<ThongBao>();
        public virtual ICollection<PhanHoi> PhanHois { get; set; } = new List<PhanHoi>();
    }
}

