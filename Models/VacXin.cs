using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("VACXIN")]
    public class VacXin
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaVX")]
        public int MaVX { get; set; }

        [Column("TenVX")]
        [MaxLength(255)]
        public string? TenVX { get; set; }

        [Column("ThanhPhan")]
        public string? ThanhPhan { get; set; }

        [Column("SoLuong")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0")]
        public int SoLuong { get; set; } = 0;

        [Column("SoLo")]
        [StringLength(100)]
        [Display(Name = "Số lô")]
        public string? SoLo { get; set; }

        [Column("HSD")]
        [Display(Name = "Hạn sử dụng")]
        [DataType(DataType.Date)]
        public DateTime? HSD { get; set; }

        [Column("Gia", TypeName = "decimal(18,2)")]
        [Display(Name = "Giá tiền")]
        [DataType(DataType.Currency)]
        public decimal? Gia { get; set; }

        [Required]
        [Column("MaLoaiVX")]
        public int MaLoaiVX { get; set; }

        [Required]
        [Column("MaKhoVX")]
        public int MaKhoVX { get; set; }

        // Navigation properties
        [ForeignKey("MaLoaiVX")]
        public virtual LoaiVacXin? LoaiVacXin { get; set; }

        [ForeignKey("MaKhoVX")]
        public virtual KhoVacXin? KhoVacXin { get; set; }
    }
}

