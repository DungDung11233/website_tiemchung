using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAnChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class AddVaccineAndNotificationColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BENHVIEN",
                columns: table => new
                {
                    MaBV = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenBV = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SDT = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BENHVIEN", x => x.MaBV);
                });

            migrationBuilder.CreateTable(
                name: "LOAIKHAMBENH",
                columns: table => new
                {
                    MaLoaiKham = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KhamTheoLichHen = table.Column<bool>(type: "bit", nullable: true),
                    KhamTheoChuyenKhoa = table.Column<bool>(type: "bit", nullable: true),
                    KhamTheoNgay = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LOAIKHAMBENH", x => x.MaLoaiKham);
                });

            migrationBuilder.CreateTable(
                name: "LOAIVACXIN",
                columns: table => new
                {
                    MaLoaiVX = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiVX = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Gia = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LOAIVACXIN", x => x.MaLoaiVX);
                });

            migrationBuilder.CreateTable(
                name: "NGUOIDUNG",
                columns: table => new
                {
                    MaND = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioiTinh = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SDT = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NGUOIDUNG", x => x.MaND);
                });

            migrationBuilder.CreateTable(
                name: "PHUONGTHUCTHANHTOAN",
                columns: table => new
                {
                    MaPTTT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenPTTT = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    MoMoPartnerCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MoMoAccessKey = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    MoMoSecretKey = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CODDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PHUONGTHUCTHANHTOAN", x => x.MaPTTT);
                });

            migrationBuilder.CreateTable(
                name: "TRANGTHAITT",
                columns: table => new
                {
                    MaTrangThaiTT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTrangThaiTT = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANGTHAITT", x => x.MaTrangThaiTT);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CHUYENKHOA",
                columns: table => new
                {
                    MaCK = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCK = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaBV = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHUYENKHOA", x => x.MaCK);
                    table.ForeignKey(
                        name: "FK_CHUYENKHOA_BENHVIEN_MaBV",
                        column: x => x.MaBV,
                        principalTable: "BENHVIEN",
                        principalColumn: "MaBV",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KHO_THUOC",
                columns: table => new
                {
                    MaKhoThuoc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKho = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    MaBV = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KHO_THUOC", x => x.MaKhoThuoc);
                    table.ForeignKey(
                        name: "FK_KHO_THUOC_BENHVIEN_MaBV",
                        column: x => x.MaBV,
                        principalTable: "BENHVIEN",
                        principalColumn: "MaBV",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KHO_VACXIN",
                columns: table => new
                {
                    MaKhoVX = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhoVX = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    MaBV = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KHO_VACXIN", x => x.MaKhoVX);
                    table.ForeignKey(
                        name: "FK_KHO_VACXIN_BENHVIEN_MaBV",
                        column: x => x.MaBV,
                        principalTable: "BENHVIEN",
                        principalColumn: "MaBV",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NHANVIENYTE",
                columns: table => new
                {
                    MaNV = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNV = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ChucVu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MaBV = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NHANVIENYTE", x => x.MaNV);
                    table.ForeignKey(
                        name: "FK_NHANVIENYTE_BENHVIEN_MaBV",
                        column: x => x.MaBV,
                        principalTable: "BENHVIEN",
                        principalColumn: "MaBV",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HOSOSUCKHOE",
                columns: table => new
                {
                    MaHS = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioiTinh = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SDT = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SoCCCD = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    MoiQuanHe = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ChieuCao = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    CanNang = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    BenhNen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NhomMau = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    DiUng = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaND = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HOSOSUCKHOE", x => x.MaHS);
                    table.ForeignKey(
                        name: "FK_HOSOSUCKHOE_NGUOIDUNG_MaND",
                        column: x => x.MaND,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "MaND",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PHANHOI",
                columns: table => new
                {
                    MaPH = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayPH = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DanhGia = table.Column<int>(type: "int", nullable: true),
                    MaND = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PHANHOI", x => x.MaPH);
                    table.ForeignKey(
                        name: "FK_PHANHOI_NGUOIDUNG_MaND",
                        column: x => x.MaND,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "MaND",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TAIKHOAN",
                columns: table => new
                {
                    MaTK = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDangNhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Quyen = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MaND = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TAIKHOAN", x => x.MaTK);
                    table.ForeignKey(
                        name: "FK_TAIKHOAN_NGUOIDUNG_MaND",
                        column: x => x.MaND,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "MaND",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BACSI",
                columns: table => new
                {
                    MaBS = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenBS = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SDT = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    KinhNghiemLamViec = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaCK = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BACSI", x => x.MaBS);
                    table.ForeignKey(
                        name: "FK_BACSI_CHUYENKHOA_MaCK",
                        column: x => x.MaCK,
                        principalTable: "CHUYENKHOA",
                        principalColumn: "MaCK",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PHONGKHAM",
                columns: table => new
                {
                    MaPK = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenPK = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    MaCK = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PHONGKHAM", x => x.MaPK);
                    table.ForeignKey(
                        name: "FK_PHONGKHAM_CHUYENKHOA_MaCK",
                        column: x => x.MaCK,
                        principalTable: "CHUYENKHOA",
                        principalColumn: "MaCK",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "THUOC",
                columns: table => new
                {
                    MaThuoc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenThuoc = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DonVi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Gia = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SoLuong = table.Column<int>(type: "int", nullable: true),
                    MaKhoThuoc = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_THUOC", x => x.MaThuoc);
                    table.ForeignKey(
                        name: "FK_THUOC_KHO_THUOC_MaKhoThuoc",
                        column: x => x.MaKhoThuoc,
                        principalTable: "KHO_THUOC",
                        principalColumn: "MaKhoThuoc",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BAOCAO",
                columns: table => new
                {
                    MaBC = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaBV = table.Column<int>(type: "int", nullable: false),
                    NhanVienYTeMaNV = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BAOCAO", x => x.MaBC);
                    table.ForeignKey(
                        name: "FK_BAOCAO_BENHVIEN_MaBV",
                        column: x => x.MaBV,
                        principalTable: "BENHVIEN",
                        principalColumn: "MaBV",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BAOCAO_NHANVIENYTE_NhanVienYTeMaNV",
                        column: x => x.NhanVienYTeMaNV,
                        principalTable: "NHANVIENYTE",
                        principalColumn: "MaNV");
                });

            migrationBuilder.CreateTable(
                name: "DANGKYLICHTIEM",
                columns: table => new
                {
                    MaLichTiem = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayTiem = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiGianTiem = table.Column<TimeSpan>(type: "time", nullable: true),
                    MaLoaiVX = table.Column<int>(type: "int", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaHS = table.Column<int>(type: "int", nullable: false),
                    HoSoSucKhoeMaHS = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DANGKYLICHTIEM", x => x.MaLichTiem);
                    table.ForeignKey(
                        name: "FK_DANGKYLICHTIEM_HOSOSUCKHOE_HoSoSucKhoeMaHS",
                        column: x => x.HoSoSucKhoeMaHS,
                        principalTable: "HOSOSUCKHOE",
                        principalColumn: "MaHS");
                    table.ForeignKey(
                        name: "FK_DANGKYLICHTIEM_HOSOSUCKHOE_MaHS",
                        column: x => x.MaHS,
                        principalTable: "HOSOSUCKHOE",
                        principalColumn: "MaHS");
                    table.ForeignKey(
                        name: "FK_DANGKYLICHTIEM_LOAIVACXIN_MaLoaiVX",
                        column: x => x.MaLoaiVX,
                        principalTable: "LOAIVACXIN",
                        principalColumn: "MaLoaiVX");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaND = table.Column<int>(type: "int", nullable: true),
                    MaBS = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_BACSI_MaBS",
                        column: x => x.MaBS,
                        principalTable: "BACSI",
                        principalColumn: "MaBS",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_NGUOIDUNG_MaND",
                        column: x => x.MaND,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "MaND",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "DANGKYLICHKHAMBENH",
                columns: table => new
                {
                    MaLichKB = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayKham = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioKham = table.Column<TimeSpan>(type: "time", nullable: true),
                    CaKham = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TrieuChung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LyDoKham = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BookingCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MaHS = table.Column<int>(type: "int", nullable: false),
                    MaLoaiKham = table.Column<int>(type: "int", nullable: false),
                    MaCK = table.Column<int>(type: "int", nullable: false),
                    MaBS = table.Column<int>(type: "int", nullable: true),
                    MaBV = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DANGKYLICHKHAMBENH", x => x.MaLichKB);
                    table.ForeignKey(
                        name: "FK_DANGKYLICHKHAMBENH_BACSI_MaBS",
                        column: x => x.MaBS,
                        principalTable: "BACSI",
                        principalColumn: "MaBS");
                    table.ForeignKey(
                        name: "FK_DANGKYLICHKHAMBENH_BENHVIEN_MaBV",
                        column: x => x.MaBV,
                        principalTable: "BENHVIEN",
                        principalColumn: "MaBV");
                    table.ForeignKey(
                        name: "FK_DANGKYLICHKHAMBENH_CHUYENKHOA_MaCK",
                        column: x => x.MaCK,
                        principalTable: "CHUYENKHOA",
                        principalColumn: "MaCK");
                    table.ForeignKey(
                        name: "FK_DANGKYLICHKHAMBENH_HOSOSUCKHOE_MaHS",
                        column: x => x.MaHS,
                        principalTable: "HOSOSUCKHOE",
                        principalColumn: "MaHS",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DANGKYLICHKHAMBENH_LOAIKHAMBENH_MaLoaiKham",
                        column: x => x.MaLoaiKham,
                        principalTable: "LOAIKHAMBENH",
                        principalColumn: "MaLoaiKham",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KHAMLAMSANG",
                columns: table => new
                {
                    MaKLS = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaLichTiem = table.Column<int>(type: "int", nullable: false),
                    SoThuTuKham = table.Column<int>(type: "int", nullable: true),
                    ThoiGianKhamDuKien = table.Column<TimeSpan>(type: "time", nullable: true),
                    NgayKham = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrieuChung = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    HuyetAp = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ThanNhiet = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    ChiSoMach = table.Column<int>(type: "int", nullable: true),
                    ChieuCao = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    CanNang = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    KetLuanSoBo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LyDoTamHoan = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaBS = table.Column<int>(type: "int", nullable: true),
                    MaPK = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BacSiMaBS = table.Column<int>(type: "int", nullable: true),
                    PhongKhamMaPK = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KHAMLAMSANG", x => x.MaKLS);
                    table.ForeignKey(
                        name: "FK_KHAMLAMSANG_BACSI_BacSiMaBS",
                        column: x => x.BacSiMaBS,
                        principalTable: "BACSI",
                        principalColumn: "MaBS");
                    table.ForeignKey(
                        name: "FK_KHAMLAMSANG_BACSI_MaBS",
                        column: x => x.MaBS,
                        principalTable: "BACSI",
                        principalColumn: "MaBS");
                    table.ForeignKey(
                        name: "FK_KHAMLAMSANG_DANGKYLICHTIEM_MaLichTiem",
                        column: x => x.MaLichTiem,
                        principalTable: "DANGKYLICHTIEM",
                        principalColumn: "MaLichTiem");
                    table.ForeignKey(
                        name: "FK_KHAMLAMSANG_PHONGKHAM_MaPK",
                        column: x => x.MaPK,
                        principalTable: "PHONGKHAM",
                        principalColumn: "MaPK");
                    table.ForeignKey(
                        name: "FK_KHAMLAMSANG_PHONGKHAM_PhongKhamMaPK",
                        column: x => x.PhongKhamMaPK,
                        principalTable: "PHONGKHAM",
                        principalColumn: "MaPK");
                });

            migrationBuilder.CreateTable(
                name: "VACXIN",
                columns: table => new
                {
                    MaVX = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVX = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ThanhPhan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    SoLo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HSD = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gia = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaLoaiVX = table.Column<int>(type: "int", nullable: false),
                    MaKhoVX = table.Column<int>(type: "int", nullable: false),
                    MaLichTiem = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VACXIN", x => x.MaVX);
                    table.ForeignKey(
                        name: "FK_VACXIN_DANGKYLICHTIEM_MaLichTiem",
                        column: x => x.MaLichTiem,
                        principalTable: "DANGKYLICHTIEM",
                        principalColumn: "MaLichTiem");
                    table.ForeignKey(
                        name: "FK_VACXIN_KHO_VACXIN_MaKhoVX",
                        column: x => x.MaKhoVX,
                        principalTable: "KHO_VACXIN",
                        principalColumn: "MaKhoVX",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VACXIN_LOAIVACXIN_MaLoaiVX",
                        column: x => x.MaLoaiVX,
                        principalTable: "LOAIVACXIN",
                        principalColumn: "MaLoaiVX",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CT_DONTHUOC",
                columns: table => new
                {
                    MaThuoc = table.Column<int>(type: "int", nullable: false),
                    MaDonThuoc = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: true),
                    LieuDung = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_DONTHUOC", x => new { x.MaThuoc, x.MaDonThuoc });
                    table.ForeignKey(
                        name: "FK_CT_DONTHUOC_THUOC_MaThuoc",
                        column: x => x.MaThuoc,
                        principalTable: "THUOC",
                        principalColumn: "MaThuoc",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DONTHUOC",
                columns: table => new
                {
                    MaDonThuoc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDonThuoc = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgayKeToa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaToaThuoc = table.Column<int>(type: "int", nullable: false),
                    MaKQKham = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DONTHUOC", x => x.MaDonThuoc);
                });

            migrationBuilder.CreateTable(
                name: "KETQUAKHAM",
                columns: table => new
                {
                    MaKQKham = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChuanDoan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KetQua = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaBS = table.Column<int>(type: "int", nullable: false),
                    MaPhieuKham = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KETQUAKHAM", x => x.MaKQKham);
                    table.ForeignKey(
                        name: "FK_KETQUAKHAM_BACSI_MaBS",
                        column: x => x.MaBS,
                        principalTable: "BACSI",
                        principalColumn: "MaBS");
                });

            migrationBuilder.CreateTable(
                name: "KETQUATIEM",
                columns: table => new
                {
                    MaKQTiem = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuTiem = table.Column<int>(type: "int", nullable: false),
                    MaNhanVienYTe = table.Column<int>(type: "int", nullable: true),
                    NgayTiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ViTriTiem = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MuiThu = table.Column<int>(type: "int", nullable: true),
                    PhanUng = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NgayHenTiemTiep = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KETQUATIEM", x => x.MaKQTiem);
                    table.ForeignKey(
                        name: "FK_KETQUATIEM_NHANVIENYTE_MaNhanVienYTe",
                        column: x => x.MaNhanVienYTe,
                        principalTable: "NHANVIENYTE",
                        principalColumn: "MaNV");
                });

            migrationBuilder.CreateTable(
                name: "THONGBAO",
                columns: table => new
                {
                    MaTB = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TieuDe = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaND = table.Column<int>(type: "int", nullable: false),
                    MaKQ = table.Column<int>(type: "int", nullable: true),
                    MaKQKham = table.Column<int>(type: "int", nullable: true),
                    DaDoc = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_THONGBAO", x => x.MaTB);
                    table.ForeignKey(
                        name: "FK_THONGBAO_KETQUAKHAM_MaKQKham",
                        column: x => x.MaKQKham,
                        principalTable: "KETQUAKHAM",
                        principalColumn: "MaKQKham");
                    table.ForeignKey(
                        name: "FK_THONGBAO_KETQUATIEM_MaKQ",
                        column: x => x.MaKQ,
                        principalTable: "KETQUATIEM",
                        principalColumn: "MaKQTiem");
                    table.ForeignKey(
                        name: "FK_THONGBAO_NGUOIDUNG_MaND",
                        column: x => x.MaND,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "MaND",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LICHSU",
                columns: table => new
                {
                    MaLS = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayKham = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenBenhVien = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TenChuyenKhoa = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TenBacSi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ChuanDoan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KetQua = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrieuChung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LyDoKham = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaPhieuKham = table.Column<int>(type: "int", nullable: true),
                    MaKQKham = table.Column<int>(type: "int", nullable: true),
                    MaND = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LICHSU", x => x.MaLS);
                    table.ForeignKey(
                        name: "FK_LICHSU_KETQUAKHAM_MaKQKham",
                        column: x => x.MaKQKham,
                        principalTable: "KETQUAKHAM",
                        principalColumn: "MaKQKham");
                    table.ForeignKey(
                        name: "FK_LICHSU_NGUOIDUNG_MaND",
                        column: x => x.MaND,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "MaND",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PHIEUKHAMBENH",
                columns: table => new
                {
                    MaPhieuKham = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HinhThucKham = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NgayKham = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KhoaKham = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PhongKham = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    SoThuTuKham = table.Column<int>(type: "int", nullable: true),
                    TGKhamDuKien = table.Column<TimeSpan>(type: "time", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MaLichKB = table.Column<int>(type: "int", nullable: false),
                    MaPK = table.Column<int>(type: "int", nullable: false),
                    MaCK = table.Column<int>(type: "int", nullable: false),
                    MaNV = table.Column<int>(type: "int", nullable: false),
                    MaTT = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PHIEUKHAMBENH", x => x.MaPhieuKham);
                    table.ForeignKey(
                        name: "FK_PHIEUKHAMBENH_CHUYENKHOA_MaCK",
                        column: x => x.MaCK,
                        principalTable: "CHUYENKHOA",
                        principalColumn: "MaCK");
                    table.ForeignKey(
                        name: "FK_PHIEUKHAMBENH_DANGKYLICHKHAMBENH_MaLichKB",
                        column: x => x.MaLichKB,
                        principalTable: "DANGKYLICHKHAMBENH",
                        principalColumn: "MaLichKB",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PHIEUKHAMBENH_NHANVIENYTE_MaNV",
                        column: x => x.MaNV,
                        principalTable: "NHANVIENYTE",
                        principalColumn: "MaNV");
                    table.ForeignKey(
                        name: "FK_PHIEUKHAMBENH_PHONGKHAM_MaPK",
                        column: x => x.MaPK,
                        principalTable: "PHONGKHAM",
                        principalColumn: "MaPK");
                });

            migrationBuilder.CreateTable(
                name: "PHIEUTIEM",
                columns: table => new
                {
                    MaPhieuTiem = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKLS = table.Column<int>(type: "int", nullable: false),
                    MaPK = table.Column<int>(type: "int", nullable: true),
                    SoThuTuTiem = table.Column<int>(type: "int", nullable: true),
                    NgayTiem = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiGianTiemDuKien = table.Column<TimeSpan>(type: "time", nullable: true),
                    MuiTiem = table.Column<int>(type: "int", nullable: true),
                    LieuLuong = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MaVacXin = table.Column<int>(type: "int", nullable: true),
                    SoLo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HanSuDung = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GiaTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TrangThaiThanhToan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaThanhToan = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NhanVienYTeMaNV = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PHIEUTIEM", x => x.MaPhieuTiem);
                    table.ForeignKey(
                        name: "FK_PHIEUTIEM_KHAMLAMSANG_MaKLS",
                        column: x => x.MaKLS,
                        principalTable: "KHAMLAMSANG",
                        principalColumn: "MaKLS");
                    table.ForeignKey(
                        name: "FK_PHIEUTIEM_NHANVIENYTE_NhanVienYTeMaNV",
                        column: x => x.NhanVienYTeMaNV,
                        principalTable: "NHANVIENYTE",
                        principalColumn: "MaNV");
                    table.ForeignKey(
                        name: "FK_PHIEUTIEM_PHONGKHAM_MaPK",
                        column: x => x.MaPK,
                        principalTable: "PHONGKHAM",
                        principalColumn: "MaPK");
                    table.ForeignKey(
                        name: "FK_PHIEUTIEM_VACXIN_MaVacXin",
                        column: x => x.MaVacXin,
                        principalTable: "VACXIN",
                        principalColumn: "MaVX");
                });

            migrationBuilder.CreateTable(
                name: "THANHTOAN",
                columns: table => new
                {
                    MaTT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NgayTT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaTrangThaiTT = table.Column<int>(type: "int", nullable: false),
                    MaPTTT = table.Column<int>(type: "int", nullable: false),
                    MaPhieuTiem = table.Column<int>(type: "int", nullable: true),
                    MaPhieuKham = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_THANHTOAN", x => x.MaTT);
                    table.ForeignKey(
                        name: "FK_THANHTOAN_PHIEUKHAMBENH_MaPhieuKham",
                        column: x => x.MaPhieuKham,
                        principalTable: "PHIEUKHAMBENH",
                        principalColumn: "MaPhieuKham");
                    table.ForeignKey(
                        name: "FK_THANHTOAN_PHIEUTIEM_MaPhieuTiem",
                        column: x => x.MaPhieuTiem,
                        principalTable: "PHIEUTIEM",
                        principalColumn: "MaPhieuTiem");
                    table.ForeignKey(
                        name: "FK_THANHTOAN_PHUONGTHUCTHANHTOAN_MaPTTT",
                        column: x => x.MaPTTT,
                        principalTable: "PHUONGTHUCTHANHTOAN",
                        principalColumn: "MaPTTT",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_THANHTOAN_TRANGTHAITT_MaTrangThaiTT",
                        column: x => x.MaTrangThaiTT,
                        principalTable: "TRANGTHAITT",
                        principalColumn: "MaTrangThaiTT",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TOATHUOC",
                columns: table => new
                {
                    MaToaThuoc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenToaThuoc = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgayInToa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaKQKham = table.Column<int>(type: "int", nullable: false),
                    MaTT = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TOATHUOC", x => x.MaToaThuoc);
                    table.ForeignKey(
                        name: "FK_TOATHUOC_KETQUAKHAM_MaKQKham",
                        column: x => x.MaKQKham,
                        principalTable: "KETQUAKHAM",
                        principalColumn: "MaKQKham");
                    table.ForeignKey(
                        name: "FK_TOATHUOC_THANHTOAN_MaTT",
                        column: x => x.MaTT,
                        principalTable: "THANHTOAN",
                        principalColumn: "MaTT",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_MaBS",
                table: "AspNetUsers",
                column: "MaBS");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_MaND",
                table: "AspNetUsers",
                column: "MaND");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BACSI_MaCK",
                table: "BACSI",
                column: "MaCK");

            migrationBuilder.CreateIndex(
                name: "IX_BAOCAO_MaBV",
                table: "BAOCAO",
                column: "MaBV");

            migrationBuilder.CreateIndex(
                name: "IX_BAOCAO_NhanVienYTeMaNV",
                table: "BAOCAO",
                column: "NhanVienYTeMaNV");

            migrationBuilder.CreateIndex(
                name: "IX_CHUYENKHOA_MaBV",
                table: "CHUYENKHOA",
                column: "MaBV");

            migrationBuilder.CreateIndex(
                name: "IX_CT_DONTHUOC_MaDonThuoc",
                table: "CT_DONTHUOC",
                column: "MaDonThuoc");

            migrationBuilder.CreateIndex(
                name: "IX_DANGKYLICHKHAMBENH_MaBS",
                table: "DANGKYLICHKHAMBENH",
                column: "MaBS");

            migrationBuilder.CreateIndex(
                name: "IX_DANGKYLICHKHAMBENH_MaBV",
                table: "DANGKYLICHKHAMBENH",
                column: "MaBV");

            migrationBuilder.CreateIndex(
                name: "IX_DANGKYLICHKHAMBENH_MaCK",
                table: "DANGKYLICHKHAMBENH",
                column: "MaCK");

            migrationBuilder.CreateIndex(
                name: "IX_DANGKYLICHKHAMBENH_MaHS",
                table: "DANGKYLICHKHAMBENH",
                column: "MaHS");

            migrationBuilder.CreateIndex(
                name: "IX_DANGKYLICHKHAMBENH_MaLoaiKham",
                table: "DANGKYLICHKHAMBENH",
                column: "MaLoaiKham");

            migrationBuilder.CreateIndex(
                name: "IX_DANGKYLICHTIEM_HoSoSucKhoeMaHS",
                table: "DANGKYLICHTIEM",
                column: "HoSoSucKhoeMaHS");

            migrationBuilder.CreateIndex(
                name: "IX_DANGKYLICHTIEM_MaHS",
                table: "DANGKYLICHTIEM",
                column: "MaHS");

            migrationBuilder.CreateIndex(
                name: "IX_DANGKYLICHTIEM_MaLoaiVX",
                table: "DANGKYLICHTIEM",
                column: "MaLoaiVX");

            migrationBuilder.CreateIndex(
                name: "IX_DONTHUOC_MaKQKham",
                table: "DONTHUOC",
                column: "MaKQKham");

            migrationBuilder.CreateIndex(
                name: "IX_DONTHUOC_MaToaThuoc",
                table: "DONTHUOC",
                column: "MaToaThuoc");

            migrationBuilder.CreateIndex(
                name: "IX_HOSOSUCKHOE_MaND",
                table: "HOSOSUCKHOE",
                column: "MaND");

            migrationBuilder.CreateIndex(
                name: "IX_KETQUAKHAM_MaBS",
                table: "KETQUAKHAM",
                column: "MaBS");

            migrationBuilder.CreateIndex(
                name: "IX_KETQUAKHAM_MaPhieuKham",
                table: "KETQUAKHAM",
                column: "MaPhieuKham");

            migrationBuilder.CreateIndex(
                name: "IX_KETQUATIEM_MaNhanVienYTe",
                table: "KETQUATIEM",
                column: "MaNhanVienYTe");

            migrationBuilder.CreateIndex(
                name: "IX_KETQUATIEM_MaPhieuTiem",
                table: "KETQUATIEM",
                column: "MaPhieuTiem",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KHAMLAMSANG_BacSiMaBS",
                table: "KHAMLAMSANG",
                column: "BacSiMaBS");

            migrationBuilder.CreateIndex(
                name: "IX_KHAMLAMSANG_MaBS",
                table: "KHAMLAMSANG",
                column: "MaBS");

            migrationBuilder.CreateIndex(
                name: "IX_KHAMLAMSANG_MaLichTiem",
                table: "KHAMLAMSANG",
                column: "MaLichTiem",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KHAMLAMSANG_MaPK",
                table: "KHAMLAMSANG",
                column: "MaPK");

            migrationBuilder.CreateIndex(
                name: "IX_KHAMLAMSANG_PhongKhamMaPK",
                table: "KHAMLAMSANG",
                column: "PhongKhamMaPK");

            migrationBuilder.CreateIndex(
                name: "IX_KHO_THUOC_MaBV",
                table: "KHO_THUOC",
                column: "MaBV");

            migrationBuilder.CreateIndex(
                name: "IX_KHO_VACXIN_MaBV",
                table: "KHO_VACXIN",
                column: "MaBV");

            migrationBuilder.CreateIndex(
                name: "IX_LICHSU_MaKQKham",
                table: "LICHSU",
                column: "MaKQKham");

            migrationBuilder.CreateIndex(
                name: "IX_LICHSU_MaND",
                table: "LICHSU",
                column: "MaND");

            migrationBuilder.CreateIndex(
                name: "IX_LICHSU_MaPhieuKham",
                table: "LICHSU",
                column: "MaPhieuKham");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIENYTE_MaBV",
                table: "NHANVIENYTE",
                column: "MaBV");

            migrationBuilder.CreateIndex(
                name: "IX_PHANHOI_MaND",
                table: "PHANHOI",
                column: "MaND");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUKHAMBENH_MaCK",
                table: "PHIEUKHAMBENH",
                column: "MaCK");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUKHAMBENH_MaLichKB",
                table: "PHIEUKHAMBENH",
                column: "MaLichKB");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUKHAMBENH_MaNV",
                table: "PHIEUKHAMBENH",
                column: "MaNV");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUKHAMBENH_MaPK",
                table: "PHIEUKHAMBENH",
                column: "MaPK");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUKHAMBENH_MaTT",
                table: "PHIEUKHAMBENH",
                column: "MaTT");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUTIEM_MaKLS",
                table: "PHIEUTIEM",
                column: "MaKLS");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUTIEM_MaPK",
                table: "PHIEUTIEM",
                column: "MaPK");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUTIEM_MaThanhToan",
                table: "PHIEUTIEM",
                column: "MaThanhToan");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUTIEM_MaVacXin",
                table: "PHIEUTIEM",
                column: "MaVacXin");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUTIEM_NhanVienYTeMaNV",
                table: "PHIEUTIEM",
                column: "NhanVienYTeMaNV");

            migrationBuilder.CreateIndex(
                name: "IX_PHONGKHAM_MaCK",
                table: "PHONGKHAM",
                column: "MaCK");

            migrationBuilder.CreateIndex(
                name: "IX_TAIKHOAN_MaND",
                table: "TAIKHOAN",
                column: "MaND",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_THANHTOAN_MaPhieuKham",
                table: "THANHTOAN",
                column: "MaPhieuKham");

            migrationBuilder.CreateIndex(
                name: "IX_THANHTOAN_MaPhieuTiem",
                table: "THANHTOAN",
                column: "MaPhieuTiem");

            migrationBuilder.CreateIndex(
                name: "IX_THANHTOAN_MaPTTT",
                table: "THANHTOAN",
                column: "MaPTTT");

            migrationBuilder.CreateIndex(
                name: "IX_THANHTOAN_MaTrangThaiTT",
                table: "THANHTOAN",
                column: "MaTrangThaiTT");

            migrationBuilder.CreateIndex(
                name: "IX_THONGBAO_MaKQ",
                table: "THONGBAO",
                column: "MaKQ");

            migrationBuilder.CreateIndex(
                name: "IX_THONGBAO_MaKQKham",
                table: "THONGBAO",
                column: "MaKQKham");

            migrationBuilder.CreateIndex(
                name: "IX_THONGBAO_MaND",
                table: "THONGBAO",
                column: "MaND");

            migrationBuilder.CreateIndex(
                name: "IX_THUOC_MaKhoThuoc",
                table: "THUOC",
                column: "MaKhoThuoc");

            migrationBuilder.CreateIndex(
                name: "IX_TOATHUOC_MaKQKham",
                table: "TOATHUOC",
                column: "MaKQKham");

            migrationBuilder.CreateIndex(
                name: "IX_TOATHUOC_MaTT",
                table: "TOATHUOC",
                column: "MaTT");

            migrationBuilder.CreateIndex(
                name: "IX_VACXIN_MaKhoVX",
                table: "VACXIN",
                column: "MaKhoVX");

            migrationBuilder.CreateIndex(
                name: "IX_VACXIN_MaLichTiem",
                table: "VACXIN",
                column: "MaLichTiem");

            migrationBuilder.CreateIndex(
                name: "IX_VACXIN_MaLoaiVX",
                table: "VACXIN",
                column: "MaLoaiVX");

            migrationBuilder.AddForeignKey(
                name: "FK_CT_DONTHUOC_DONTHUOC_MaDonThuoc",
                table: "CT_DONTHUOC",
                column: "MaDonThuoc",
                principalTable: "DONTHUOC",
                principalColumn: "MaDonThuoc",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DONTHUOC_KETQUAKHAM_MaKQKham",
                table: "DONTHUOC",
                column: "MaKQKham",
                principalTable: "KETQUAKHAM",
                principalColumn: "MaKQKham");

            migrationBuilder.AddForeignKey(
                name: "FK_DONTHUOC_TOATHUOC_MaToaThuoc",
                table: "DONTHUOC",
                column: "MaToaThuoc",
                principalTable: "TOATHUOC",
                principalColumn: "MaToaThuoc");

            migrationBuilder.AddForeignKey(
                name: "FK_KETQUAKHAM_PHIEUKHAMBENH_MaPhieuKham",
                table: "KETQUAKHAM",
                column: "MaPhieuKham",
                principalTable: "PHIEUKHAMBENH",
                principalColumn: "MaPhieuKham",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KETQUATIEM_PHIEUTIEM_MaPhieuTiem",
                table: "KETQUATIEM",
                column: "MaPhieuTiem",
                principalTable: "PHIEUTIEM",
                principalColumn: "MaPhieuTiem");

            migrationBuilder.AddForeignKey(
                name: "FK_LICHSU_PHIEUKHAMBENH_MaPhieuKham",
                table: "LICHSU",
                column: "MaPhieuKham",
                principalTable: "PHIEUKHAMBENH",
                principalColumn: "MaPhieuKham");

            migrationBuilder.AddForeignKey(
                name: "FK_PHIEUKHAMBENH_THANHTOAN_MaTT",
                table: "PHIEUKHAMBENH",
                column: "MaTT",
                principalTable: "THANHTOAN",
                principalColumn: "MaTT");

            migrationBuilder.AddForeignKey(
                name: "FK_PHIEUTIEM_THANHTOAN_MaThanhToan",
                table: "PHIEUTIEM",
                column: "MaThanhToan",
                principalTable: "THANHTOAN",
                principalColumn: "MaTT",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DANGKYLICHKHAMBENH_BACSI_MaBS",
                table: "DANGKYLICHKHAMBENH");

            migrationBuilder.DropForeignKey(
                name: "FK_KHAMLAMSANG_BACSI_BacSiMaBS",
                table: "KHAMLAMSANG");

            migrationBuilder.DropForeignKey(
                name: "FK_KHAMLAMSANG_BACSI_MaBS",
                table: "KHAMLAMSANG");

            migrationBuilder.DropForeignKey(
                name: "FK_HOSOSUCKHOE_NGUOIDUNG_MaND",
                table: "HOSOSUCKHOE");

            migrationBuilder.DropForeignKey(
                name: "FK_DANGKYLICHKHAMBENH_CHUYENKHOA_MaCK",
                table: "DANGKYLICHKHAMBENH");

            migrationBuilder.DropForeignKey(
                name: "FK_PHIEUKHAMBENH_CHUYENKHOA_MaCK",
                table: "PHIEUKHAMBENH");

            migrationBuilder.DropForeignKey(
                name: "FK_PHONGKHAM_CHUYENKHOA_MaCK",
                table: "PHONGKHAM");

            migrationBuilder.DropForeignKey(
                name: "FK_DANGKYLICHKHAMBENH_BENHVIEN_MaBV",
                table: "DANGKYLICHKHAMBENH");

            migrationBuilder.DropForeignKey(
                name: "FK_KHO_VACXIN_BENHVIEN_MaBV",
                table: "KHO_VACXIN");

            migrationBuilder.DropForeignKey(
                name: "FK_NHANVIENYTE_BENHVIEN_MaBV",
                table: "NHANVIENYTE");

            migrationBuilder.DropForeignKey(
                name: "FK_PHIEUKHAMBENH_NHANVIENYTE_MaNV",
                table: "PHIEUKHAMBENH");

            migrationBuilder.DropForeignKey(
                name: "FK_PHIEUTIEM_NHANVIENYTE_NhanVienYTeMaNV",
                table: "PHIEUTIEM");

            migrationBuilder.DropForeignKey(
                name: "FK_DANGKYLICHKHAMBENH_HOSOSUCKHOE_MaHS",
                table: "DANGKYLICHKHAMBENH");

            migrationBuilder.DropForeignKey(
                name: "FK_DANGKYLICHTIEM_HOSOSUCKHOE_HoSoSucKhoeMaHS",
                table: "DANGKYLICHTIEM");

            migrationBuilder.DropForeignKey(
                name: "FK_DANGKYLICHTIEM_HOSOSUCKHOE_MaHS",
                table: "DANGKYLICHTIEM");

            migrationBuilder.DropForeignKey(
                name: "FK_DANGKYLICHKHAMBENH_LOAIKHAMBENH_MaLoaiKham",
                table: "DANGKYLICHKHAMBENH");

            migrationBuilder.DropForeignKey(
                name: "FK_DANGKYLICHTIEM_LOAIVACXIN_MaLoaiVX",
                table: "DANGKYLICHTIEM");

            migrationBuilder.DropForeignKey(
                name: "FK_VACXIN_LOAIVACXIN_MaLoaiVX",
                table: "VACXIN");

            migrationBuilder.DropForeignKey(
                name: "FK_THANHTOAN_PHIEUKHAMBENH_MaPhieuKham",
                table: "THANHTOAN");

            migrationBuilder.DropForeignKey(
                name: "FK_THANHTOAN_PHIEUTIEM_MaPhieuTiem",
                table: "THANHTOAN");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "BAOCAO");

            migrationBuilder.DropTable(
                name: "CT_DONTHUOC");

            migrationBuilder.DropTable(
                name: "LICHSU");

            migrationBuilder.DropTable(
                name: "PHANHOI");

            migrationBuilder.DropTable(
                name: "TAIKHOAN");

            migrationBuilder.DropTable(
                name: "THONGBAO");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "DONTHUOC");

            migrationBuilder.DropTable(
                name: "THUOC");

            migrationBuilder.DropTable(
                name: "KETQUATIEM");

            migrationBuilder.DropTable(
                name: "TOATHUOC");

            migrationBuilder.DropTable(
                name: "KHO_THUOC");

            migrationBuilder.DropTable(
                name: "KETQUAKHAM");

            migrationBuilder.DropTable(
                name: "BACSI");

            migrationBuilder.DropTable(
                name: "NGUOIDUNG");

            migrationBuilder.DropTable(
                name: "CHUYENKHOA");

            migrationBuilder.DropTable(
                name: "BENHVIEN");

            migrationBuilder.DropTable(
                name: "NHANVIENYTE");

            migrationBuilder.DropTable(
                name: "HOSOSUCKHOE");

            migrationBuilder.DropTable(
                name: "LOAIKHAMBENH");

            migrationBuilder.DropTable(
                name: "LOAIVACXIN");

            migrationBuilder.DropTable(
                name: "PHIEUKHAMBENH");

            migrationBuilder.DropTable(
                name: "DANGKYLICHKHAMBENH");

            migrationBuilder.DropTable(
                name: "PHIEUTIEM");

            migrationBuilder.DropTable(
                name: "KHAMLAMSANG");

            migrationBuilder.DropTable(
                name: "THANHTOAN");

            migrationBuilder.DropTable(
                name: "VACXIN");

            migrationBuilder.DropTable(
                name: "PHONGKHAM");

            migrationBuilder.DropTable(
                name: "PHUONGTHUCTHANHTOAN");

            migrationBuilder.DropTable(
                name: "TRANGTHAITT");

            migrationBuilder.DropTable(
                name: "DANGKYLICHTIEM");

            migrationBuilder.DropTable(
                name: "KHO_VACXIN");
        }
    }
}
