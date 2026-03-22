using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class BookingConfirmationViewModel
    {
        public int MaLichKB { get; set; }
        public string? BookingCode { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? ChuyenKhoaTen { get; set; }
        public string? BacSiTen { get; set; }
        public DateTime? NgayKham { get; set; }
        public TimeSpan? GioKham { get; set; }
        public string? CaKham { get; set; }
        public int? SoThuTu { get; set; }
        public TimeSpan? TGKhamDuKien { get; set; }
        public decimal? ChiPhiDuKien { get; set; }
        public string? TrangThai { get; set; }
        public string? LyDoKham { get; set; }
        public string? TrieuChung { get; set; }
        public string? BenhVienTen { get; set; }
        public int? MaBV { get; set; }
        public string? PhongKhamTen { get; set; }
        public int? MaPK { get; set; }
    }
}

