using System.ComponentModel.DataAnnotations;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class HoSoSucKhoeViewModel
    {
        public int MaHS { get; set; }

        [Display(Name = "Họ và tên")]
        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [MaxLength(255, ErrorMessage = "Họ và tên không được vượt quá 255 ký tự")]
        public string? HoTen { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Giới tính")]
        [MaxLength(10, ErrorMessage = "Giới tính không được vượt quá 10 ký tự")]
        public string? GioiTinh { get; set; }

        [Display(Name = "Số điện thoại")]
        [MaxLength(20, ErrorMessage = "Số điện thoại không được vượt quá 20 ký tự")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? SDT { get; set; }

        [Display(Name = "Địa chỉ")]
        [MaxLength(500, ErrorMessage = "Địa chỉ không được vượt quá 500 ký tự")]
        public string? DiaChi { get; set; }

        [Display(Name = "Số CCCD/CMND")]
        [MaxLength(20, ErrorMessage = "Số CCCD không được vượt quá 20 ký tự")]
        public string? SoCCCD { get; set; }

        [Display(Name = "Mối quan hệ")]
        [MaxLength(50, ErrorMessage = "Mối quan hệ không được vượt quá 50 ký tự")]
        public string? MoiQuanHe { get; set; }

        [Display(Name = "Chiều cao (cm)")]
        [Range(0, 300, ErrorMessage = "Chiều cao phải từ 0 đến 300 cm")]
        public decimal? ChieuCao { get; set; }

        [Display(Name = "Cân nặng (kg)")]
        [Range(0, 500, ErrorMessage = "Cân nặng phải từ 0 đến 500 kg")]
        public decimal? CanNang { get; set; }

        [Display(Name = "Nhóm máu")]
        [MaxLength(10, ErrorMessage = "Nhóm máu không được vượt quá 10 ký tự")]
        public string? NhomMau { get; set; }

        [Display(Name = "Bệnh nền")]
        [MaxLength(1000, ErrorMessage = "Bệnh nền không được vượt quá 1000 ký tự")]
        public string? BenhNen { get; set; }

        [Display(Name = "Dị ứng")]
        [MaxLength(500, ErrorMessage = "Thông tin dị ứng không được vượt quá 500 ký tự")]
        public string? DiUng { get; set; }

        public int? MaND { get; set; }
    }
}
