using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("PHONGKHAM")]
    public class PhongKham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaPK")]
        public int MaPK { get; set; }

        [Column("TenPK")]
        [MaxLength(255)]
        public string? TenPK { get; set; }

        [Required]
        [Column("MaCK")]
        public int MaCK { get; set; }

        // Navigation properties
        [ForeignKey("MaCK")]
        public virtual ChuyenKhoa? ChuyenKhoa { get; set; }

        public virtual ICollection<PhieuKhamBenh> PhieuKhamBenhs { get; set; } = new List<PhieuKhamBenh>();
        public virtual ICollection<KhamLamSang> KhamLamSangs { get; set; } = new List<KhamLamSang>();
    }
}

