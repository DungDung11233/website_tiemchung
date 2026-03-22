using System.ComponentModel.DataAnnotations;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class PaymentViewModel
    {
        public int MaLichKB { get; set; }
        public string? BookingCode { get; set; }
        public decimal SoTien { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public DateTime? NgayKham { get; set; }
        public TimeSpan? GioKham { get; set; }
        public string? BenhVienTen { get; set; }
        public string? ChuyenKhoaTen { get; set; }
        public string? BacSiTen { get; set; }
        public string? CaKham { get; set; }

        public List<PhuongThucThanhToan> PhuongThucThanhToans { get; set; } = new List<PhuongThucThanhToan>();

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        [Display(Name = "Phương thức thanh toán")]
        public int SelectedPhuongThucTTId { get; set; }
    }
}

