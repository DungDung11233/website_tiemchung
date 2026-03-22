using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("KETQUAKHAM")]
    public class KetQuaKham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaKQKham")]
        public int MaKQKham { get; set; }

        [Column("ChuanDoan")]
        public string? ChuanDoan { get; set; }

        [Column("KetQua")]
        public string? KetQua { get; set; }

        [Column("GhiChu")]
        public string? GhiChu { get; set; }

        [Column("NgayCapNhat")]
        public DateTime? NgayCapNhat { get; set; }

        [Required]
        [Column("MaBS")]
        public int MaBS { get; set; }

        [Required]
        [Column("MaPhieuKham")]
        public int MaPhieuKham { get; set; }

        // Navigation properties
        [ForeignKey("MaBS")]
        public virtual BacSi? BacSi { get; set; }

        [ForeignKey("MaPhieuKham")]
        public virtual PhieuKhamBenh? PhieuKhamBenh { get; set; }

        public virtual ICollection<ToaThuoc> ToaThuocs { get; set; } = new List<ToaThuoc>();
        public virtual ICollection<DonThuoc> DonThuocs { get; set; } = new List<DonThuoc>();
        public virtual ICollection<ThongBao> ThongBaos { get; set; } = new List<ThongBao>();
    }
}

