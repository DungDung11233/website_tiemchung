using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    [Table("LOAIKHAMBENH")]
    public class LoaiKhamBenh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MaLoaiKham")]
        public int MaLoaiKham { get; set; }

        [Column("KhamTheoLichHen", TypeName = "bit")]
        public bool? KhamTheoLichHen { get; set; }

        [Column("KhamTheoChuyenKhoa", TypeName = "bit")]
        public bool? KhamTheoChuyenKhoa { get; set; }

        [Column("KhamTheoNgay", TypeName = "bit")]
        public bool? KhamTheoNgay { get; set; }

        // Navigation properties
        public virtual ICollection<DangKyLichKhamBenh> DangKyLichKhamBenhs { get; set; } = new List<DangKyLichKhamBenh>();
    }
}

