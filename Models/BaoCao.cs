using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("BAOCAO")]
    public class BaoCao
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaBC")]
        public int MaBC { get; set; }

        [Column("NoiDung")]
        public string? NoiDung { get; set; }

        [Required]
        [Column("MaBV")]
        public int MaBV { get; set; }

        // Navigation properties
        [ForeignKey("MaBV")]
        public virtual BenhVien BenhVien { get; set; } = null!;
    }
}

