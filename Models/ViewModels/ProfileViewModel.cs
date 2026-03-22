using System.ComponentModel.DataAnnotations;

namespace DoAnChuyenNganh.Models.ViewModels
{
    public class ProfileViewModel
    {
        [Display(Name = "Họ tên")]
        [MaxLength(255)]
        public string? HoTen { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Giới tính")]
        [MaxLength(10)]
        public string? GioiTinh { get; set; }

        [Display(Name = "Địa chỉ")]
        [MaxLength(255)]
        public string? DiaChi { get; set; }

        [Display(Name = "Số điện thoại")]
        [MaxLength(20)]
        public string? SDT { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [MaxLength(255)]
        public string? Email { get; set; }
    }
}

