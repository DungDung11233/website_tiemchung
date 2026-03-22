using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class PatientDetailViewModel
    {
        public int MaLichKB { get; set; }
        public string? BookingCode { get; set; }
        public HoSoSucKhoe? HoSoSucKhoe { get; set; }
        public DangKyLichKhamBenh? DangKyLichKhamBenh { get; set; }
        public List<PhieuKhamBenh> LichSuKhams { get; set; } = new List<PhieuKhamBenh>();
        public List<PhieuKhamBenh> PhieuKhamBenhs { get; set; } = new List<PhieuKhamBenh>();
        public string? LyDoKham { get; set; }
        public string? TrieuChung { get; set; }
    }
}

