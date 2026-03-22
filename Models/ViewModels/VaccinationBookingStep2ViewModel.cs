using System.ComponentModel.DataAnnotations;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class VaccinationBookingStep2ViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn hồ sơ sức khỏe")]
        [Display(Name = "Hồ sơ sức khỏe")]
        public int MaHS { get; set; }

        // Data from Step 1
        public int MaLoaiVX { get; set; }
        public DateTime NgayTiem { get; set; }
        public TimeSpan ThoiGianTiem { get; set; }
        public string? GhiChu { get; set; }

        // For display
        public List<HoSoSucKhoe> HoSoSucKhoes { get; set; } = new List<HoSoSucKhoe>();
    }
}

