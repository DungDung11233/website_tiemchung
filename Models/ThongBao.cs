using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("THONGBAO")]
    public class ThongBao
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaTB")]
        public int MaTB { get; set; }

        [Column("TieuDe")]
        [StringLength(500)]
        [Display(Name = "Tiêu đề")]
        public string? TieuDe { get; set; }

        [Column("NoiDung")]
        public string? NoiDung { get; set; }

        [Column("NgayGui")]
        public DateTime? NgayGui { get; set; }

        [Column("NgayTao")]
        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; } = DateTime.Now;

        [Required]
        [Column("MaND")]
        public int MaND { get; set; }

        [Column("MaKQ")]
        public int? MaKQ { get; set; }

        [Column("MaKQKham")]
        public int? MaKQKham { get; set; }

        [Column("DaDoc")]
        public bool DaDoc { get; set; } = false;

        // Navigation properties
        [ForeignKey("MaND")]
        public virtual NguoiDung? NguoiDung { get; set; }

        [ForeignKey("MaKQ")]
        public virtual KetQuaTiem? KetQuaTiem { get; set; }

        [ForeignKey("MaKQKham")]
        public virtual KetQuaKham? KetQuaKham { get; set; }
    }
}

