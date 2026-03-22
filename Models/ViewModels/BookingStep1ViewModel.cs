using System.ComponentModel.DataAnnotations;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class BookingStep1ViewModel
    {
        public List<BenhVien> BenhViens { get; set; } = new List<BenhVien>();
        public List<ChuyenKhoa> ChuyenKhoas { get; set; } = new List<ChuyenKhoa>();

        [Required(ErrorMessage = "Vui lòng chọn bệnh viện")]
        [Display(Name = "Bệnh viện")]
        public int? SelectedBenhVienId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chuyên khoa")]
        [Display(Name = "Chuyên khoa")]
        public int? SelectedChuyenKhoaId { get; set; }
    }
}

