using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class DoctorScheduleViewModel
    {
        public DateTime SelectedDate { get; set; }
        public List<AppointmentItem> Appointments { get; set; } = new List<AppointmentItem>();
        public int TotalSlots { get; set; }
        public int BookedSlots { get; set; }
        public string? BacSiTen { get; set; }
        public int BacSiId { get; set; }
    }

    public class AppointmentItem
    {
        public int MaLichKB { get; set; }
        public string? BookingCode { get; set; }
        public int? SoThuTu { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public DateTime? NgaySinh { get; set; }
        public int? MaHS { get; set; }
        public TimeSpan? GioKham { get; set; }
        public string? TrangThai { get; set; }
        public string? LyDoKham { get; set; }
        public string? TrieuChung { get; set; }
    }
}

