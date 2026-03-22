using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class LichSuViewModel
    {
        public IEnumerable<LichSu> LichSuKhamBenh { get; set; } = new List<LichSu>();
        public IEnumerable<DangKyLichTiem> LichSuTiemChung { get; set; } = new List<DangKyLichTiem>();
    }
}

