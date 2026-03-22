using System.ComponentModel.DataAnnotations;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class VaccinationBookingStep1ViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn loại vắc xin")]
        [Display(Name = "Loại vắc xin")]
        public int MaLoaiVX { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày tiêm")]
        [Display(Name = "Ngày tiêm")]
        [DataType(DataType.Date)]
        public DateTime NgayTiem { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thời gian tiêm")]
        [Display(Name = "Thời gian tiêm")]
        public TimeSpan ThoiGianTiem { get; set; }

        [Display(Name = "Ghi chú")]
        [StringLength(500)]
        public string? GhiChu { get; set; }

        // For display
        public List<LoaiVacXin> LoaiVacXins { get; set; } = new List<LoaiVacXin>();
    }
}

