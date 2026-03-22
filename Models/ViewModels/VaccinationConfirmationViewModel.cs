namespace DoAnChuyenNganh.Models.ViewModels
{
    public class VaccinationConfirmationViewModel
    {
        // Booking info
        public int MaLoaiVX { get; set; }
        public int MaHS { get; set; }
        public DateTime NgayTiem { get; set; }
        public TimeSpan ThoiGianTiem { get; set; }
        public string? GhiChu { get; set; }

        // Display info
        public string? TenLoaiVX { get; set; }
        public decimal? GiaVacXin { get; set; }
        public string? HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? CCCD { get; set; }

        // Result after booking
        public int? SoThuTuKham { get; set; }
        public TimeSpan? ThoiGianKhamDuKien { get; set; }
    }
}

