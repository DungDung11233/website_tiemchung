using System.ComponentModel.DataAnnotations;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class VaccinationBookingViewModel
    {
        // Bước 1: Thông tin đặt lịch
        [Required(ErrorMessage = "Vui lòng chọn loại vắc xin")]
        [Display(Name = "Loại vắc xin")]
        public int? MaLoaiVX { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày tiêm")]
        [Display(Name = "Ngày tiêm")]
        [DataType(DataType.Date)]
        public DateTime? NgayTiem { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thời gian tiêm")]
        [Display(Name = "Thời gian tiêm")]
        public TimeSpan? ThoiGianTiem { get; set; }

        [Display(Name = "Ghi chú")]
        [StringLength(500)]
        public string? GhiChu { get; set; }

        // Bước 2: Chọn hồ sơ sức khỏe
        [Required(ErrorMessage = "Vui lòng chọn hồ sơ sức khỏe")]
        [Display(Name = "Hồ sơ sức khỏe")]
        public int? MaHS { get; set; }

        // Danh sách để hiển thị
        public List<LoaiVacXin> LoaiVacXins { get; set; } = new List<LoaiVacXin>();
        public List<HoSoSucKhoe> HoSoSucKhoes { get; set; } = new List<HoSoSucKhoe>();

        // Thông tin hiển thị trong bước xác nhận
        public LoaiVacXin? LoaiVacXinSelected { get; set; }
        public HoSoSucKhoe? HoSoSelected { get; set; }
    }
}

