using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Models.ViewModels;
using System.Security.Claims;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Bác Sĩ,Quản Trị Viên")]
    public class DoctorDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<DoctorDashboardController> _logger;

        public DoctorDashboardController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<DoctorDashboardController> logger)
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
                var isDoctor = User.IsInRole("Bác Sĩ");
                var isAdmin = User.IsInRole("Quản Trị Viên");
                
                if (!isDoctor && !isAdmin)
                {
                    _logger.LogWarning("User {UserId} tried to access DoctorDashboard but doesn't have required role", user.Id);
                    TempData["Error"] = "Bạn không có quyền truy cập dashboard bác sĩ.";
                    return RedirectToAction("Index", "Home");
                }

                // Nếu user có role "Bác Sĩ" nhưng chưa có MaBS, redirect đến trang tạo profile (trừ Quản Trị Viên)
                if (!user.MaBS.HasValue && isDoctor && !isAdmin)
                {
                    TempData["Info"] = "Vui lòng hoàn thiện thông tin bác sĩ trước khi sử dụng dashboard.";
                    return RedirectToAction("Index", "BacSiProfile");
                }

                // Nếu là Quản Trị Viên, hiển thị tất cả lịch khám
                var today = DateTime.Today;
                if (isAdmin)
                {
                    var allAppointments = await _context.DangKyLichKhamBenhs
                        .Include(dk => dk.HoSoSucKhoe)
                        .Include(dk => dk.BacSi)
                        .Include(dk => dk.PhieuKhamBenhs)
                            .ThenInclude(pk => pk.ThanhToans)
                                .ThenInclude(tt => tt.TrangThaiTT)
                        .Where(dk => dk.NgayKham.HasValue &&
                                    dk.NgayKham.Value.Date == today &&
                                    !dk.PhieuKhamBenhs.Any(pk => pk.ThanhToans.Any(tt => tt.TrangThaiTT != null && tt.TrangThaiTT.TenTrangThaiTT == "Đã hủy")))
                        .OrderBy(dk => dk.GioKham)
                        .ToListAsync();

                    var viewModel = new DoctorScheduleViewModel
                    {
                        SelectedDate = today,
                        BacSiId = 0,
                        BacSiTen = "Quản Trị Viên",
                        Appointments = allAppointments.Select(dk => 
                        {
                            var phieuKhamBenh = dk.PhieuKhamBenhs.FirstOrDefault();
                            var trangThaiKham = phieuKhamBenh?.TrangThai ?? "Chờ khám";
                            var trangThaiThanhToan = dk.PhieuKhamBenhs
                                .SelectMany(pk => pk.ThanhToans)
                                .OrderByDescending(tt => tt.NgayTT)
                                .FirstOrDefault()?.TrangThaiTT?.TenTrangThaiTT ?? "Chưa thanh toán";
                            
                            return new AppointmentItem
                            {
                                MaLichKB = dk.MaLichKB,
                                BookingCode = dk.BookingCode,
                                SoThuTu = phieuKhamBenh?.SoThuTuKham,
                                HoTenBenhNhan = dk.HoSoSucKhoe?.HoTen,
                                NgaySinh = dk.HoSoSucKhoe?.NgaySinh,
                                MaHS = dk.MaHS,
                                GioKham = dk.GioKham,
                                TrangThai = trangThaiKham == "Đã hoàn thành" ? "Đã hoàn thành" : trangThaiThanhToan,
                                LyDoKham = dk.LyDoKham,
                                TrieuChung = dk.TrieuChung
                            };
                        }).ToList(),
                        TotalSlots = 30,
                        BookedSlots = allAppointments.Count
                    };

                    ViewBag.IsAdmin = true;
                    return View(viewModel);
                }

                // Nếu là Bác Sĩ, hiển thị lịch của bác sĩ đó
                var bacSi = await _context.BacSis
                    .Include(bs => bs.ChuyenKhoa)
                    .FirstOrDefaultAsync(bs => bs.MaBS == user.MaBS.Value);

                if (bacSi == null)
                {
                    TempData["Error"] = "Không tìm thấy thông tin bác sĩ. Vui lòng cập nhật thông tin.";
                    return RedirectToAction("Index", "BacSiProfile");
                }

                var todayAppointments = await _context.DangKyLichKhamBenhs
                    .Include(dk => dk.HoSoSucKhoe)
                    .Include(dk => dk.PhieuKhamBenhs)
                        .ThenInclude(pk => pk.ThanhToans)
                            .ThenInclude(tt => tt.TrangThaiTT)
                    .Where(dk => dk.MaBS == user.MaBS.Value &&
                                dk.NgayKham.HasValue &&
                                dk.NgayKham.Value.Date == today &&
                                !dk.PhieuKhamBenhs.Any(pk => pk.ThanhToans.Any(tt => tt.TrangThaiTT != null && tt.TrangThaiTT.TenTrangThaiTT == "Đã hủy")))
                    .OrderBy(dk => dk.GioKham)
                    .ToListAsync();

                var doctorViewModel = new DoctorScheduleViewModel
                {
                    SelectedDate = today,
                    BacSiId = user.MaBS.Value,
                    BacSiTen = bacSi.TenBS,
                    Appointments = todayAppointments.Select(dk => 
                    {
                        var phieuKhamBenh = dk.PhieuKhamBenhs.FirstOrDefault();
                        var trangThaiKham = phieuKhamBenh?.TrangThai ?? "Chờ khám";
                        var trangThaiThanhToan = dk.PhieuKhamBenhs
                            .SelectMany(pk => pk.ThanhToans)
                            .OrderByDescending(tt => tt.NgayTT)
                            .FirstOrDefault()?.TrangThaiTT?.TenTrangThaiTT ?? "Chưa thanh toán";
                        
                        return new AppointmentItem
                        {
                            MaLichKB = dk.MaLichKB,
                            BookingCode = dk.BookingCode,
                            SoThuTu = phieuKhamBenh?.SoThuTuKham,
                            HoTenBenhNhan = dk.HoSoSucKhoe?.HoTen,
                            NgaySinh = dk.HoSoSucKhoe?.NgaySinh,
                            MaHS = dk.MaHS,
                            GioKham = dk.GioKham,
                            TrangThai = trangThaiKham == "Đã hoàn thành" ? "Đã hoàn thành" : trangThaiThanhToan,
                            LyDoKham = dk.LyDoKham,
                            TrieuChung = dk.TrieuChung
                        };
                    }).ToList(),
                    TotalSlots = 30, // Tổng số slot trong ngày
                    BookedSlots = todayAppointments.Count
                };

                ViewBag.IsAdmin = false;
                return View(doctorViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading DoctorDashboard");
                TempData["Error"] = "Có lỗi xảy ra khi tải dashboard. Vui lòng thử lại.";
                return RedirectToAction("Index", "Home");
            }
        }

        // Xem lịch theo ngày
        [HttpGet]
        public async Task<IActionResult> DailySchedule(DateTime? date)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (!user.MaBS.HasValue)
            {
                TempData["Info"] = "Vui lòng hoàn thiện thông tin bác sĩ trước khi sử dụng dashboard.";
                return RedirectToAction("Index", "BacSiProfile");
            }

            var selectedDate = date ?? DateTime.Today;
            var bacSi = await _context.BacSis
                .Include(bs => bs.ChuyenKhoa)
                .FirstOrDefaultAsync(bs => bs.MaBS == user.MaBS.Value);

            if (bacSi == null)
            {
                return NotFound();
            }

            var appointments = await _context.DangKyLichKhamBenhs
                .Include(dk => dk.HoSoSucKhoe)
                .Include(dk => dk.ChuyenKhoa)
                .Include(dk => dk.BenhVien)
                .Include(dk => dk.PhieuKhamBenhs)
                    .ThenInclude(pk => pk.ThanhToans)
                        .ThenInclude(tt => tt.TrangThaiTT)
                .Where(dk => dk.MaBS == user.MaBS.Value &&
                            dk.NgayKham.HasValue &&
                            dk.NgayKham.Value.Date == selectedDate.Date &&
                            !dk.PhieuKhamBenhs.Any(pk => pk.ThanhToans.Any(tt => tt.TrangThaiTT != null && tt.TrangThaiTT.TenTrangThaiTT == "Đã hủy")))
                .OrderBy(dk => dk.GioKham)
                .ThenBy(dk => dk.PhieuKhamBenhs.FirstOrDefault() != null && dk.PhieuKhamBenhs.FirstOrDefault()!.TrangThai == "Đã hoàn thành" ? 1 : 0)
                .ToListAsync();

            var viewModel = new DoctorScheduleViewModel
            {
                SelectedDate = selectedDate,
                BacSiId = user.MaBS.Value,
                BacSiTen = bacSi.TenBS,
                Appointments = appointments.Select(dk => 
                {
                    var phieuKhamBenh = dk.PhieuKhamBenhs.FirstOrDefault();
                    var trangThaiKham = phieuKhamBenh?.TrangThai ?? "Chờ khám";
                    var trangThaiThanhToan = dk.PhieuKhamBenhs
                        .SelectMany(pk => pk.ThanhToans)
                        .OrderByDescending(tt => tt.NgayTT)
                        .FirstOrDefault()?.TrangThaiTT?.TenTrangThaiTT ?? "Chưa thanh toán";
                    
                    return new AppointmentItem
                    {
                        MaLichKB = dk.MaLichKB,
                        BookingCode = dk.BookingCode,
                        SoThuTu = phieuKhamBenh?.SoThuTuKham,
                        HoTenBenhNhan = dk.HoSoSucKhoe?.HoTen,
                        NgaySinh = dk.HoSoSucKhoe?.NgaySinh,
                        MaHS = dk.MaHS,
                        GioKham = dk.GioKham,
                        TrangThai = trangThaiKham == "Đã hoàn thành" ? "Đã hoàn thành" : trangThaiThanhToan,
                        LyDoKham = dk.LyDoKham,
                        TrieuChung = dk.TrieuChung
                    };
                }).ToList(),
                TotalSlots = 30,
                BookedSlots = appointments.Count
            };

            return View(viewModel);
        }

        // Xem lịch theo tuần/tháng (Calendar view)
        [HttpGet]
        public async Task<IActionResult> Calendar(int? year, int? month)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (!user.MaBS.HasValue)
            {
                TempData["Info"] = "Vui lòng hoàn thiện thông tin bác sĩ trước khi sử dụng dashboard.";
                return RedirectToAction("Index", "BacSiProfile");
            }

            var selectedYear = year ?? DateTime.Now.Year;
            var selectedMonth = month ?? DateTime.Now.Month;
            var startDate = new DateTime(selectedYear, selectedMonth, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var activeAppointmentsQuery = _context.DangKyLichKhamBenhs
                .Include(dk => dk.HoSoSucKhoe)
                .Include(dk => dk.PhieuKhamBenhs)
                    .ThenInclude(pk => pk.ThanhToans)
                        .ThenInclude(tt => tt.TrangThaiTT)
                .Where(dk => dk.MaBS == user.MaBS.Value &&
                             dk.NgayKham.HasValue &&
                             !dk.PhieuKhamBenhs.Any(pk => pk.ThanhToans
                                 .Any(tt => tt.TrangThaiTT != null && tt.TrangThaiTT.TenTrangThaiTT == "Đã hủy")) &&
                             (!dk.PhieuKhamBenhs.Any() || dk.PhieuKhamBenhs.Any(pk => pk.TrangThai != "Đã hoàn thành")));

            var appointments = await activeAppointmentsQuery
                .Where(dk => dk.NgayKham.Value >= startDate &&
                             dk.NgayKham.Value <= endDate)
                .ToListAsync();

            // Nhóm theo ngày
            var appointmentsByDate = appointments
                .GroupBy(dk => dk.NgayKham!.Value.Date)
                .ToDictionary(g => g.Key, g => g.Count());

            var today = DateTime.Today;
            var diff = (7 + (int)today.DayOfWeek - (int)DayOfWeek.Monday) % 7;
            var weekStart = today.AddDays(-diff);
            var weekEnd = weekStart.AddDays(6);

            var weeklyAppointments = await activeAppointmentsQuery
                .Where(dk => dk.NgayKham.Value.Date >= weekStart &&
                             dk.NgayKham.Value.Date <= weekEnd)
                .ToListAsync();

            var weeklyAppointmentsByDate = weeklyAppointments
                .GroupBy(dk => dk.NgayKham!.Value.Date)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count());

            ViewBag.Year = selectedYear;
            ViewBag.Month = selectedMonth;
            ViewBag.AppointmentsByDate = appointmentsByDate;
            ViewBag.StartDate = startDate;
            ViewBag.WeekStart = weekStart;
            ViewBag.WeekEnd = weekEnd;
            ViewBag.WeeklyAppointments = weeklyAppointmentsByDate;

            return View();
        }

        // Xem thông tin chi tiết bệnh nhân
        [HttpGet]
        public async Task<IActionResult> PatientDetail(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (!user.MaBS.HasValue)
            {
                TempData["Info"] = "Vui lòng hoàn thiện thông tin bác sĩ trước khi sử dụng dashboard.";
                return RedirectToAction("Index", "BacSiProfile");
            }

            var dangKyLichKham = await _context.DangKyLichKhamBenhs
                .Include(dk => dk.HoSoSucKhoe)
                    .ThenInclude(hs => hs!.NguoiDung)
                .Include(dk => dk.ChuyenKhoa)
                .Include(dk => dk.BacSi)
                .Include(dk => dk.BenhVien)
                .FirstOrDefaultAsync(dk => dk.MaLichKB == id);

            if (dangKyLichKham == null)
            {
                return NotFound();
            }

            // Kiểm tra bác sĩ có quyền xem không
            if (dangKyLichKham.MaBS != user.MaBS.Value)
            {
                return Forbid();
            }

            // Lấy lịch sử khám (qua PhieuKhamBenh)
            var lichSuKhams = await _context.PhieuKhamBenhs
                .Include(pk => pk.DangKyLichKhamBenh)
                    .ThenInclude(dk => dk!.ChuyenKhoa)
                .Include(pk => pk.DangKyLichKhamBenh)
                    .ThenInclude(dk => dk!.BacSi)
                .Include(pk => pk.KetQuaKhams)
                .Where(pk => pk.DangKyLichKhamBenh != null && pk.DangKyLichKhamBenh.MaHS == dangKyLichKham.MaHS)
                .OrderByDescending(pk => pk.NgayKham)
                .Take(10)
                .ToListAsync();

            // Lấy phiếu khám bệnh
            var phieuKhamBenhs = await _context.PhieuKhamBenhs
                .Include(pk => pk.KetQuaKhams)
                .Include(pk => pk.ThanhToans)
                    .ThenInclude(tt => tt.TrangThaiTT)
                .Where(pk => pk.MaLichKB == id || 
                            (pk.DangKyLichKhamBenh != null && pk.DangKyLichKhamBenh.MaHS == dangKyLichKham.MaHS))
                .OrderByDescending(pk => pk.NgayKham)
                .Take(10)
                .ToListAsync();

            var viewModel = new PatientDetailViewModel
            {
                MaLichKB = id,
                BookingCode = dangKyLichKham.BookingCode,
                HoSoSucKhoe = dangKyLichKham.HoSoSucKhoe,
                DangKyLichKhamBenh = dangKyLichKham,
                LichSuKhams = lichSuKhams,
                PhieuKhamBenhs = phieuKhamBenhs,
                LyDoKham = dangKyLichKham.LyDoKham,
                TrieuChung = dangKyLichKham.TrieuChung
            };

            return View(viewModel);
        }

        // Hoàn thành khám bệnh - GET
        [HttpGet]
        public async Task<IActionResult> CompleteExamination(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (!user.MaBS.HasValue)
            {
                TempData["Info"] = "Vui lòng hoàn thiện thông tin bác sĩ trước khi sử dụng dashboard.";
                return RedirectToAction("Index", "BacSiProfile");
            }

            var phieuKhamBenh = await _context.PhieuKhamBenhs
                .Include(pk => pk.DangKyLichKhamBenh)
                    .ThenInclude(dk => dk!.HoSoSucKhoe)
                .Include(pk => pk.DangKyLichKhamBenh)
                    .ThenInclude(dk => dk!.ChuyenKhoa)
                .Include(pk => pk.DangKyLichKhamBenh)
                    .ThenInclude(dk => dk!.BacSi)
                .FirstOrDefaultAsync(pk => pk.MaPhieuKham == id);

            if (phieuKhamBenh == null || phieuKhamBenh.DangKyLichKhamBenh == null)
            {
                return NotFound();
            }

            // Kiểm tra bác sĩ có quyền không
            if (phieuKhamBenh.DangKyLichKhamBenh.MaBS != user.MaBS.Value)
            {
                return Forbid();
            }

            // Lấy danh sách thuốc có sẵn
            var availableMedicines = await _context.Thuocs
                .Include(t => t.KhoThuoc)
                .Where(t => t.SoLuong > 0)
                .OrderBy(t => t.TenThuoc)
                .ToListAsync();

            var viewModel = new CompleteExaminationViewModel
            {
                MaPhieuKham = phieuKhamBenh.MaPhieuKham,
                MaLichKB = phieuKhamBenh.MaLichKB,
                BookingCode = phieuKhamBenh.DangKyLichKhamBenh.BookingCode,
                HoTenBenhNhan = phieuKhamBenh.DangKyLichKhamBenh.HoSoSucKhoe?.HoTen,
                NgaySinh = phieuKhamBenh.DangKyLichKhamBenh.HoSoSucKhoe?.NgaySinh,
                GioiTinh = phieuKhamBenh.DangKyLichKhamBenh.HoSoSucKhoe?.GioiTinh,
                TrieuChung = phieuKhamBenh.DangKyLichKhamBenh.TrieuChung,
                LyDoKham = phieuKhamBenh.DangKyLichKhamBenh.LyDoKham,
                AvailableMedicines = availableMedicines,
                Medicines = new List<MedicineItem>()
            };

            // Nếu đã có kết quả khám, load lại
            var ketQuaKham = await _context.KetQuaKhams
                .Include(kq => kq.ToaThuocs)
                    .ThenInclude(tt => tt.DonThuocs)
                        .ThenInclude(dt => dt.CT_DonThuocs)
                            .ThenInclude(ct => ct.Thuoc)
                .FirstOrDefaultAsync(kq => kq.MaPhieuKham == id);

            if (ketQuaKham != null)
            {
                viewModel.ChuanDoan = ketQuaKham.ChuanDoan;
                viewModel.KetQua = ketQuaKham.KetQua;
                viewModel.GhiChu = ketQuaKham.GhiChu;
                
                if (ketQuaKham.ToaThuocs.Any())
                {
                    var toaThuoc = ketQuaKham.ToaThuocs.First();
                    viewModel.TenToaThuoc = toaThuoc.TenToaThuoc;
                    
                    foreach (var donThuoc in toaThuoc.DonThuocs)
                    {
                        foreach (var ct in donThuoc.CT_DonThuocs)
                        {
                            viewModel.Medicines.Add(new MedicineItem
                            {
                                MaThuoc = ct.MaThuoc,
                                TenThuoc = ct.Thuoc?.TenThuoc,
                                SoLuong = ct.SoLuong ?? 0,
                                LieuDung = ct.LieuDung
                            });
                        }
                    }
                }
            }

            return View(viewModel);
        }

        // Hoàn thành khám bệnh - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteExamination(CompleteExaminationViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (!user.MaBS.HasValue)
            {
                TempData["Info"] = "Vui lòng hoàn thiện thông tin bác sĩ trước khi sử dụng dashboard.";
                return RedirectToAction("Index", "BacSiProfile");
            }

            if (!ModelState.IsValid)
            {
                model.AvailableMedicines = await _context.Thuocs
                    .Include(t => t.KhoThuoc)
                    .Where(t => t.SoLuong > 0)
                    .OrderBy(t => t.TenThuoc)
                    .ToListAsync();
                return View(model);
            }

            var phieuKhamBenh = await _context.PhieuKhamBenhs
                .Include(pk => pk.DangKyLichKhamBenh)
                    .ThenInclude(dk => dk.HoSoSucKhoe)
                .FirstOrDefaultAsync(pk => pk.MaPhieuKham == model.MaPhieuKham);

            if (phieuKhamBenh == null || phieuKhamBenh.DangKyLichKhamBenh == null)
            {
                return NotFound();
            }

            // Kiểm tra quyền
            if (phieuKhamBenh.DangKyLichKhamBenh.MaBS != user.MaBS.Value)
            {
                return Forbid();
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                    // Cập nhật ngày khám và đánh dấu hoàn thành
                phieuKhamBenh.NgayKham = DateTime.Now;
                phieuKhamBenh.TrangThai = "Đã hoàn thành";

                // Tìm hoặc tạo KetQuaKham
                var ketQuaKham = await _context.KetQuaKhams
                    .FirstOrDefaultAsync(kq => kq.MaPhieuKham == model.MaPhieuKham);

                if (ketQuaKham == null)
                {
                    ketQuaKham = new KetQuaKham
                    {
                        MaPhieuKham = model.MaPhieuKham,
                        MaBS = user.MaBS.Value,
                        NgayCapNhat = DateTime.Now
                    };
                    _context.KetQuaKhams.Add(ketQuaKham);
                }
                else
                {
                    ketQuaKham.NgayCapNhat = DateTime.Now;
                }

                ketQuaKham.ChuanDoan = model.ChuanDoan;
                ketQuaKham.KetQua = model.KetQua;
                ketQuaKham.GhiChu = model.GhiChu;

                await _context.SaveChangesAsync();

                // Xử lý toa thuốc nếu có
                if (!string.IsNullOrWhiteSpace(model.TenToaThuoc) && model.Medicines.Any(m => m.MaThuoc > 0 && m.SoLuong > 0))
                {
                    // Xóa toa thuốc cũ nếu có
                    var oldToaThuoc = await _context.ToaThuocs
                        .Include(tt => tt.DonThuocs)
                            .ThenInclude(dt => dt.CT_DonThuocs)
                        .FirstOrDefaultAsync(tt => tt.MaKQKham == ketQuaKham.MaKQKham);

                    if (oldToaThuoc != null)
                    {
                        foreach (var dt in oldToaThuoc.DonThuocs)
                        {
                            _context.CT_DonThuocs.RemoveRange(dt.CT_DonThuocs);
                        }
                        _context.DonThuocs.RemoveRange(oldToaThuoc.DonThuocs);
                        _context.ToaThuocs.Remove(oldToaThuoc);
                    }

                    // Tạo toa thuốc mới
                    var toaThuoc = new ToaThuoc
                    {
                        TenToaThuoc = model.TenToaThuoc,
                        NgayInToa = DateTime.Now,
                        MaKQKham = ketQuaKham.MaKQKham
                    };
                    _context.ToaThuocs.Add(toaThuoc);
                    await _context.SaveChangesAsync();

                    // Tạo đơn thuốc
                    var donThuocMoi = new DonThuoc
                    {
                        TenDonThuoc = model.TenToaThuoc,
                        NgayKeToa = DateTime.Now,
                        MaToaThuoc = toaThuoc.MaToaThuoc,
                        MaKQKham = ketQuaKham.MaKQKham
                    };
                    _context.DonThuocs.Add(donThuocMoi);
                    await _context.SaveChangesAsync();

                    // Thêm chi tiết đơn thuốc và kiểm tra số lượng
                    var medicineErrors = new List<string>();
                    foreach (var medicine in model.Medicines.Where(m => m.MaThuoc > 0 && m.SoLuong > 0))
                    {
                        var thuoc = await _context.Thuocs.FindAsync(medicine.MaThuoc);
                        if (thuoc == null)
                        {
                            medicineErrors.Add($"Thuốc với mã {medicine.MaThuoc} không tồn tại.");
                            continue;
                        }

                        if (!thuoc.SoLuong.HasValue || thuoc.SoLuong.Value < medicine.SoLuong)
                        {
                            medicineErrors.Add($"Thuốc '{thuoc.TenThuoc}' không đủ số lượng. Còn lại: {thuoc.SoLuong ?? 0}, yêu cầu: {medicine.SoLuong}");
                            continue;
                        }

                        var ctDonThuoc = new CT_DonThuoc
                        {
                            MaThuoc = medicine.MaThuoc,
                            MaDonThuoc = donThuocMoi.MaDonThuoc,
                            SoLuong = medicine.SoLuong,
                            LieuDung = medicine.LieuDung
                        };
                        _context.CT_DonThuocs.Add(ctDonThuoc);
                        // KHÔNG trừ số lượng thuốc ở đây - sẽ trừ khi bệnh nhân thanh toán
                    }

                    // Nếu có lỗi về số lượng thuốc, rollback và báo lỗi
                    if (medicineErrors.Any())
                    {
                        await transaction.RollbackAsync();
                        foreach (var error in medicineErrors)
                        {
                            ModelState.AddModelError("", error);
                        }
                        model.AvailableMedicines = await _context.Thuocs
                            .Include(t => t.KhoThuoc)
                            .Where(t => t.SoLuong > 0)
                            .OrderBy(t => t.TenThuoc)
                            .ToListAsync();
                        return View(model);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Lưu lịch sử khám cho bệnh nhân
                if (phieuKhamBenh.DangKyLichKhamBenh?.HoSoSucKhoe != null && ketQuaKham != null)
                {
                    var hoSo = phieuKhamBenh.DangKyLichKhamBenh.HoSoSucKhoe;
                    var benhVien = phieuKhamBenh.DangKyLichKhamBenh.BenhVien;
                    var chuyenKhoa = phieuKhamBenh.DangKyLichKhamBenh.ChuyenKhoa;
                    var bacSi = await _context.BacSis.FindAsync(ketQuaKham.MaBS);

                    // Kiểm tra xem đã có lịch sử cho phiếu khám này chưa
                    var existingLichSu = await _context.LichSus
                        .FirstOrDefaultAsync(ls => ls.MaPhieuKham == phieuKhamBenh.MaPhieuKham && ls.MaND == hoSo.MaND);

                    if (existingLichSu == null)
                    {
                        var lichSu = new LichSu
                        {
                            NgayKham = phieuKhamBenh.NgayKham,
                            TenBenhVien = benhVien?.TenBV,
                            TenChuyenKhoa = chuyenKhoa?.TenCK,
                            TenBacSi = bacSi?.TenBS,
                            ChuanDoan = ketQuaKham.ChuanDoan,
                            KetQua = ketQuaKham.KetQua,
                            GhiChu = ketQuaKham.GhiChu,
                            TrieuChung = phieuKhamBenh.DangKyLichKhamBenh.TrieuChung,
                            LyDoKham = phieuKhamBenh.DangKyLichKhamBenh.LyDoKham,
                            MaPhieuKham = phieuKhamBenh.MaPhieuKham,
                            MaKQKham = ketQuaKham.MaKQKham,
                            MaND = hoSo.MaND
                        };

                        _context.LichSus.Add(lichSu);
                        await _context.SaveChangesAsync();
                        
                        _logger.LogInformation("Created medical history for patient MaND: {MaND}, MaPhieuKham: {MaPhieuKham}", 
                            hoSo.MaND, phieuKhamBenh.MaPhieuKham);
                    }
                    else
                    {
                        // Cập nhật lịch sử nếu đã tồn tại
                        existingLichSu.NgayKham = phieuKhamBenh.NgayKham;
                        existingLichSu.ChuanDoan = ketQuaKham.ChuanDoan;
                        existingLichSu.KetQua = ketQuaKham.KetQua;
                        existingLichSu.GhiChu = ketQuaKham.GhiChu;
                        existingLichSu.MaKQKham = ketQuaKham.MaKQKham;
                        await _context.SaveChangesAsync();
                        
                        _logger.LogInformation("Updated medical history for patient MaND: {MaND}, MaPhieuKham: {MaPhieuKham}", 
                            hoSo.MaND, phieuKhamBenh.MaPhieuKham);
                    }
                }

                // Tạo thông báo cho bệnh nhân về kết quả khám
                if (phieuKhamBenh.DangKyLichKhamBenh?.HoSoSucKhoe != null && ketQuaKham != null)
                {
                    var hoSo = phieuKhamBenh.DangKyLichKhamBenh.HoSoSucKhoe;
                    var ngayKhamFormatted = phieuKhamBenh.NgayKham?.ToString("dd/MM/yyyy") ?? "N/A";
                    var chuanDoan = !string.IsNullOrWhiteSpace(ketQuaKham.ChuanDoan) ? ketQuaKham.ChuanDoan : "Chưa có";
                    var coToaThuoc = await _context.ToaThuocs.AnyAsync(tt => tt.MaKQKham == ketQuaKham.MaKQKham);
                    
                    var noiDung = $"Kết quả khám bệnh đã có sẵn! Ngày khám: {ngayKhamFormatted}. " +
                                  $"Chẩn đoán: {chuanDoan}. ";
                    
                    if (coToaThuoc)
                    {
                        noiDung += "Bạn có toa thuốc cần lấy. ";
                    }
                    
                    noiDung += "Vui lòng đăng nhập vào hệ thống để xem chi tiết kết quả khám và toa thuốc trong phần 'Lịch khám của tôi'.";

                    var thongBao = new ThongBao
                    {
                        NoiDung = noiDung,
                        NgayGui = DateTime.Now,
                        MaND = hoSo.MaND,
                        MaKQKham = ketQuaKham.MaKQKham
                    };

                    _context.ThongBaos.Add(thongBao);
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("Created notification for patient MaND: {MaND}, KetQuaKham: {MaKQKham}", 
                        hoSo.MaND, ketQuaKham.MaKQKham);
                }

                TempData["SuccessMessage"] = "Hoàn thành khám bệnh thành công! Bệnh nhân có thể xem kết quả khám và toa thuốc trong phần 'Lịch khám của tôi'.";
                return RedirectToAction("PatientDetail", new { id = phieuKhamBenh.MaLichKB });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error completing examination");
                ModelState.AddModelError("", "Có lỗi xảy ra khi hoàn thành khám bệnh. Vui lòng thử lại.");
                model.AvailableMedicines = await _context.Thuocs
                    .Include(t => t.KhoThuoc)
                    .Where(t => t.SoLuong > 0)
                    .OrderBy(t => t.TenThuoc)
                    .ToListAsync();
                return View(model);
            }
        }
    }
}

