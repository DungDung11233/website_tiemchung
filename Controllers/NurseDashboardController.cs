using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Nhân viên y tế,Quản Trị Viên")]
    public class NurseDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<NurseDashboardController> _logger;

        public NurseDashboardController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<NurseDashboardController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // Dashboard chính
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Kiểm tra role
                var isNurse = User.IsInRole("Nhân viên y tế");
                var isAdmin = User.IsInRole("Quản Trị Viên");
                
                if (!isNurse && !isAdmin)
                {
                    _logger.LogWarning("User {UserId} tried to access NurseDashboard but doesn't have required role", user.Id);
                    TempData["Error"] = "Bạn không có quyền truy cập dashboard nhân viên y tế.";
                    return RedirectToAction("Index", "Home");
                }

                // Nếu user có role "Nhân viên y tế" nhưng chưa có MaNV, redirect đến trang tạo profile (trừ Quản Trị Viên)
                if (!user.MaNV.HasValue && isNurse && !isAdmin)
                {
                    TempData["Info"] = "Vui lòng hoàn thiện thông tin nhân viên y tế trước khi sử dụng dashboard.";
                    return RedirectToAction("Index", "NhanVienYTeProfile");
                }

                var today = DateTime.Today;
                var currentDate = today;

                // Lấy lịch tiêm chủng hôm nay
                IQueryable<PhieuTiem> phieuTiemQuery = _context.PhieuTiems
                    .Include(p => p.KhamLamSang)
                        .ThenInclude(k => k.DangKyLichTiem)
                            .ThenInclude(d => d.HoSoSucKhoe)
                    .Include(p => p.KhamLamSang)
                        .ThenInclude(k => k.DangKyLichTiem)
                            .ThenInclude(d => d.LoaiVacXin)
                    .Include(p => p.VacXin)
                        .ThenInclude(v => v.LoaiVacXin)
                    .Include(p => p.PhongKham)
                    .Include(p => p.KetQuaTiem)
                        .ThenInclude(kq => kq.NhanVienYTe)
                    .Where(p => p.NgayTiem.HasValue && 
                                p.NgayTiem.Value.Date == currentDate &&
                                p.TrangThaiThanhToan == "Đã thanh toán");

                // Nếu không phải admin, chỉ hiển thị lịch của nhân viên y tế này
                if (!isAdmin && user.MaNV.HasValue)
                {
                    // Lấy các phiếu tiêm chưa có nhân viên y tế hoặc là nhân viên y tế này
                    phieuTiemQuery = phieuTiemQuery.Where(p => 
                        p.KetQuaTiem == null || 
                        (p.KetQuaTiem.MaNV == user.MaNV.Value));
                }

                var phieuTiems = await phieuTiemQuery
                    .OrderBy(p => p.ThoiGianTiemDuKien)
                    .ThenBy(p => p.SoThuTuTiem)
                    .ToListAsync();

                // Lấy lịch khám bệnh hôm nay (nếu nhân viên y tế có liên quan)
                IQueryable<PhieuKhamBenh> phieuKhamBenhQuery = _context.PhieuKhamBenhs
                    .Include(pk => pk.DangKyLichKhamBenh)
                        .ThenInclude(dk => dk.HoSoSucKhoe)
                    .Include(pk => pk.DangKyLichKhamBenh)
                        .ThenInclude(dk => dk.ChuyenKhoa)
                    .Include(pk => pk.PhongKhamEntity)
                    .Where(pk => pk.NgayKham.HasValue && 
                                pk.NgayKham.Value.Date == currentDate &&
                                pk.TrangThai != "Đã hoàn thành" &&
                                pk.TrangThai != "Đã hủy");

                // Nếu không phải admin, chỉ hiển thị lịch của nhân viên y tế này
                if (!isAdmin && user.MaNV.HasValue)
                {
                    phieuKhamBenhQuery = phieuKhamBenhQuery.Where(pk => pk.MaNV == user.MaNV.Value);
                }

                var phieuKhamBenhs = await phieuKhamBenhQuery
                    .OrderBy(pk => pk.DangKyLichKhamBenh != null ? pk.DangKyLichKhamBenh.GioKham : TimeSpan.Zero)
                    .ThenBy(pk => pk.SoThuTuKham)
                    .ToListAsync();

                ViewBag.Today = currentDate;
                ViewBag.PhieuTiems = phieuTiems;
                ViewBag.PhieuKhamBenhs = phieuKhamBenhs;
                ViewBag.IsAdmin = isAdmin;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading NurseDashboard");
                TempData["Error"] = "Có lỗi xảy ra khi tải dashboard. Vui lòng thử lại.";
                return RedirectToAction("Index", "Home");
            }
        }

        // Lịch làm việc theo ngày
        [HttpGet]
        public async Task<IActionResult> DailySchedule(DateTime? date)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var isNurse = User.IsInRole("Nhân viên y tế");
                var isAdmin = User.IsInRole("Quản Trị Viên");

                if (!isNurse && !isAdmin)
                {
                    return Forbid();
                }

                var selectedDate = date ?? DateTime.Today;
                var currentDate = selectedDate.Date;

                // Lấy lịch tiêm chủng
                IQueryable<PhieuTiem> phieuTiemQuery = _context.PhieuTiems
                    .Include(p => p.KhamLamSang)
                        .ThenInclude(k => k.DangKyLichTiem)
                            .ThenInclude(d => d.HoSoSucKhoe)
                    .Include(p => p.KhamLamSang)
                        .ThenInclude(k => k.DangKyLichTiem)
                            .ThenInclude(d => d.LoaiVacXin)
                    .Include(p => p.VacXin)
                        .ThenInclude(v => v.LoaiVacXin)
                    .Include(p => p.PhongKham)
                    .Include(p => p.KetQuaTiem)
                        .ThenInclude(kq => kq.NhanVienYTe)
                    .Where(p => p.NgayTiem.HasValue && 
                                p.NgayTiem.Value.Date == currentDate &&
                                p.TrangThaiThanhToan == "Đã thanh toán");

                if (!isAdmin && user.MaNV.HasValue)
                {
                    phieuTiemQuery = phieuTiemQuery.Where(p => 
                        p.KetQuaTiem == null || 
                        (p.KetQuaTiem.MaNV == user.MaNV.Value));
                }

                var phieuTiems = await phieuTiemQuery
                    .OrderBy(p => p.ThoiGianTiemDuKien)
                    .ThenBy(p => p.SoThuTuTiem)
                    .ToListAsync();

                // Lấy lịch khám bệnh
                IQueryable<PhieuKhamBenh> phieuKhamBenhQuery = _context.PhieuKhamBenhs
                    .Include(pk => pk.DangKyLichKhamBenh)
                        .ThenInclude(dk => dk.HoSoSucKhoe)
                    .Include(pk => pk.DangKyLichKhamBenh)
                        .ThenInclude(dk => dk.ChuyenKhoa)
                    .Include(pk => pk.PhongKhamEntity)
                    .Where(pk => pk.NgayKham.HasValue && 
                                pk.NgayKham.Value.Date == currentDate &&
                                pk.TrangThai != "Đã hoàn thành" &&
                                pk.TrangThai != "Đã hủy");

                if (!isAdmin && user.MaNV.HasValue)
                {
                    phieuKhamBenhQuery = phieuKhamBenhQuery.Where(pk => pk.MaNV == user.MaNV.Value);
                }

                var phieuKhamBenhs = await phieuKhamBenhQuery
                    .OrderBy(pk => pk.DangKyLichKhamBenh != null ? pk.DangKyLichKhamBenh.GioKham : TimeSpan.Zero)
                    .ThenBy(pk => pk.SoThuTuKham)
                    .ToListAsync();

                ViewBag.SelectedDate = selectedDate;
                ViewBag.PhieuTiems = phieuTiems;
                ViewBag.PhieuKhamBenhs = phieuKhamBenhs;
                ViewBag.IsAdmin = isAdmin;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading DailySchedule");
                TempData["Error"] = "Có lỗi xảy ra khi tải lịch làm việc. Vui lòng thử lại.";
                return RedirectToAction("Index");
            }
        }
    }
}

