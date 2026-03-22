using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnChuyenNganh.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Link to existing NguoiDung table
        public int? MaND { get; set; }

        [ForeignKey("MaND")]
        public virtual NguoiDung? NguoiDung { get; set; }

        // Link to BacSi table
        public int? MaBS { get; set; }

        [ForeignKey("MaBS")]
        public virtual BacSi? BacSi { get; set; }

        // Link to NhanVienYTe table
        public int? MaNV { get; set; }

        [ForeignKey("MaNV")]
        public virtual NhanVienYTe? NhanVienYTe { get; set; }
    }
}

