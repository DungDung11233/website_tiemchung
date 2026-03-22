using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("LOAIVACXIN")]
    public class LoaiVacXin
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaLoaiVX")]
        public int MaLoaiVX { get; set; }

        [Column("TenLoaiVX")]
        [MaxLength(255)]
        public string? TenLoaiVX { get; set; }

        [Column("Gia", TypeName = "decimal(18,2)")]
        [Display(Name = "Giá tiền")]
        [DataType(DataType.Currency)]
        public decimal? Gia { get; set; }

        // Navigation properties
        public virtual ICollection<VacXin> VacXins { get; set; } = new List<VacXin>();
        public virtual ICollection<DangKyLichTiem> DangKyLichTiems { get; set; } = new List<DangKyLichTiem>();
    }
}

