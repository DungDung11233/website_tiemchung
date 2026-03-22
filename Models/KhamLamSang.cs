using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("KHAMLAMSANG")]
    public class KhamLamSang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaKLS")]
        public int MaKLS { get; set; }

        [Column("MaLichTiem")]
        [Required]
        [Display(Name = "Lịch tiêm")]
        public int MaLichTiem { get; set; }

        [Column("SoThuTuKham")]
        [Display(Name = "Số thứ tự khám")]
        public int? SoThuTuKham { get; set; }

        [Column("ThoiGianKhamDuKien")]
        [Display(Name = "Thời gian khám dự kiến")]
        public TimeSpan? ThoiGianKhamDuKien { get; set; }

        [Column("NgayKham")]
        [Display(Name = "Ngày khám")]
        public DateTime? NgayKham { get; set; }

        [Column("TrieuChung")]
        [StringLength(1000)]
        [Display(Name = "Triệu chứng")]
        public string? TrieuChung { get; set; }

        [Column("HuyetAp")]
        [MaxLength(50)]
        [Display(Name = "Huyết áp")]
        public string? HuyetAp { get; set; }

        [Column("ThanNhiet", TypeName = "decimal(5,2)")]
        [Display(Name = "Thân nhiệt (°C)")]
        public decimal? ThanNhiet { get; set; }

        [Column("ChiSoMach")]
        [Display(Name = "Chỉ số mạch")]
        public int? ChiSoMach { get; set; }

        [Column("ChieuCao", TypeName = "decimal(5,2)")]
        [Display(Name = "Chiều cao (cm)")]
        public decimal? ChieuCao { get; set; }

        [Column("CanNang", TypeName = "decimal(5,2)")]
        [Display(Name = "Cân nặng (kg)")]
        public decimal? CanNang { get; set; }

        [Column("KetLuanSoBo")]
        [StringLength(50)]
        [Display(Name = "Kết luận")]
        public string? KetLuanSoBo { get; set; } // "Được tiêm", "Tạm hoãn tiêm"

        [Column("LyDoTamHoan")]
        [StringLength(1000)]
        [Display(Name = "Lý do tạm hoãn")]
        public string? LyDoTamHoan { get; set; }

        [Column("GhiChu")]
        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        [Column("MaBS")]
        [Display(Name = "Bác sĩ")]
        public int? MaBS { get; set; }

        [Column("MaPK")]
        [Display(Name = "Phòng khám")]
        public int? MaPK { get; set; }

        [Column("NgayTao")]
        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("MaLichTiem")]
        public virtual DangKyLichTiem? DangKyLichTiem { get; set; }

        [ForeignKey("MaBS")]
        public virtual BacSi? BacSi { get; set; }

        [ForeignKey("MaPK")]
        public virtual PhongKham? PhongKham { get; set; }

        public virtual ICollection<PhieuTiem> PhieuTiems { get; set; } = new List<PhieuTiem>();
    }
}

