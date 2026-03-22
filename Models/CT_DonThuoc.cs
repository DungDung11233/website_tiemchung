using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("CT_DONTHUOC")]
    public class CT_DonThuoc
    {
        [Column("MaThuoc")]
        public int MaThuoc { get; set; }

        [Column("MaDonThuoc")]
        public int MaDonThuoc { get; set; }

        [Column("SoLuong")]
        public int? SoLuong { get; set; }

        [Column("LieuDung")]
        [MaxLength(255)]
        public string? LieuDung { get; set; }

        // Navigation properties
        [ForeignKey("MaThuoc")]
        public virtual Thuoc? Thuoc { get; set; }

        [ForeignKey("MaDonThuoc")]
        public virtual DonThuoc? DonThuoc { get; set; }
    }
}

