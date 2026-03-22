using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<BenhVien> BenhViens { get; set; }
        public DbSet<ChuyenKhoa> ChuyenKhoas { get; set; }
        public DbSet<PhongKham> PhongKhams { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<NhanVienYTe> NhanVienYTes { get; set; }
        public DbSet<BacSi> BacSis { get; set; }
        public DbSet<KhoThuoc> KhoThuocs { get; set; }
        public DbSet<Thuoc> Thuocs { get; set; }
        public DbSet<KhoVacXin> KhoVacXins { get; set; }
        public DbSet<LoaiVacXin> LoaiVacXins { get; set; }
        public DbSet<VacXin> VacXins { get; set; }
        public DbSet<HoSoSucKhoe> HoSoSucKhoes { get; set; }
        public DbSet<LoaiKhamBenh> LoaiKhamBenhs { get; set; }
        public DbSet<DangKyLichKhamBenh> DangKyLichKhamBenhs { get; set; }
        public DbSet<PhieuKhamBenh> PhieuKhamBenhs { get; set; }
        public DbSet<KetQuaKham> KetQuaKhams { get; set; }
        public DbSet<LichSu> LichSus { get; set; }
        
        // Vaccination system
        public DbSet<DangKyLichTiem> DangKyLichTiems { get; set; }
        public DbSet<KhamLamSang> KhamLamSangs { get; set; }
        public DbSet<PhieuTiem> PhieuTiems { get; set; }
        public DbSet<KetQuaTiem> KetQuaTiems { get; set; }
        public DbSet<ToaThuoc> ToaThuocs { get; set; }
        public DbSet<DonThuoc> DonThuocs { get; set; }
        public DbSet<CT_DonThuoc> CT_DonThuocs { get; set; }
        public DbSet<PhuongThucThanhToan> PhuongThucThanhToans { get; set; }
        public DbSet<TrangThaiTT> TrangThaiTTs { get; set; }
        public DbSet<ThanhToan> ThanhToans { get; set; }
        public DbSet<ThongBao> ThongBaos { get; set; }
        public DbSet<PhanHoi> PhanHois { get; set; }
        public DbSet<BaoCao> BaoCaos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure composite key for CT_DonThuoc
            modelBuilder.Entity<CT_DonThuoc>()
                .HasKey(ct => new { ct.MaThuoc, ct.MaDonThuoc });

            // Configure 1-1 relationship between NguoiDung and TaiKhoan
            // MaND in TaiKhoan is Foreign Key referencing NguoiDung.MaND
            modelBuilder.Entity<TaiKhoan>()
                .HasOne(t => t.NguoiDung)
                .WithOne(n => n.TaiKhoan)
                .HasForeignKey<TaiKhoan>(t => t.MaND)
                .HasPrincipalKey<NguoiDung>(n => n.MaND)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure relationship between ApplicationUser and NguoiDung
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.NguoiDung)
                .WithMany()
                .HasForeignKey(u => u.MaND)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure relationship between ApplicationUser and BacSi
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.BacSi)
                .WithMany()
                .HasForeignKey(u => u.MaBS)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure relationship between ApplicationUser and NhanVienYTe
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.NhanVienYTe)
                .WithMany()
                .HasForeignKey(u => u.MaNV)
                .OnDelete(DeleteBehavior.NoAction);

            // Fix multiple cascade paths issue
            // PHIEUKHAMBENH has FK to both CHUYENKHOA (MaCK) and DANGKYLICHKHAMBENH (MaLichKB)
            // DANGKYLICHKHAMBENH also has FK to CHUYENKHOA (MaCK)
            // To avoid multiple cascade paths, set CHUYENKHOA -> PHIEUKHAMBENH to NoAction
            modelBuilder.Entity<PhieuKhamBenh>()
                .HasOne(p => p.ChuyenKhoa)
                .WithMany(c => c.PhieuKhamBenhs)
                .HasForeignKey(p => p.MaCK)
                .OnDelete(DeleteBehavior.NoAction);

            // Similar issue with PHIEUKHAMBENH -> PHONGKHAM
            // PHONGKHAM -> CHUYENKHOA, and PHIEUKHAMBENH -> CHUYENKHOA
            modelBuilder.Entity<PhieuKhamBenh>()
                .HasOne(p => p.PhongKhamEntity)
                .WithMany(pk => pk.PhieuKhamBenhs)
                .HasForeignKey(p => p.MaPK)
                .OnDelete(DeleteBehavior.NoAction);

            // PHIEUKHAMBENH -> NHANVIENYTE
            // NHANVIENYTE -> BENHVIEN, and other entities also reference BENHVIEN
            modelBuilder.Entity<PhieuKhamBenh>()
                .HasOne(p => p.NhanVienYTe)
                .WithMany(nv => nv.PhieuKhamBenhs)
                .HasForeignKey(p => p.MaNV)
                .OnDelete(DeleteBehavior.NoAction);

            // DANGKYLICHKHAMBENH -> CHUYENKHOA
            modelBuilder.Entity<DangKyLichKhamBenh>()
                .HasOne(d => d.ChuyenKhoa)
                .WithMany(c => c.DangKyLichKhamBenhs)
                .HasForeignKey(d => d.MaCK)
                .OnDelete(DeleteBehavior.NoAction);

            // DANGKYLICHKHAMBENH -> BACSI
            modelBuilder.Entity<DangKyLichKhamBenh>()
                .HasOne(d => d.BacSi)
                .WithMany()
                .HasForeignKey(d => d.MaBS)
                .OnDelete(DeleteBehavior.NoAction);

            // DANGKYLICHKHAMBENH -> BENHVIEN
            modelBuilder.Entity<DangKyLichKhamBenh>()
                .HasOne(d => d.BenhVien)
                .WithMany()
                .HasForeignKey(d => d.MaBV)
                .OnDelete(DeleteBehavior.NoAction);

            // Vaccination system relationships
            // DANGKYLICHTIEM -> HOSOSUCKHOE
            modelBuilder.Entity<DangKyLichTiem>()
                .HasOne(d => d.HoSoSucKhoe)
                .WithMany(h => h.DangKyLichTiems)
                .HasForeignKey(d => d.MaHS)
                .OnDelete(DeleteBehavior.NoAction);

            // DANGKYLICHTIEM -> LOAIVACXIN
            modelBuilder.Entity<DangKyLichTiem>()
                .HasOne(d => d.LoaiVacXin)
                .WithMany(l => l.DangKyLichTiems)
                .HasForeignKey(d => d.MaLoaiVX)
                .OnDelete(DeleteBehavior.NoAction);

            // KHAMLAMSANG -> DANGKYLICHTIEM (1-1)
            modelBuilder.Entity<KhamLamSang>()
                .HasOne(k => k.DangKyLichTiem)
                .WithOne(d => d.KhamLamSang)
                .HasForeignKey<KhamLamSang>(k => k.MaLichTiem)
                .OnDelete(DeleteBehavior.NoAction);

            // KHAMLAMSANG -> BACSI
            modelBuilder.Entity<KhamLamSang>()
                .HasOne(k => k.BacSi)
                .WithMany()
                .HasForeignKey(k => k.MaBS)
                .OnDelete(DeleteBehavior.NoAction);

            // KHAMLAMSANG -> PHONGKHAM
            modelBuilder.Entity<KhamLamSang>()
                .HasOne(k => k.PhongKham)
                .WithMany()
                .HasForeignKey(k => k.MaPK)
                .OnDelete(DeleteBehavior.NoAction);

            // PHIEUTIEM -> KHAMLAMSANG
            modelBuilder.Entity<PhieuTiem>()
                .HasOne(p => p.KhamLamSang)
                .WithMany(k => k.PhieuTiems)
                .HasForeignKey(p => p.MaKLS)
                .OnDelete(DeleteBehavior.NoAction);

            // PHIEUTIEM -> PHONGKHAM (phòng tiêm)
            modelBuilder.Entity<PhieuTiem>()
                .HasOne(p => p.PhongKham)
                .WithMany()
                .HasForeignKey(p => p.MaPK)
                .OnDelete(DeleteBehavior.NoAction);

            // PHIEUTIEM -> VACXIN
            modelBuilder.Entity<PhieuTiem>()
                .HasOne(p => p.VacXin)
                .WithMany()
                .HasForeignKey(p => p.MaVacXin)
                .OnDelete(DeleteBehavior.NoAction);

            // PHIEUTIEM -> THANHTOAN
            modelBuilder.Entity<PhieuTiem>()
                .HasOne(p => p.ThanhToan)
                .WithMany()
                .HasForeignKey(p => p.MaThanhToan)
                .OnDelete(DeleteBehavior.SetNull);

            // KETQUATIEM -> PHIEUTIEM (1-1)
            modelBuilder.Entity<KetQuaTiem>()
                .HasOne(k => k.PhieuTiem)
                .WithOne(p => p.KetQuaTiem)
                .HasForeignKey<KetQuaTiem>(k => k.MaPhieuTiem)
                .OnDelete(DeleteBehavior.NoAction);

            // KETQUATIEM -> NHANVIENYTE (liên kết qua MaNV)
            modelBuilder.Entity<KetQuaTiem>()
                .HasOne(k => k.NhanVienYTe)
                .WithMany(nv => nv.KetQuaTiems)
                .HasForeignKey(k => k.MaNV)
                .OnDelete(DeleteBehavior.NoAction);

            // KETQUAKHAM -> BACSI
            modelBuilder.Entity<KetQuaKham>()
                .HasOne(k => k.BacSi)
                .WithMany(bs => bs.KetQuaKhams)
                .HasForeignKey(k => k.MaBS)
                .OnDelete(DeleteBehavior.NoAction);

            // Fix multiple cascade paths: DONTHUOC has FK to both TOATHUOC and KETQUAKHAM
            // TOATHUOC also has FK to KETQUAKHAM
            // When deleting KETQUAKHAM, there are 2 paths to DONTHUOC
            // Set DONTHUOC -> TOATHUOC to NoAction
            modelBuilder.Entity<DonThuoc>()
                .HasOne(d => d.ToaThuoc)
                .WithMany(t => t.DonThuocs)
                .HasForeignKey(d => d.MaToaThuoc)
                .OnDelete(DeleteBehavior.NoAction);

            // Also set DONTHUOC -> KETQUAKHAM to NoAction to be safe
            modelBuilder.Entity<DonThuoc>()
                .HasOne(d => d.KetQuaKham)
                .WithMany(k => k.DonThuocs)
                .HasForeignKey(d => d.MaKQKham)
                .OnDelete(DeleteBehavior.NoAction);

            // TOATHUOC -> KETQUAKHAM
            modelBuilder.Entity<ToaThuoc>()
                .HasOne(t => t.KetQuaKham)
                .WithMany(k => k.ToaThuocs)
                .HasForeignKey(t => t.MaKQKham)
                .OnDelete(DeleteBehavior.NoAction);

            // TOATHUOC -> THANHTOAN
            modelBuilder.Entity<ToaThuoc>()
                .HasOne(t => t.ThanhToan)
                .WithMany()
                .HasForeignKey(t => t.MaTT)
                .OnDelete(DeleteBehavior.SetNull);

            // PHANHOI -> NGUOIDUNG (người gửi phản hồi)
            modelBuilder.Entity<PhanHoi>()
                .HasOne(p => p.NguoiDung)
                .WithMany(n => n.PhanHois)
                .HasForeignKey(p => p.MaND)
                .OnDelete(DeleteBehavior.NoAction);

            // PHANHOI -> NGUOIDUNG (người trả lời - admin)
            modelBuilder.Entity<PhanHoi>()
                .HasOne(p => p.NguoiDungTraLoi)
                .WithMany()
                .HasForeignKey(p => p.MaNDTraLoi)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

