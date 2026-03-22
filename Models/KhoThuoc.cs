using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("KHO_THUOC")]
    public class KhoThuoc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaKhoThuoc")]
        public int MaKhoThuoc { get; set; }

        [Column("TenKho")]
        [MaxLength(255)]
        public string? TenKho { get; set; }

        [Column("DiaChi")]
        [MaxLength(500)]
        public string? DiaChi { get; set; }

        [Column("DienThoai")]
        [MaxLength(20)]
        public string? DienThoai { get; set; }

        [Required]
        [Column("MaBV")]
        public int MaBV { get; set; }

        // Navigation properties
        [ForeignKey("MaBV")]
        public virtual BenhVien? BenhVien { get; set; }

        public virtual ICollection<Thuoc> Thuocs { get; set; } = new List<Thuoc>();
    }
}

