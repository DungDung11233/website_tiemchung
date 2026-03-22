using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class CompleteExaminationViewModel
    {
        public int MaPhieuKham { get; set; }
        public int MaLichKB { get; set; }
        public string? BookingCode { get; set; }
        public string? HoTenBenhNhan { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? TrieuChung { get; set; }
        public string? LyDoKham { get; set; }
        public string? ChuanDoan { get; set; }
        public string? KetQua { get; set; }
        public string? GhiChu { get; set; }
        
        // Toa thuốc
        public string? TenToaThuoc { get; set; }
        public List<MedicineItem> Medicines { get; set; } = new List<MedicineItem>();
        
        // Thuốc có sẵn
        public List<Thuoc> AvailableMedicines { get; set; } = new List<Thuoc>();
    }

    public class MedicineItem
    {
        public int MaThuoc { get; set; }
        public string? TenThuoc { get; set; }
        public int SoLuong { get; set; }
        public string? LieuDung { get; set; }
    }
}

