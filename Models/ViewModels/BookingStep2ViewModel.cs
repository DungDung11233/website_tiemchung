using System.ComponentModel.DataAnnotations;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class BookingStep2ViewModel
    {
        public int BenhVienId { get; set; }
        public string? BenhVienTen { get; set; }
        public int ChuyenKhoaId { get; set; }
        public string? ChuyenKhoaTen { get; set; }

        public List<BacSi> BacSis { get; set; } = new List<BacSi>();

        [Display(Name = "Chọn bác sĩ")]
        public int? SelectedBacSiId { get; set; }

        [Display(Name = "Hoặc khám theo ngày (hệ thống tự phân công bác sĩ)")]
        public bool KhamTheoNgay { get; set; } = false;
    }
}

