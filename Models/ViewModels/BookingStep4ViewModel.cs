using System.ComponentModel.DataAnnotations;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class BookingStep4ViewModel
    {
        public int BenhVienId { get; set; }
        public string? BenhVienTen { get; set; }
        public int ChuyenKhoaId { get; set; }
        public string? ChuyenKhoaTen { get; set; }
        public int? BacSiId { get; set; }
        public string? BacSiTen { get; set; }
        public DateTime SelectedDate { get; set; }
        public string? SelectedCaKham { get; set; }
        public TimeSpan SelectedGioKham { get; set; }
        public bool KhamTheoNgay { get; set; }

        public List<HoSoSucKhoe> HoSoSucKhoes { get; set; } = new List<HoSoSucKhoe>();

        [Required(ErrorMessage = "Vui lòng chọn hồ sơ sức khỏe")]
        [Display(Name = "Hồ sơ sức khỏe")]
        public int? SelectedHoSoId { get; set; }

        [Display(Name = "Lý do khám")]
        [MaxLength(500)]
        public string? LyDoKham { get; set; }

        [Display(Name = "Triệu chứng")]
        [MaxLength(500)]
        public string? TrieuChung { get; set; }
    }
}

