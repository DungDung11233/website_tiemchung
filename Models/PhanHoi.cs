using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("PHANHOI")]
    public class PhanHoi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaPH")]
        public int MaPH { get; set; }

        [Column("NoiDung")]
        [Required(ErrorMessage = "Vui lòng nhập nội dung phản hồi")]
        public string? NoiDung { get; set; }

        [Column("NgayPH")]
        public DateTime? NgayPH { get; set; }

        [Column("DanhGia")]
        [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5 sao")]
        public int? DanhGia { get; set; }

        [Required]
        [Column("MaND")]
        public int MaND { get; set; }

        [Column("TraLoi")]
        public string? TraLoi { get; set; }

        [Column("MaNDTraLoi")]
        public int? MaNDTraLoi { get; set; }

        [Column("NgayTraLoi")]
        public DateTime? NgayTraLoi { get; set; }

        // Navigation properties
        [ForeignKey("MaND")]
        [InverseProperty("PhanHois")]
        public virtual NguoiDung? NguoiDung { get; set; }

        [ForeignKey("MaNDTraLoi")]
        public virtual NguoiDung? NguoiDungTraLoi { get; set; }
    }
}

