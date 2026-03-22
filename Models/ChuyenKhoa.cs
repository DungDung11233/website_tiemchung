using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("CHUYENKHOA")]
    public class ChuyenKhoa
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaCK")]
        public int MaCK { get; set; }

        [Required(ErrorMessage = "Tên chuyên khoa là bắt buộc")]
        [Column("TenCK")]
        [MaxLength(255)]
        public string? TenCK { get; set; }

        [Column("MoTa")]
        public string? MoTa { get; set; }

        [Required]
        [Column("MaBV")]
        public int MaBV { get; set; }

        // Navigation properties
        [ForeignKey("MaBV")]
        public virtual BenhVien? BenhVien { get; set; }

        public virtual ICollection<PhongKham> PhongKhams { get; set; } = new List<PhongKham>();
        public virtual ICollection<BacSi> BacSis { get; set; } = new List<BacSi>();
        public virtual ICollection<PhieuKhamBenh> PhieuKhamBenhs { get; set; } = new List<PhieuKhamBenh>();
        public virtual ICollection<DangKyLichKhamBenh> DangKyLichKhamBenhs { get; set; } = new List<DangKyLichKhamBenh>();
    }
}

