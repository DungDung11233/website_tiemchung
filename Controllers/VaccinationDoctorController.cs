using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Bác Sĩ")]
    public class VaccinationDoctorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<VaccinationDoctorController> _logger;

        public VaccinationDoctorController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<VaccinationDoctorController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: VaccinationDoctor
        public async Task<IActionResult> Index(string status = "Chờ khám")
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaBS == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin bác sĩ.";
                return RedirectToAction("Index", "Home");
            }

            var appointments = await _context.KhamLamSangs
                .Include(k => k.DangKyLichTiem)
                    .ThenInclude(d => d.HoSoSucKhoe)
                        .ThenInclude(h => h.NguoiDung)
                .Include(k => k.DangKyLichTiem)
                    .ThenInclude(d => d.LoaiVacXin)
                .Where(k => k.DangKyLichTiem.TrangThai == status)
                .OrderBy(k => k.DangKyLichTiem.NgayTiem)
                .ThenBy(k => k.SoThuTuKham)
                .ToListAsync();

            ViewBag.Status = status;
            ViewBag.Statuses = new List<string> { "Chờ khám", "Được tiêm", "Tạm hoãn", "Đã hủy" };

            return View(appointments);
        }

        // GET: VaccinationDoctor/Examine/5
        public async Task<IActionResult> Examine(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaBS == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin bác sĩ.";
                return RedirectToAction("Index");
            }

            var khamLamSang = await _context.KhamLamSangs
                .Include(k => k.DangKyLichTiem)
                    .ThenInclude(d => d.HoSoSucKhoe)
                        .ThenInclude(h => h.NguoiDung)
                .Include(k => k.DangKyLichTiem)
                    .ThenInclude(d => d.LoaiVacXin)
                .Include(k => k.BacSi)
                    .ThenInclude(bs => bs.ChuyenKhoa)
                .Include(k => k.PhongKham)
                .FirstOrDefaultAsync(k => k.MaKLS == id);

            if (khamLamSang == null)
            {
                TempData["Error"] = "Không tìm thấy phiếu khám lâm sàng.";
                return RedirectToAction("Index");
            }

            if (khamLamSang.DangKyLichTiem?.TrangThai != "Chờ khám")
            {
                TempData["Error"] = "Phiếu khám này đã được xử lý.";
                return RedirectToAction("Index");
            }

            // Get available clinics
            var bacSi = await _context.BacSis
                .Include(b => b.ChuyenKhoa)
                .FirstOrDefaultAsync(b => b.MaBS == user.MaBS);

            if (bacSi != null)
            {
                ViewBag.PhongKhams = await _context.PhongKhams
                    .Where(p => p.MaCK == bacSi.MaCK)
                    .ToListAsync();
            }
            else
            {
                ViewBag.PhongKhams = new List<PhongKham>();
            }

            return View(khamLamSang);
        }

        // POST: VaccinationDoctor/Examine/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Examine(int id, KhamLamSang model, string ketLuan)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaBS == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin bác sĩ.";
                return RedirectToAction("Index");
            }

            var khamLamSang = await _context.KhamLamSangs
                .Include(k => k.DangKyLichTiem)
                    .ThenInclude(d => d.HoSoSucKhoe)
                        .ThenInclude(h => h.NguoiDung)
                .Include(k => k.DangKyLichTiem)
                    .ThenInclude(d => d.LoaiVacXin)
                .Include(k => k.BacSi)
                    .ThenInclude(bs => bs.ChuyenKhoa)
                .Include(k => k.PhongKham)
                .FirstOrDefaultAsync(k => k.MaKLS == id);

            if (khamLamSang == null)
            {
                TempData["Error"] = "Không tìm thấy phiếu khám lâm sàng.";
                return RedirectToAction("Index");
            }

            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                // 1. Cập nhật kết quả khám lâm sàng
                khamLamSang.MaBS = user.MaBS;
                khamLamSang.MaPK = model.MaPK;
                khamLamSang.NgayKham = DateTime.Now;
                khamLamSang.TrieuChung = model.TrieuChung;
                khamLamSang.HuyetAp = model.HuyetAp;
                khamLamSang.ThanNhiet = model.ThanNhiet;
                khamLamSang.ChiSoMach = model.ChiSoMach;
                khamLamSang.ChieuCao = model.ChieuCao;
                khamLamSang.CanNang = model.CanNang;
                khamLamSang.KetLuanSoBo = ketLuan;
                khamLamSang.LyDoTamHoan = model.LyDoTamHoan;
                khamLamSang.GhiChu = model.GhiChu;
                await _context.SaveChangesAsync();

                // 2. Cập nhật trạng thái đăng ký
                if (khamLamSang.DangKyLichTiem != null)
                {
                    // Cập nhật trạng thái: Đã khám trước, sau đó mới quyết định
                    khamLamSang.DangKyLichTiem.TrangThai = "Đã khám";
                    await _context.SaveChangesAsync();
                    
                    // Sau đó cập nhật theo kết luận
                    if (ketLuan == "Được tiêm")
                    {
                        khamLamSang.DangKyLichTiem.TrangThai = "Được tiêm";
                    }
                    else
                    {
                        khamLamSang.DangKyLichTiem.TrangThai = "Tạm hoãn";
                    }
                    await _context.SaveChangesAsync();
                }

                if (ketLuan == "Được tiêm" && khamLamSang.DangKyLichTiem != null)
                {
                    // 3. Tính số thứ tự tiêm
                    var soThuTuTiem = await _context.PhieuTiems
                        .Where(p => p.NgayTiem.HasValue && 
                                    p.NgayTiem.Value.Date == khamLamSang.DangKyLichTiem.NgayTiem.Value.Date)
                        .CountAsync() + 1;

                    // 4. Tính thời gian tiêm dự kiến (sau khám + 30 phút)
                    var thoiGianTiemDuKien = khamLamSang.ThoiGianKhamDuKien.HasValue
                        ? khamLamSang.ThoiGianKhamDuKien.Value.Add(TimeSpan.FromMinutes(30))
                        : TimeSpan.FromHours(8);

                    // 5. Lấy vắc xin phù hợp
                    var vacXin = await _context.VacXins
                        .Where(v => v.MaLoaiVX == khamLamSang.DangKyLichTiem.MaLoaiVX && v.SoLuong > 0)
                        .FirstOrDefaultAsync();

                    // 5.1. Lấy giá tiền - ưu tiên từ LoaiVacXin, sau đó từ VacXin
                    decimal giaTien = 0;
                    var loaiVX = await _context.LoaiVacXins.FindAsync(khamLamSang.DangKyLichTiem.MaLoaiVX);
                    if (loaiVX?.Gia.HasValue == true && loaiVX.Gia.Value > 0)
                    {
                        giaTien = loaiVX.Gia.Value;
                    }
                    else if (vacXin?.Gia.HasValue == true && vacXin.Gia.Value > 0)
                    {
                        giaTien = vacXin.Gia.Value;
                    }
                    
                    // Nếu vẫn = 0, random từ 150,000 đến 300,000 VNĐ
                    if (giaTien == 0)
                    {
                        var random = new Random();
                        giaTien = random.Next(150000, 300001); // Random từ 150,000 đến 300,000 (inclusive)
                        _logger.LogInformation("GiaTien was 0, generated random price: {GiaTien} for MaLoaiVX: {MaLoaiVX}, MaVacXin: {MaVacXin}", 
                            giaTien, khamLamSang.DangKyLichTiem.MaLoaiVX, vacXin?.MaVX);
                    }

                    // 6. Tạo phiếu tiêm
                    var phieuTiem = new PhieuTiem
                    {
                        MaKLS = khamLamSang.MaKLS,
                        MaPK = model.MaPK, // Phòng tiêm
                        SoThuTuTiem = soThuTuTiem,
                        NgayTiem = khamLamSang.DangKyLichTiem.NgayTiem,
                        ThoiGianTiemDuKien = thoiGianTiemDuKien,
                        MuiTiem = 1, // Default mũi 1
                        LieuLuong = "0.5ml", // Default
                        MaVacXin = vacXin?.MaVX,
                        SoLo = vacXin?.SoLo,
                        HanSuDung = vacXin?.HSD,
                        GiaTien = giaTien,
                        TrangThaiThanhToan = "Chưa thanh toán",
                        NgayTao = DateTime.Now
                    };
                    _context.PhieuTiems.Add(phieuTiem);
                    await _context.SaveChangesAsync();

                    // 7. Thông báo cho bệnh nhân
                    var thongBao = new ThongBao
                    {
                        MaND = khamLamSang.DangKyLichTiem!.HoSoSucKhoe!.MaND,
                        TieuDe = "Phiếu tiêm chủng",
                        NoiDung = $"Bạn đã được khám và được phép tiêm chủng.\n" +
                                  $"Phiếu tiêm:\n" +
                                  $"- Số thứ tự tiêm: {soThuTuTiem}\n" +
                                  $"- Thời gian tiêm dự kiến: {thoiGianTiemDuKien:hh\\:mm}\n" +
                                  $"- Ngày tiêm: {phieuTiem.NgayTiem:dd/MM/yyyy}\n" +
                                  $"- Mũi tiêm: {phieuTiem.MuiTiem}\n" +
                                  $"- Liều lượng: {phieuTiem.LieuLuong}\n" +
                                  $"Vui lòng thanh toán {giaTien:N0} VNĐ",
                        NgayTao = DateTime.Now,
                        NgayGui = DateTime.Now,
                        DaDoc = false
                    };
                    _context.ThongBaos.Add(thongBao);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Khám lâm sàng thành công. Đã tạo phiếu tiêm cho bệnh nhân.";
                }
                else
                {
                    // Thông báo tạm hoãn
                    if (khamLamSang.DangKyLichTiem?.HoSoSucKhoe != null)
                    {
                        var thongBao = new ThongBao
                        {
                            MaND = khamLamSang.DangKyLichTiem!.HoSoSucKhoe!.MaND,
                            TieuDe = "Tạm hoãn tiêm chủng",
                            NoiDung = $"Kết quả khám: {ketLuan}\n" +
                                      $"Lý do: {model.LyDoTamHoan}",
                            NgayTao = DateTime.Now,
                            NgayGui = DateTime.Now,
                            DaDoc = false
                        };
                        _context.ThongBaos.Add(thongBao);
                        await _context.SaveChangesAsync();
                    }

                    TempData["Success"] = $"Đã hoàn thành khám lâm sàng. Kết luận: {ketLuan}";
                }

                await transaction.CommitAsync();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error examining vaccination appointment");
                TempData["Error"] = "Có lỗi xảy ra khi khám lâm sàng. Vui lòng thử lại.";

                // Reload data for view
                var bacSi = await _context.BacSis
                    .Include(b => b.ChuyenKhoa)
                    .FirstOrDefaultAsync(b => b.MaBS == user.MaBS);

                if (bacSi != null)
                {
                    ViewBag.PhongKhams = await _context.PhongKhams
                        .Where(p => p.MaCK == bacSi.MaCK)
                        .ToListAsync();
                }

                return View(khamLamSang);
            }
        }
    }
}
