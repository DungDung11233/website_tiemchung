using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("KETQUATIEM")]
    public class KetQuaTiem
    {
        [Key]
        [Column("MaKQTiem")]
        public int MaKQTiem { get; set; }

        [Column("MaPhieuTiem")]
        [Required(ErrorMessage = "Phiếu tiêm không được để trống")]
        public int MaPhieuTiem { get; set; }

        [Column("MaNV")]
        [Display(Name = "Nhân viên y tế")]
        public int? MaNV { get; set; }

        [Column("NgayTiem")]
        [Required(ErrorMessage = "Ngày tiêm không được để trống")]
        [Display(Name = "Ngày tiêm")]
        public DateTime NgayTiem { get; set; } = DateTime.Now;

        [Column("ViTriTiem")]
        [StringLength(200)]
        [Display(Name = "Vị trí tiêm")]
        public string? ViTriTiem { get; set; }

        [Column("MuiThu")]
        [Display(Name = "Mũi thứ")]
        public int? MuiThu { get; set; }

        [Column("PhanUng")]
        [StringLength(1000)]
        [Display(Name = "Phản ứng sau tiêm")]
        public string? PhanUng { get; set; }

        [Column("NgayHenTiemTiep")]
        [Display(Name = "Ngày hẹn tiêm tiếp")]
        [DataType(DataType.Date)]
        public DateTime? NgayHenTiemTiep { get; set; }

        [Column("TrangThai")]
        [StringLength(50)]
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "Đã tiêm"; // Đã tiêm, Có phản ứng

        [Column("GhiChu")]
        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        // Navigation properties
        [ForeignKey("MaPhieuTiem")]
        public virtual PhieuTiem? PhieuTiem { get; set; }

        [ForeignKey("MaNV")]
        public virtual NhanVienYTe? NhanVienYTe { get; set; }
    }
}
