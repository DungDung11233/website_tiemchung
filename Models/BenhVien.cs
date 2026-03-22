using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("BENHVIEN")]
    public class BenhVien
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaBV")]
        public int MaBV { get; set; }

        [Required(ErrorMessage = "Tên bệnh viện là bắt buộc")]
        [Column("TenBV")]
        [MaxLength(255)]
        public string? TenBV { get; set; }

        [Column("DiaChi")]
        [MaxLength(500)]
        public string? DiaChi { get; set; }

        [Column("SDT")]
        [MaxLength(20)]
        public string? SDT { get; set; }

        // Navigation properties
        public virtual ICollection<ChuyenKhoa> ChuyenKhoas { get; set; } = new List<ChuyenKhoa>();
        public virtual ICollection<NhanVienYTe> NhanVienYTes { get; set; } = new List<NhanVienYTe>();
        public virtual ICollection<KhoThuoc> KhoThuocs { get; set; } = new List<KhoThuoc>();
        public virtual ICollection<KhoVacXin> KhoVacXins { get; set; } = new List<KhoVacXin>();
    }
}

