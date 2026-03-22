using System.ComponentModel.DataAnnotations;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class BookingStep3ViewModel
    {
        public int BenhVienId { get; set; }
        public string? BenhVienTen { get; set; }
        public int ChuyenKhoaId { get; set; }
        public string? ChuyenKhoaTen { get; set; }
        public int? BacSiId { get; set; }
        public string? BacSiTen { get; set; }
        public bool KhamTheoNgay { get; set; }

        public List<DateTime> AvailableDates { get; set; } = new List<DateTime>();
        public Dictionary<string, List<TimeSpan>> AvailableTimeSlots { get; set; } = new Dictionary<string, List<TimeSpan>>();
        
        // Khởi tạo AvailableTimeSlots với các key mặc định
        public BookingStep3ViewModel()
        {
            AvailableTimeSlots = new Dictionary<string, List<TimeSpan>>
            {
                { "Sáng", new List<TimeSpan>() },
                { "Chiều", new List<TimeSpan>() }
            };
        }

        [Required(ErrorMessage = "Vui lòng chọn ngày khám")]
        [Display(Name = "Ngày khám")]
        [DataType(DataType.Date)]
        public DateTime? SelectedDate { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ca khám")]
        [Display(Name = "Ca khám")]
        public string? SelectedCaKham { get; set; } // "Sáng" hoặc "Chiều"

        [Required(ErrorMessage = "Vui lòng chọn giờ khám")]
        [Display(Name = "Giờ khám")]
        public TimeSpan? SelectedGioKham { get; set; }
    }
}

