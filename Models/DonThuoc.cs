using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("DONTHUOC")]
    public class DonThuoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaDonThuoc")]
        public int MaDonThuoc { get; set; }

        [Column("TenDonThuoc")]
        [MaxLength(255)]
        public string? TenDonThuoc { get; set; }

        [Column("NgayKeToa")]
        public DateTime? NgayKeToa { get; set; }

        [Required]
        [Column("MaToaThuoc")]
        public int MaToaThuoc { get; set; }

        [Required]
        [Column("MaKQKham")]
        public int MaKQKham { get; set; }

        // Navigation properties
        [ForeignKey("MaToaThuoc")]
        public virtual ToaThuoc? ToaThuoc { get; set; }

        [ForeignKey("MaKQKham")]
        public virtual KetQuaKham? KetQuaKham { get; set; }

        public virtual ICollection<CT_DonThuoc> CT_DonThuocs { get; set; } = new List<CT_DonThuoc>();
    }
}

