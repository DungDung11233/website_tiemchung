using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("BACSI")]
    public class BacSi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaBS")]
        public int MaBS { get; set; }

        [Required(ErrorMessage = "Tên bác sĩ là bắt buộc")]
        [Column("TenBS")]
        [MaxLength(255)]
        public string? TenBS { get; set; }

        [Column("SDT")]
        [MaxLength(20)]
        public string? SDT { get; set; }

        [Column("Email")]
        [MaxLength(255)]
        public string? Email { get; set; }

        [Column("KinhNghiemLamViec")]
        public string? KinhNghiemLamViec { get; set; }

        [Required]
        [Column("MaCK")]
        public int MaCK { get; set; }

        // Navigation properties
        [ForeignKey("MaCK")]
        public virtual ChuyenKhoa? ChuyenKhoa { get; set; }

        public virtual ICollection<KetQuaKham> KetQuaKhams { get; set; } = new List<KetQuaKham>();
        public virtual ICollection<KhamLamSang> KhamLamSangs { get; set; } = new List<KhamLamSang>();
    }
}

