using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("DANGKYLICHTIEM")]
    public class DangKyLichTiem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaLichTiem")]
        public int MaLichTiem { get; set; }

        [Column("NgayTiem")]
        [Display(Name = "Ngày tiêm")]
        [DataType(DataType.Date)]
        public DateTime? NgayTiem { get; set; }

        [Column("ThoiGianTiem")]
        [Display(Name = "Thời gian tiêm")]
        public TimeSpan? ThoiGianTiem { get; set; }

        [Column("MaLoaiVX")]
        [Display(Name = "Loại vắc xin")]
        public int? MaLoaiVX { get; set; }

        [Column("TrangThai")]
        [MaxLength(50)]
        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; } = "Chờ khám"; // Chờ khám, Đã khám, Được tiêm, Tạm hoãn, Đã tiêm, Đã hủy

        [Column("GhiChu")]
        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        [Column("NgayTao")]
        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; } = DateTime.Now;

        [Required]
        [Column("MaHS")]
        [Display(Name = "Hồ sơ sức khỏe")]
        public int MaHS { get; set; }

        // Navigation properties
        [ForeignKey("MaHS")]
        public virtual HoSoSucKhoe HoSoSucKhoe { get; set; } = null!;

        [ForeignKey("MaLoaiVX")]
        public virtual LoaiVacXin? LoaiVacXin { get; set; }

        public virtual KhamLamSang? KhamLamSang { get; set; }
    }
}

