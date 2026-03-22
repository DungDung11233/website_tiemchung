using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("KHO_VACXIN")]
    public class KhoVacXin
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaKhoVX")]
        public int MaKhoVX { get; set; }

        [Column("TenKhoVX")]
        [MaxLength(255)]
        public string? TenKhoVX { get; set; }

        [Required]
        [Column("MaBV")]
        public int MaBV { get; set; }

        // Navigation properties
        [ForeignKey("MaBV")]
        public virtual BenhVien? BenhVien { get; set; }

        public virtual ICollection<VacXin> VacXins { get; set; } = new List<VacXin>();
    }
}

