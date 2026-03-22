using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("TAIKHOAN")]
public class TaiKhoan
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("MaTK")]
    public int MaTK { get; set; }

    [Required]
    [Column("TenDangNhap")]
    [MaxLength(50)]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required]
    [Column("MatKhau")]
    [MaxLength(255)]
    public string MatKhau { get; set; } = string.Empty;

    [Column("Quyen")]
    [MaxLength(50)]
    public string? Quyen { get; set; }

    [Column("TrangThai")]
    [MaxLength(50)]
    public string? TrangThai { get; set; }

    [Required]
    [Column("MaND")]
    public int MaND { get; set; }

    [ForeignKey("MaND")]
    public virtual NguoiDung? NguoiDung { get; set; }
    }
}

