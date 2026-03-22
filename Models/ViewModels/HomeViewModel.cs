using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<VacXin> VacXins { get; set; } = new List<VacXin>();
        public List<LoaiVacXin> LoaiVacXins { get; set; } = new List<LoaiVacXin>();
        public List<ChuyenKhoa> ChuyenKhoas { get; set; } = new List<ChuyenKhoa>();
        public List<BacSi> BacSis { get; set; } = new List<BacSi>();
        public int? SelectedChuyenKhoaId { get; set; }
        public string? SearchKeyword { get; set; }
    }
}

