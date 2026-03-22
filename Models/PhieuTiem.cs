using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("PHIEUTIEM")]
    public class PhieuTiem
    {
        [Key]
        [Column("MaPhieuTiem")]
        public int MaPhieuTiem { get; set; }

        [Column("MaKLS")]
        [Required(ErrorMessage = "Khám lâm sàng không được để trống")]
        public int MaKLS { get; set; }

        [Column("MaPK")]
        [Display(Name = "Phòng tiêm")]
        public int? MaPK { get; set; }

        [Column("SoThuTuTiem")]
        [Display(Name = "Số thứ tự tiêm")]
        public int? SoThuTuTiem { get; set; }

        [Column("NgayTiem")]
        [Display(Name = "Ngày tiêm dự kiến")]
        [DataType(DataType.Date)]
        public DateTime? NgayTiem { get; set; }

        [Column("ThoiGianTiemDuKien")]
        [Display(Name = "Thời gian tiêm dự kiến")]
        public TimeSpan? ThoiGianTiemDuKien { get; set; }

        [Column("MuiTiem")]
        [Display(Name = "Mũi tiêm")]
        public int? MuiTiem { get; set; }

        [Column("LieuLuong")]
        [StringLength(100)]
        [Display(Name = "Liều lượng")]
        public string? LieuLuong { get; set; }

        [Column("MaVacXin")]
        [Display(Name = "Vắc xin")]
        public int? MaVacXin { get; set; }

        [Column("SoLo")]
        [StringLength(100)]
        [Display(Name = "Số lô")]
        public string? SoLo { get; set; }

        [Column("HanSuDung")]
        [Display(Name = "Hạn sử dụng")]
        [DataType(DataType.Date)]
        public DateTime? HanSuDung { get; set; }

        [Column("GiaTien")]
        [Display(Name = "Giá tiền")]
        [DataType(DataType.Currency)]
        public decimal GiaTien { get; set; }

        [Column("TrangThaiThanhToan")]
        [StringLength(50)]
        [Display(Name = "Trạng thái thanh toán")]
        public string TrangThaiThanhToan { get; set; } = "Chưa thanh toán"; // Chưa thanh toán, Đã thanh toán, Đã tiêm

        [Column("MaThanhToan")]
        [Display(Name = "Mã thanh toán")]
        public int? MaThanhToan { get; set; }

        [Column("NgayTao")]
        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; } = DateTime.Now;

        [Column("GhiChu")]
        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        // Navigation properties
        [ForeignKey("MaKLS")]
        public virtual KhamLamSang? KhamLamSang { get; set; }

        [ForeignKey("MaPK")]
        public virtual PhongKham? PhongKham { get; set; }

        [ForeignKey("MaVacXin")]
        public virtual VacXin? VacXin { get; set; }

        [ForeignKey("MaThanhToan")]
        public virtual ThanhToan? ThanhToan { get; set; }

        public virtual KetQuaTiem? KetQuaTiem { get; set; }
    }
}
