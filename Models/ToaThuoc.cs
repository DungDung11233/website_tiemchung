using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("TOATHUOC")]
    public class ToaThuoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaToaThuoc")]
        public int MaToaThuoc { get; set; }

        [Column("TenToaThuoc")]
        [MaxLength(255)]
        public string? TenToaThuoc { get; set; }

        [Column("NgayInToa")]
        public DateTime? NgayInToa { get; set; }

        [Required]
        [Column("MaKQKham")]
        public int MaKQKham { get; set; }

        [Column("MaTT")]
        public int? MaTT { get; set; }

        // Navigation properties
        [ForeignKey("MaKQKham")]
        public virtual KetQuaKham? KetQuaKham { get; set; }

        [ForeignKey("MaTT")]
        public virtual ThanhToan? ThanhToan { get; set; }

        public virtual ICollection<DonThuoc> DonThuocs { get; set; } = new List<DonThuoc>();
    }
}

