using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Models.ViewModels;
using System.Text;
using Microsoft.AspNetCore.Http;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<BookingController> _logger;

        public BookingController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<BookingController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // Step 1: Chọn bệnh viện và chuyên khoa
        [HttpGet]
        public async Task<IActionResult> Step1()
        {
            var viewModel = new BookingStep1ViewModel
            {
                BenhViens = await _context.BenhViens.OrderBy(bv => bv.TenBV).ToListAsync(),
                ChuyenKhoas = await _context.ChuyenKhoas
                    .Include(ck => ck.BenhVien)
                    .OrderBy(ck => ck.TenCK)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Step1(BookingStep1ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.BenhViens = _context.BenhViens.OrderBy(bv => bv.TenBV).ToList();
                model.ChuyenKhoas = _context.ChuyenKhoas
                    .Include(ck => ck.BenhVien)
                    .OrderBy(ck => ck.TenCK)
                    .ToList();
                return View(model);
            }

            // Lưu vào session để sử dụng ở các bước tiếp theo
            HttpContext.Session.SetInt32("Booking_BenhVienId", model.SelectedBenhVienId!.Value);
            HttpContext.Session.SetInt32("Booking_ChuyenKhoaId", model.SelectedChuyenKhoaId!.Value);

            return RedirectToAction("Step2");
        }

        // Step 2: Chọn bác sĩ hoặc khám theo ngày
        [HttpGet]
        public async Task<IActionResult> Step2()
        {
            var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
            var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");

            if (!benhVienId.HasValue || !chuyenKhoaId.HasValue)
            {
                return RedirectToAction("Step1");
            }

            var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
            var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);

            // Lọc bác sĩ: phải thuộc chuyên khoa đã chọn VÀ chuyên khoa đó phải thuộc bệnh viện đã chọn
            var bacSis = await _context.BacSis
                .Include(bs => bs.ChuyenKhoa)
                .Where(bs => bs.MaCK == chuyenKhoaId.Value && 
                            bs.ChuyenKhoa != null && 
                            bs.ChuyenKhoa.MaBV == benhVienId.Value)
                .OrderBy(bs => bs.TenBS)
                .ToListAsync();

            var viewModel = new BookingStep2ViewModel
            {
                BenhVienId = benhVienId.Value,
                BenhVienTen = benhVien?.TenBV,
                ChuyenKhoaId = chuyenKhoaId.Value,
                ChuyenKhoaTen = chuyenKhoa?.TenCK,
                BacSis = bacSis
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Step2(BookingStep2ViewModel model)
        {
            _logger.LogInformation("Step2 POST - KhamTheoNgay: {KTN}, SelectedBacSiId: {BS}", 
                model.KhamTheoNgay, model.SelectedBacSiId);

            // Priority: If KhamTheoNgay is checked, use system assignment (-1)
            // Otherwise, require a specific doctor to be selected
            if (model.KhamTheoNgay)
            {
                // System will assign doctor automatically
                HttpContext.Session.SetInt32("Booking_BacSiId", -1);
                _logger.LogInformation("Step2 POST - Set bacSiId to -1 (KhamTheoNgay mode - system will assign)");
            }
            else
            {
                // User must select a specific doctor
                if (!model.SelectedBacSiId.HasValue || model.SelectedBacSiId.Value <= 0)
                {
                    _logger.LogWarning("Step2 POST - SelectedBacSiId is invalid. Value: {BS}, KhamTheoNgay: {KTN}", 
                        model.SelectedBacSiId, model.KhamTheoNgay);
                    
                    // Reload the view model with doctors list
                    var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
                    var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
                    
                    if (benhVienId.HasValue && chuyenKhoaId.HasValue)
                    {
                        var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
                        var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
                        
                        var bacSis = await _context.BacSis
                            .Where(bs => bs.MaCK == chuyenKhoaId.Value)
                            .Include(bs => bs.ChuyenKhoa)
                            .ToListAsync();
                        
                        model.BenhVienId = benhVienId.Value;
                        model.BenhVienTen = benhVien?.TenBV;
                        model.ChuyenKhoaId = chuyenKhoaId.Value;
                        model.ChuyenKhoaTen = chuyenKhoa?.TenCK;
                        model.BacSis = bacSis;
                    }
                    
                    ModelState.AddModelError("", "Vui lòng chọn bác sĩ hoặc chọn khám theo ngày (hệ thống tự phân công)");
                    return View(model);
                }
                
                // Verify the doctor exists
                var bacSi = await _context.BacSis.FindAsync(model.SelectedBacSiId.Value);
                if (bacSi == null)
                {
                    _logger.LogWarning("Step2 POST - Selected doctor not found. MaBS: {MaBS}", model.SelectedBacSiId.Value);
                    ModelState.AddModelError("", "Bác sĩ đã chọn không tồn tại. Vui lòng chọn lại.");
                    
                    // Reload the view model
                    var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
                    var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
                    
                    if (benhVienId.HasValue && chuyenKhoaId.HasValue)
                    {
                        var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
                        var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
                        
                        var bacSis = await _context.BacSis
                            .Where(bs => bs.MaCK == chuyenKhoaId.Value)
                            .Include(bs => bs.ChuyenKhoa)
                            .ToListAsync();
                        
                        model.BenhVienId = benhVienId.Value;
                        model.BenhVienTen = benhVien?.TenBV;
                        model.ChuyenKhoaId = chuyenKhoaId.Value;
                        model.ChuyenKhoaTen = chuyenKhoa?.TenCK;
                        model.BacSis = bacSis;
                    }
                    
                    return View(model);
                }
                
                // Save the selected doctor ID
                HttpContext.Session.SetInt32("Booking_BacSiId", model.SelectedBacSiId.Value);
                _logger.LogInformation("Step2 POST - Set bacSiId to {BS} (Selected doctor: {TenBS})", 
                    model.SelectedBacSiId.Value, bacSi.TenBS);
            }

            // Verify session was saved correctly
            var savedBacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");
            if (!savedBacSiId.HasValue)
            {
                _logger.LogError("Step2 POST - Failed to save bacSiId to session! SessionId: {SessionId}", 
                    HttpContext.Session.Id);
                ModelState.AddModelError("", "Có lỗi xảy ra khi lưu thông tin. Vui lòng thử lại.");
                
                // Reload the view model
                var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
                var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
                
                if (benhVienId.HasValue && chuyenKhoaId.HasValue)
                {
                    var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
                    var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
                    
                    var bacSis = await _context.BacSis
                        .Where(bs => bs.MaCK == chuyenKhoaId.Value)
                        .Include(bs => bs.ChuyenKhoa)
                        .ToListAsync();
                    
                    model.BenhVienId = benhVienId.Value;
                    model.BenhVienTen = benhVien?.TenBV;
                    model.ChuyenKhoaId = chuyenKhoaId.Value;
                    model.ChuyenKhoaTen = chuyenKhoa?.TenCK;
                    model.BacSis = bacSis;
                }
                
                return View(model);
            }
            
            _logger.LogInformation("Step2 POST - Successfully saved bacSiId: {BS} to session. SessionId: {SessionId}", 
                savedBacSiId.Value, HttpContext.Session.Id);

            return RedirectToAction("Step3");
        }

        // Step 3: Chọn ngày và giờ khám
        [HttpGet]
        public async Task<IActionResult> Step3()
        {
            var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
            var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
            var bacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");

            if (!benhVienId.HasValue || !chuyenKhoaId.HasValue)
            {
                return RedirectToAction("Step1");
            }

            var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
            var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
            BacSi? bacSi = null;
            if (bacSiId.HasValue && bacSiId.Value > 0)
            {
                bacSi = await _context.BacSis.FindAsync(bacSiId.Value);
                if (bacSi == null)
                {
                    _logger.LogWarning("Step3 GET - BacSi not found with MaBS={MaBS}. Redirecting to Step2", bacSiId.Value);
                    TempData["ErrorMessage"] = $"Không tìm thấy bác sĩ với mã {bacSiId.Value}. Vui lòng chọn lại.";
                    return RedirectToAction("Step2");
                }
                _logger.LogInformation("Step3 GET - Found BacSi: MaBS={MaBS}, TenBS={TenBS}", bacSi.MaBS, bacSi.TenBS);
            }

            var viewModel = new BookingStep3ViewModel
            {
                BenhVienId = benhVienId.Value,
                BenhVienTen = benhVien?.TenBV,
                ChuyenKhoaId = chuyenKhoaId.Value,
                ChuyenKhoaTen = chuyenKhoa?.TenCK,
                BacSiId = bacSiId > 0 ? bacSiId : null,
                BacSiTen = bacSi?.TenBS,
                KhamTheoNgay = bacSiId == -1
            };

            // Lấy các ngày có thể đặt lịch (30 ngày tới)
            var today = DateTime.Today;
            var availableDates = new List<DateTime>();
            for (int i = 1; i <= 30; i++)
            {
                var date = today.AddDays(i);
                // Chỉ lấy các ngày trong tuần (thứ 2 - thứ 6)
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                {
                    availableDates.Add(date);
                }
            }
            viewModel.AvailableDates = availableDates;

            // Tạo danh sách giờ khám có sẵn (tất cả các khung giờ)
            // Việc kiểm tra số lượng đăng ký sẽ được thực hiện ở client-side khi người dùng chọn ngày
            var morningSlots = new List<TimeSpan>();
            var afternoonSlots = new List<TimeSpan>();

            // Ca sáng: 7:00 - 11:30, mỗi 30 phút
            for (int hour = 7; hour <= 11; hour++)
            {
                morningSlots.Add(new TimeSpan(hour, 0, 0));
                if (hour < 11)
                {
                    morningSlots.Add(new TimeSpan(hour, 30, 0));
                }
            }

            // Ca chiều: 13:00 - 16:30, mỗi 30 phút
            for (int hour = 13; hour <= 16; hour++)
            {
                afternoonSlots.Add(new TimeSpan(hour, 0, 0));
                if (hour < 16)
                {
                    afternoonSlots.Add(new TimeSpan(hour, 30, 0));
                }
            }

            // Khởi tạo dictionary nếu chưa có
            if (viewModel.AvailableTimeSlots == null)
            {
                viewModel.AvailableTimeSlots = new Dictionary<string, List<TimeSpan>>();
            }

            viewModel.AvailableTimeSlots["Sáng"] = morningSlots;
            viewModel.AvailableTimeSlots["Chiều"] = afternoonSlots;

            // Lưu thông tin vào ViewBag để JavaScript có thể sử dụng
            ViewBag.ChuyenKhoaId = chuyenKhoaId.Value;
            ViewBag.BacSiId = bacSiId;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Step3(BookingStep3ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Reload available dates and time slots
                var today = DateTime.Today;
                var availableDates = new List<DateTime>();
                for (int i = 1; i <= 30; i++)
                {
                    var date = today.AddDays(i);
                    if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    {
                        availableDates.Add(date);
                    }
                }
                model.AvailableDates = availableDates;

                var morningSlots = new List<TimeSpan>();
                var afternoonSlots = new List<TimeSpan>();
                for (int hour = 7; hour <= 11; hour++)
                {
                    morningSlots.Add(new TimeSpan(hour, 0, 0));
                    if (hour < 11)
                    {
                        morningSlots.Add(new TimeSpan(hour, 30, 0));
                    }
                }
                for (int hour = 13; hour <= 16; hour++)
                {
                    afternoonSlots.Add(new TimeSpan(hour, 0, 0));
                    if (hour < 16)
                    {
                        afternoonSlots.Add(new TimeSpan(hour, 30, 0));
                    }
                }
                // Khởi tạo dictionary nếu chưa có
                if (model.AvailableTimeSlots == null)
                {
                    model.AvailableTimeSlots = new Dictionary<string, List<TimeSpan>>();
                }
                model.AvailableTimeSlots["Sáng"] = morningSlots;
                model.AvailableTimeSlots["Chiều"] = afternoonSlots;

                return View(model);
            }

            // Lưu thông tin vào session
            var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
            var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
            var bacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");

            _logger.LogInformation("Step3 POST - Session check: BV={BV}, CK={CK}, BS={BS}, SessionId={SessionId}",
                benhVienId, chuyenKhoaId, bacSiId, HttpContext.Session.Id);

            if (!bacSiId.HasValue)
            {
                _logger.LogWarning("Step3 POST - bacSiId is missing from session! Redirecting to Step2");
                TempData["ErrorMessage"] = "Vui lòng chọn bác sĩ hoặc khám theo ngày.";
                return RedirectToAction("Step2");
            }

            // Kiểm tra bacSiId hợp lệ (phải là -1 hoặc > 0)
            if (bacSiId.Value != -1 && bacSiId.Value <= 0)
            {
                _logger.LogWarning("Step3 POST - Invalid bacSiId value: {BS}. Redirecting to Step2", bacSiId.Value);
                TempData["ErrorMessage"] = "Thông tin bác sĩ không hợp lệ. Vui lòng chọn lại.";
                return RedirectToAction("Step2");
            }

            var ngayKham = model.SelectedDate!.Value.Date;
            var gioKham = model.SelectedGioKham!.Value;

            // Kiểm tra xem khung giờ đã đầy chưa (tối đa 2 người mỗi khung giờ)
            var bookingCount = await GetBookingCountInTimeSlot(ngayKham, gioKham, chuyenKhoaId.Value, bacSiId);
            if (bookingCount >= 2)
            {
                _logger.LogWarning("Step3 POST - Time slot is full. Date: {Date}, Time: {Time}, Count: {Count}", 
                    ngayKham, gioKham, bookingCount);
                TempData["ErrorMessage"] = "Khung giờ này đã đầy. Vui lòng chọn khung giờ khác.";
                
                // Reload form data
                var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
                var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
                BacSi? bacSi = null;
                if (bacSiId.Value > 0)
                {
                    bacSi = await _context.BacSis.FindAsync(bacSiId.Value);
                }

                model.BenhVienId = benhVienId.Value;
                model.BenhVienTen = benhVien?.TenBV;
                model.ChuyenKhoaId = chuyenKhoaId.Value;
                model.ChuyenKhoaTen = chuyenKhoa?.TenCK;
                model.BacSiId = bacSiId > 0 ? bacSiId : null;
                model.BacSiTen = bacSi?.TenBS;
                model.KhamTheoNgay = bacSiId == -1;

                // Reload available dates and time slots
                var today = DateTime.Today;
                var availableDates = new List<DateTime>();
                for (int i = 1; i <= 30; i++)
                {
                    var date = today.AddDays(i);
                    if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    {
                        availableDates.Add(date);
                    }
                }
                model.AvailableDates = availableDates;

                var morningSlots = new List<TimeSpan>();
                var afternoonSlots = new List<TimeSpan>();
                for (int hour = 7; hour <= 11; hour++)
                {
                    morningSlots.Add(new TimeSpan(hour, 0, 0));
                    if (hour < 11)
                    {
                        morningSlots.Add(new TimeSpan(hour, 30, 0));
                    }
                }
                for (int hour = 13; hour <= 16; hour++)
                {
                    afternoonSlots.Add(new TimeSpan(hour, 0, 0));
                    if (hour < 16)
                    {
                        afternoonSlots.Add(new TimeSpan(hour, 30, 0));
                    }
                }
                if (model.AvailableTimeSlots == null)
                {
                    model.AvailableTimeSlots = new Dictionary<string, List<TimeSpan>>();
                }
                model.AvailableTimeSlots["Sáng"] = morningSlots;
                model.AvailableTimeSlots["Chiều"] = afternoonSlots;

                return View(model);
            }

            // Đảm bảo bacSiId vẫn được lưu trong session (re-save để chắc chắn)
            HttpContext.Session.SetInt32("Booking_BacSiId", bacSiId.Value);

            // Lưu vào session
            HttpContext.Session.SetString("Booking_NgayKham", ngayKham.ToString("yyyy-MM-dd"));
            HttpContext.Session.SetString("Booking_GioKham", gioKham.ToString(@"hh\:mm"));
            HttpContext.Session.SetString("Booking_CaKham", model.SelectedCaKham!);

            _logger.LogInformation("Step3 POST - Saved to session. NK={NK}, GK={GK}, Ca={Ca}, BS={BS}, SessionId={SessionId}",
                ngayKham, gioKham, model.SelectedCaKham, bacSiId.Value, HttpContext.Session.Id);

            return RedirectToAction("Step4");
        }

        // Step 4: Chọn hồ sơ bệnh nhân
        [HttpGet]
        public async Task<IActionResult> Step4()
        {
            var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
            var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
            var bacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");
            var ngayKhamStr = HttpContext.Session.GetString("Booking_NgayKham");
            var gioKhamStr = HttpContext.Session.GetString("Booking_GioKham");
            var caKham = HttpContext.Session.GetString("Booking_CaKham");

            _logger.LogInformation("Step4 GET - Session check: BV={BV}, CK={CK}, BS={BS}, NK={NK}, GK={GK}, SessionId={SessionId}",
                benhVienId, chuyenKhoaId, bacSiId, ngayKhamStr, gioKhamStr, HttpContext.Session.Id);

            if (!benhVienId.HasValue || !chuyenKhoaId.HasValue || string.IsNullOrEmpty(ngayKhamStr) || string.IsNullOrEmpty(gioKhamStr))
            {
                _logger.LogWarning("Step4 GET - Session invalid, redirecting to Step1. BV={BV}, CK={CK}, NK={NK}, GK={GK}",
                    benhVienId, chuyenKhoaId, ngayKhamStr, gioKhamStr);
                return RedirectToAction("Step1");
            }

            if (bacSiId.HasValue)
            {
                if (bacSiId.Value == -1)
                {
                    _logger.LogInformation("Step4 GET - KhamTheoNgay mode (bacSiId = -1)");
                }
                else if (bacSiId.Value > 0)
                {
                    _logger.LogInformation("Step4 GET - Selected specific doctor (bacSiId = {BS})", bacSiId.Value);
                }
            }
            else
            {
                _logger.LogWarning("Step4 GET - bacSiId is null in session");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
            var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
            BacSi? bacSi = null;
            if (bacSiId.HasValue && bacSiId.Value > 0)
            {
                bacSi = await _context.BacSis.FindAsync(bacSiId.Value);
            }

            var ngayKham = DateTime.Parse(ngayKhamStr);
            var gioKham = TimeSpan.Parse(gioKhamStr);

            // Lấy danh sách hồ sơ sức khỏe của người dùng
            var hoSoSucKhoes = await _context.HoSoSucKhoes
                .Where(hs => hs.MaND == user.MaND.Value)
                .OrderBy(hs => hs.HoTen)
                .ToListAsync();

            var viewModel = new BookingStep4ViewModel
            {
                BenhVienId = benhVienId.Value,
                BenhVienTen = benhVien?.TenBV,
                ChuyenKhoaId = chuyenKhoaId.Value,
                ChuyenKhoaTen = chuyenKhoa?.TenCK,
                BacSiId = bacSiId > 0 ? bacSiId : null,
                BacSiTen = bacSi?.TenBS,
                SelectedDate = ngayKham,
                SelectedCaKham = caKham,
                SelectedGioKham = gioKham,
                HoSoSucKhoes = hoSoSucKhoes,
                KhamTheoNgay = bacSiId == -1
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Step4(BookingStep4ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null || !user.MaND.HasValue)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Load lại đầy đủ thông tin từ session
                var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
                var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
                var bacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");
                var ngayKhamStr = HttpContext.Session.GetString("Booking_NgayKham");
                var gioKhamStr = HttpContext.Session.GetString("Booking_GioKham");
                var caKham = HttpContext.Session.GetString("Booking_CaKham");

                if (benhVienId.HasValue && chuyenKhoaId.HasValue && !string.IsNullOrEmpty(ngayKhamStr) && !string.IsNullOrEmpty(gioKhamStr))
                {
                    var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
                    var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
                    BacSi? bacSi = null;
                    if (bacSiId.HasValue && bacSiId.Value > 0)
                    {
                        bacSi = await _context.BacSis.FindAsync(bacSiId.Value);
                    }

                    var ngayKham = DateTime.Parse(ngayKhamStr);
                    var gioKham = TimeSpan.Parse(gioKhamStr);

                    model.BenhVienId = benhVienId.Value;
                    model.BenhVienTen = benhVien?.TenBV;
                    model.ChuyenKhoaId = chuyenKhoaId.Value;
                    model.ChuyenKhoaTen = chuyenKhoa?.TenCK;
                    model.BacSiId = bacSiId > 0 ? bacSiId : null;
                    model.BacSiTen = bacSi?.TenBS;
                    model.SelectedDate = ngayKham;
                    model.SelectedCaKham = caKham;
                    model.SelectedGioKham = gioKham;
                    model.KhamTheoNgay = bacSiId == -1;
                }

                model.HoSoSucKhoes = await _context.HoSoSucKhoes
                    .Where(hs => hs.MaND == user.MaND.Value)
                    .OrderBy(hs => hs.HoTen)
                    .ToListAsync();

                return View(model);
            }

            var user2 = await _userManager.GetUserAsync(User);
            if (user2 == null || !user2.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            // Kiểm tra hồ sơ có thuộc tài khoản không
            var hoSo = await _context.HoSoSucKhoes
                .FirstOrDefaultAsync(hs => hs.MaHS == model.SelectedHoSoId && hs.MaND == user2.MaND.Value);

            if (hoSo == null)
            {
                ModelState.AddModelError("", "Hồ sơ không hợp lệ hoặc không thuộc tài khoản của bạn.");
                
                // Load lại đầy đủ thông tin từ session
                var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
                var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
                var bacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");
                var ngayKhamStr = HttpContext.Session.GetString("Booking_NgayKham");
                var gioKhamStr = HttpContext.Session.GetString("Booking_GioKham");
                var caKham = HttpContext.Session.GetString("Booking_CaKham");

                if (benhVienId.HasValue && chuyenKhoaId.HasValue && !string.IsNullOrEmpty(ngayKhamStr) && !string.IsNullOrEmpty(gioKhamStr))
                {
                    var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
                    var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
                    BacSi? bacSi = null;
                    if (bacSiId.HasValue && bacSiId.Value > 0)
                    {
                        bacSi = await _context.BacSis.FindAsync(bacSiId.Value);
                    }

                    var ngayKham = DateTime.Parse(ngayKhamStr);
                    var gioKham = TimeSpan.Parse(gioKhamStr);

                    model.BenhVienId = benhVienId.Value;
                    model.BenhVienTen = benhVien?.TenBV;
                    model.ChuyenKhoaId = chuyenKhoaId.Value;
                    model.ChuyenKhoaTen = chuyenKhoa?.TenCK;
                    model.BacSiId = bacSiId > 0 ? bacSiId : null;
                    model.BacSiTen = bacSi?.TenBS;
                    model.SelectedDate = ngayKham;
                    model.SelectedCaKham = caKham;
                    model.SelectedGioKham = gioKham;
                    model.KhamTheoNgay = bacSiId == -1;
                }

                model.HoSoSucKhoes = await _context.HoSoSucKhoes
                    .Where(hs => hs.MaND == user2.MaND.Value)
                    .OrderBy(hs => hs.HoTen)
                    .ToListAsync();

                return View(model);
            }

            // Kiểm tra đã có lịch cùng ngày/giờ chưa
            try
            {
                var benhVienId2 = HttpContext.Session.GetInt32("Booking_BenhVienId");
                var ngayKhamStr2 = HttpContext.Session.GetString("Booking_NgayKham");
                var gioKhamStr2 = HttpContext.Session.GetString("Booking_GioKham");

                _logger.LogInformation("Step4 POST - Checking existing booking. HoSoId: {HoSoId}, NgayKham: {NK}, GioKham: {GK}",
                    model.SelectedHoSoId, ngayKhamStr2, gioKhamStr2);

                if (ngayKhamStr2 != null && gioKhamStr2 != null)
            {
                    var ngayKham = DateTime.Parse(ngayKhamStr2);
                    var gioKham = TimeSpan.Parse(gioKhamStr2);

                var existingBooking = await _context.DangKyLichKhamBenhs
                    .Include(dk => dk.PhieuKhamBenhs)
                        .ThenInclude(pk => pk.ThanhToans)
                            .ThenInclude(tt => tt.TrangThaiTT)
                    .FirstOrDefaultAsync(dk => dk.MaHS == model.SelectedHoSoId &&
                                               dk.NgayKham.HasValue &&
                                               dk.NgayKham.Value.Date == ngayKham.Date &&
                                               dk.GioKham == gioKham &&
                                               !dk.PhieuKhamBenhs.Any(pk => pk.ThanhToans.Any(tt => tt.TrangThaiTT != null && tt.TrangThaiTT.TenTrangThaiTT == "Đã hủy")));

                if (existingBooking != null)
                {
                        _logger.LogWarning("Step4 POST - Existing booking found. HoSoId: {HoSoId}, NgayKham: {NK}, GioKham: {GK}",
                            model.SelectedHoSoId, ngayKham, gioKham);
                    ModelState.AddModelError("", "Hồ sơ này đã có lịch khám vào ngày và giờ đã chọn.");
                        
                        // Load lại đầy đủ thông tin từ session
                        var chuyenKhoaId2 = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
                        var bacSiId2 = HttpContext.Session.GetInt32("Booking_BacSiId");
                        var caKham2 = HttpContext.Session.GetString("Booking_CaKham");

                        _logger.LogInformation("Step4 POST - Reloading form data. BV: {BV}, CK: {CK}, BS: {BS}",
                            benhVienId2, chuyenKhoaId2, bacSiId2);

                        if (benhVienId2.HasValue && chuyenKhoaId2.HasValue)
                        {
                            var benhVien = await _context.BenhViens.FindAsync(benhVienId2.Value);
                            var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId2.Value);
                            BacSi? bacSi = null;
                            if (bacSiId2.HasValue && bacSiId2.Value > 0)
                            {
                                bacSi = await _context.BacSis.FindAsync(bacSiId2.Value);
                                _logger.LogInformation("Step4 POST - Loaded BacSi: {BS} - {TenBS}", bacSiId2.Value, bacSi?.TenBS);
                            }
                            else if (bacSiId2 == -1)
                            {
                                _logger.LogInformation("Step4 POST - KhamTheoNgay mode (bacSiId = -1)");
                            }

                            model.BenhVienId = benhVienId2.Value;
                            model.BenhVienTen = benhVien?.TenBV;
                            model.ChuyenKhoaId = chuyenKhoaId2.Value;
                            model.ChuyenKhoaTen = chuyenKhoa?.TenCK;
                            model.BacSiId = bacSiId2 > 0 ? bacSiId2 : null;
                            model.BacSiTen = bacSi?.TenBS;
                            model.SelectedDate = ngayKham;
                            model.SelectedCaKham = caKham2;
                            model.SelectedGioKham = gioKham;
                            model.KhamTheoNgay = bacSiId2 == -1;
                        }

                    model.HoSoSucKhoes = await _context.HoSoSucKhoes
                        .Where(hs => hs.MaND == user2.MaND.Value)
                        .OrderBy(hs => hs.HoTen)
                        .ToListAsync();

                    return View(model);
                }
            }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Step4 POST - Exception when checking existing booking. HoSoId: {HoSoId}",
                    model.SelectedHoSoId);
                // Không block flow nếu có lỗi khi kiểm tra existing booking
                // Tiếp tục với flow bình thường
            }

            // Đến đây tất cả validation đã pass - Lưu vào session và redirect đến Confirmation
            try
            {
                // Đảm bảo tất cả session values từ các bước trước vẫn còn
                var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
                var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
                var bacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");
                var ngayKhamStr = HttpContext.Session.GetString("Booking_NgayKham");
                var gioKhamStr = HttpContext.Session.GetString("Booking_GioKham");

                _logger.LogInformation("Step4 POST - Before saving session. BV: {BV}, CK: {CK}, BS: {BS}, NK: {NK}, GK: {GK}, HoSoId: {HS}, SessionId: {SessionId}",
                    benhVienId, chuyenKhoaId, bacSiId, ngayKhamStr, gioKhamStr, model.SelectedHoSoId, HttpContext.Session.Id);

                // Kiểm tra tất cả session values cần thiết - bacSiId có thể là -1 (khám theo ngày) hoặc > 0 (chọn bác sĩ cụ thể)
                if (!benhVienId.HasValue || !chuyenKhoaId.HasValue || !bacSiId.HasValue || string.IsNullOrEmpty(ngayKhamStr) || string.IsNullOrEmpty(gioKhamStr))
                {
                    _logger.LogWarning("Step4 POST - Session values missing before saving. BV: {BV}, CK: {CK}, BS: {BS}, NK: {NK}, GK: {GK}. Redirecting to Step1",
                        benhVienId, chuyenKhoaId, bacSiId, ngayKhamStr, gioKhamStr);
                    TempData["ErrorMessage"] = "Phiên đăng ký đã hết hạn. Vui lòng bắt đầu lại từ đầu.";
                    return RedirectToAction("Step1");
                }

                // Log bacSiId để debug
                if (bacSiId.Value == -1)
                {
                    _logger.LogInformation("Step4 POST - KhamTheoNgay mode (bacSiId = -1)");
                }
                else if (bacSiId.Value > 0)
                {
                    _logger.LogInformation("Step4 POST - Selected specific doctor (bacSiId = {BS})", bacSiId.Value);
                }
                else
                {
                    _logger.LogWarning("Step4 POST - Invalid bacSiId value: {BS}. Must be -1 or > 0", bacSiId.Value);
                    TempData["ErrorMessage"] = "Thông tin bác sĩ không hợp lệ. Vui lòng bắt đầu lại từ đầu.";
                    return RedirectToAction("Step1");
                }

                // Đảm bảo bacSiId vẫn được lưu trong session (re-save để chắc chắn)
                HttpContext.Session.SetInt32("Booking_BacSiId", bacSiId.Value);
                
                // Lưu thông tin Step4 vào session
            HttpContext.Session.SetInt32("Booking_HoSoId", model.SelectedHoSoId!.Value);
            HttpContext.Session.SetString("Booking_LyDoKham", model.LyDoKham ?? "");
            HttpContext.Session.SetString("Booking_TrieuChung", model.TrieuChung ?? "");

                // Verify session was saved
                var savedHoSoId = HttpContext.Session.GetInt32("Booking_HoSoId");
                var savedBacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");
                if (!savedHoSoId.HasValue || savedHoSoId.Value != model.SelectedHoSoId.Value || !savedBacSiId.HasValue || savedBacSiId.Value != bacSiId.Value)
                {
                    _logger.LogError("Step4 POST - Failed to save session. HoSoId: Expected={Expected}, Got={Got}; BacSiId: Expected={BSExpected}, Got={BSGot}",
                        model.SelectedHoSoId.Value, savedHoSoId, bacSiId.Value, savedBacSiId);
                    ModelState.AddModelError("", "Có lỗi xảy ra khi lưu thông tin. Vui lòng thử lại.");
                    
                    // Load lại form
                    var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
                    var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
                    BacSi? bacSi = null;
                    if (bacSiId.Value > 0)
                    {
                        bacSi = await _context.BacSis.FindAsync(bacSiId.Value);
                    }
                    var ngayKham = DateTime.Parse(ngayKhamStr);
                    var gioKham = TimeSpan.Parse(gioKhamStr);
                    var caKham = HttpContext.Session.GetString("Booking_CaKham");

                    model.BenhVienId = benhVienId.Value;
                    model.BenhVienTen = benhVien?.TenBV;
                    model.ChuyenKhoaId = chuyenKhoaId.Value;
                    model.ChuyenKhoaTen = chuyenKhoa?.TenCK;
                    model.BacSiId = bacSiId.Value > 0 ? bacSiId : null;
                    model.BacSiTen = bacSi?.TenBS;
                    model.SelectedDate = ngayKham;
                    model.SelectedCaKham = caKham;
                    model.SelectedGioKham = gioKham;
                    model.KhamTheoNgay = bacSiId.Value == -1;
                    model.HoSoSucKhoes = await _context.HoSoSucKhoes
                        .Where(hs => hs.MaND == user2.MaND.Value)
                        .OrderBy(hs => hs.HoTen)
                        .ToListAsync();
                    return View(model);
                }

                // Commit session để đảm bảo dữ liệu được lưu trước khi redirect
                await HttpContext.Session.CommitAsync();
                
                // Verify lại sau khi commit
                var verifyHoSoId = HttpContext.Session.GetInt32("Booking_HoSoId");
                var verifyBacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");
                var verifyBenhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
                var verifyChuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
                var verifyNgayKham = HttpContext.Session.GetString("Booking_NgayKham");
                var verifyGioKham = HttpContext.Session.GetString("Booking_GioKham");
                
                _logger.LogInformation("Step4 POST - After commit session. HoSoId: {HS} (expected: {HSExp}), BacSiId: {BS} (expected: {BSExp}), BV: {BV}, CK: {CK}, NK: {NK}, GK: {GK}, SessionId: {SessionId}", 
                    verifyHoSoId, model.SelectedHoSoId.Value, verifyBacSiId, bacSiId.Value, verifyBenhVienId, verifyChuyenKhoaId, verifyNgayKham, verifyGioKham, HttpContext.Session.Id);

                // Kiểm tra lại một lần nữa trước khi redirect
                if (!verifyHoSoId.HasValue || verifyHoSoId.Value != model.SelectedHoSoId.Value || 
                    !verifyBacSiId.HasValue || verifyBacSiId.Value != bacSiId.Value ||
                    !verifyBenhVienId.HasValue || !verifyChuyenKhoaId.HasValue || 
                    string.IsNullOrEmpty(verifyNgayKham) || string.IsNullOrEmpty(verifyGioKham))
                {
                    _logger.LogError("Step4 POST - Session verification failed after commit! Redirecting to Step1");
                    TempData["ErrorMessage"] = "Có lỗi xảy ra khi lưu thông tin. Vui lòng thử lại.";
                    return RedirectToAction("Step1");
                }

                _logger.LogInformation("Step4 POST - Successfully saved and verified session. Redirecting to Confirmation. HoSoId: {HoSoId}, BacSiId: {BS}, SessionId: {SessionId}", 
                    model.SelectedHoSoId.Value, bacSiId.Value, HttpContext.Session.Id);

                // Redirect đến trang xác nhận (Confirmation)
            return RedirectToAction("Confirmation");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Step4 POST - Exception occurred. HoSoId: {HoSoId}", model.SelectedHoSoId);
                ModelState.AddModelError("", "Có lỗi xảy ra khi lưu thông tin. Vui lòng thử lại.");
                
                // Load lại form với đầy đủ thông tin
                var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
                var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
                var bacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");
                var ngayKhamStr = HttpContext.Session.GetString("Booking_NgayKham");
                var gioKhamStr = HttpContext.Session.GetString("Booking_GioKham");
                var caKham = HttpContext.Session.GetString("Booking_CaKham");

                if (benhVienId.HasValue && chuyenKhoaId.HasValue && !string.IsNullOrEmpty(ngayKhamStr) && !string.IsNullOrEmpty(gioKhamStr))
                {
                    var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
                    var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
                    BacSi? bacSi = null;
                    if (bacSiId.HasValue && bacSiId.Value > 0)
                    {
                        bacSi = await _context.BacSis.FindAsync(bacSiId.Value);
                    }
                    var ngayKham = DateTime.Parse(ngayKhamStr);
                    var gioKham = TimeSpan.Parse(gioKhamStr);

                    model.BenhVienId = benhVienId.Value;
                    model.BenhVienTen = benhVien?.TenBV;
                    model.ChuyenKhoaId = chuyenKhoaId.Value;
                    model.ChuyenKhoaTen = chuyenKhoa?.TenCK;
                    model.BacSiId = bacSiId > 0 ? bacSiId : null;
                    model.BacSiTen = bacSi?.TenBS;
                    model.SelectedDate = ngayKham;
                    model.SelectedCaKham = caKham;
                    model.SelectedGioKham = gioKham;
                    model.KhamTheoNgay = bacSiId == -1;
                }

                model.HoSoSucKhoes = await _context.HoSoSucKhoes
                    .Where(hs => hs.MaND == user2.MaND.Value)
                    .OrderBy(hs => hs.HoTen)
                    .ToListAsync();
                return View(model);
            }
        }

        // Xác nhận thông tin
        [HttpGet]
        public async Task<IActionResult> Confirmation()
        {
            try
        {
            var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
            var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
            var bacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");
            var hoSoId = HttpContext.Session.GetInt32("Booking_HoSoId");
            var ngayKhamStr = HttpContext.Session.GetString("Booking_NgayKham");
            var gioKhamStr = HttpContext.Session.GetString("Booking_GioKham");
            var caKham = HttpContext.Session.GetString("Booking_CaKham");
            var lyDoKham = HttpContext.Session.GetString("Booking_LyDoKham");
            var trieuChung = HttpContext.Session.GetString("Booking_TrieuChung");

                _logger.LogInformation("Confirmation GET - Session check: BV={BV}, CK={CK}, BS={BS}, HS={HS}, NK={NK}, GK={GK}, Ca={Ca}, SessionId={SessionId}, IsAvailable={IsAvailable}",
                    benhVienId, chuyenKhoaId, bacSiId, hoSoId, ngayKhamStr, gioKhamStr, caKham, HttpContext.Session.Id, HttpContext.Session.IsAvailable);

                // Kiểm tra session values - nếu thiếu thì redirect về Step1
                // bacSiId có thể là -1 (khám theo ngày) hoặc > 0 (chọn bác sĩ cụ thể), nhưng phải có giá trị
                if (!benhVienId.HasValue || !chuyenKhoaId.HasValue || !bacSiId.HasValue || !hoSoId.HasValue ||
                string.IsNullOrEmpty(ngayKhamStr) || string.IsNullOrEmpty(gioKhamStr))
            {
                    _logger.LogWarning("Confirmation GET - Session invalid, redirecting to Step1. BV={BV}, CK={CK}, BS={BS}, HS={HS}, NK={NK}, GK={GK}",
                        benhVienId, chuyenKhoaId, bacSiId, hoSoId, ngayKhamStr, gioKhamStr);
                    TempData["ErrorMessage"] = "Phiên đăng ký đã hết hạn. Vui lòng bắt đầu lại từ đầu.";
                    return RedirectToAction("Step1");
                }

                // Kiểm tra bacSiId hợp lệ (phải là -1 hoặc > 0)
                if (bacSiId.Value != -1 && bacSiId.Value <= 0)
                {
                    _logger.LogWarning("Confirmation GET - Invalid bacSiId value: {BS}. Redirecting to Step1", bacSiId.Value);
                    TempData["ErrorMessage"] = "Thông tin bác sĩ không hợp lệ. Vui lòng bắt đầu lại từ đầu.";
                return RedirectToAction("Step1");
            }

            var benhVien = await _context.BenhViens.FindAsync(benhVienId.Value);
            var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(chuyenKhoaId.Value);
            var hoSo = await _context.HoSoSucKhoes.FindAsync(hoSoId.Value);
            BacSi? bacSi = null;
            if (bacSiId.HasValue && bacSiId.Value > 0)
            {
                bacSi = await _context.BacSis.FindAsync(bacSiId.Value);
                    if (bacSi == null)
                    {
                        _logger.LogWarning("Confirmation GET - BacSi not found with MaBS={MaBS}. Redirecting to Step1", bacSiId.Value);
                        TempData["ErrorMessage"] = $"Không tìm thấy bác sĩ với mã {bacSiId.Value}. Vui lòng bắt đầu lại từ đầu.";
                        return RedirectToAction("Step1");
                    }
                    _logger.LogInformation("Confirmation GET - Found BacSi: MaBS={MaBS}, TenBS={TenBS}", bacSi.MaBS, bacSi.TenBS);
                }

                if (benhVien == null || chuyenKhoa == null || hoSo == null)
                {
                    _logger.LogWarning("Confirmation GET - Invalid data. BV={BV}, CK={CK}, HS={HS}", benhVien, chuyenKhoa, hoSo);
                    TempData["ErrorMessage"] = "Không tìm thấy thông tin đăng ký. Vui lòng bắt đầu lại từ đầu.";
                    return RedirectToAction("Step1");
            }

            var ngayKham = DateTime.Parse(ngayKhamStr);
            var gioKham = TimeSpan.Parse(gioKhamStr);

                // Lấy phòng khám từ chuyên khoa
            var phongKham = await _context.PhongKhams
                    .Where(pk => pk.MaCK == chuyenKhoaId.Value)
                    .FirstOrDefaultAsync();

            if (phongKham == null)
            {
                    _logger.LogWarning("Confirmation GET - No phong khám found for chuyen khoa: {CK} ({TenCK})", 
                        chuyenKhoaId.Value, chuyenKhoa?.TenCK);
                    // Cho phép tiếp tục flow, phòng khám có thể được tạo sau hoặc hiển thị "Chưa có phòng khám"
                }
                else
                {
                    _logger.LogInformation("Confirmation GET - Found phong khám: MaPK={MaPK}, TenPK={TenPK} for chuyen khoa: {CK}", 
                        phongKham.MaPK, phongKham.TenPK, chuyenKhoaId.Value);
            }

            var viewModel = new BookingConfirmationViewModel
            {
                HoTenBenhNhan = hoSo?.HoTen,
                NgaySinh = hoSo?.NgaySinh,
                GioiTinh = hoSo?.GioiTinh,
                ChuyenKhoaTen = chuyenKhoa?.TenCK,
                BacSiTen = bacSi?.TenBS ?? "Hệ thống tự phân công",
                NgayKham = ngayKham,
                GioKham = gioKham,
                CaKham = caKham,
                ChiPhiDuKien = 200000, // Giá mặc định
                LyDoKham = lyDoKham,
                TrieuChung = trieuChung,
                BenhVienTen = benhVien?.TenBV,
                MaBV = benhVienId.Value,
                PhongKhamTen = phongKham?.TenPK,
                MaPK = phongKham?.MaPK
            };

                _logger.LogInformation("Confirmation GET - Successfully loaded viewModel. Redirecting to view.");
            return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Confirmation GET - Exception occurred");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải thông tin xác nhận. Vui lòng thử lại.";
                return RedirectToAction("Step1");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Confirmation")]
        public async Task<IActionResult> ConfirmBooking()
        {
            var benhVienId = HttpContext.Session.GetInt32("Booking_BenhVienId");
            var chuyenKhoaId = HttpContext.Session.GetInt32("Booking_ChuyenKhoaId");
            var bacSiId = HttpContext.Session.GetInt32("Booking_BacSiId");
            var hoSoId = HttpContext.Session.GetInt32("Booking_HoSoId");
            var ngayKhamStr = HttpContext.Session.GetString("Booking_NgayKham");
            var gioKhamStr = HttpContext.Session.GetString("Booking_GioKham");
            var caKham = HttpContext.Session.GetString("Booking_CaKham");
            var lyDoKham = HttpContext.Session.GetString("Booking_LyDoKham");
            var trieuChung = HttpContext.Session.GetString("Booking_TrieuChung");

            if (!benhVienId.HasValue || !chuyenKhoaId.HasValue || !hoSoId.HasValue ||
                string.IsNullOrEmpty(ngayKhamStr) || string.IsNullOrEmpty(gioKhamStr))
            {
                return RedirectToAction("Step1");
            }

            // Tạo đăng ký lịch khám
            var ngayKham = DateTime.Parse(ngayKhamStr);
            var gioKham = TimeSpan.Parse(gioKhamStr);

            // Tạo booking code
            var bookingCode = GenerateBookingCode();

            // Lấy phòng khám từ chuyên khoa
            var phongKham = await _context.PhongKhams
                .Where(pk => pk.MaCK == chuyenKhoaId.Value)
                .FirstOrDefaultAsync();

            // Kiểm tra nếu không có phòng khám cho chuyên khoa này
            if (phongKham == null)
            {
                _logger.LogWarning("ConfirmBooking POST - No phong khám found for chuyen khoa: {CK}", chuyenKhoaId.Value);
                TempData["ErrorMessage"] = $"Chuyên khoa chưa có phòng khám. Vui lòng liên hệ quản trị viên để tạo phòng khám trước khi đăng ký.";
                return RedirectToAction("Step1");
            }

            // Lấy loại khám mặc định (hoặc tạo mới)
            var loaiKham = await _context.LoaiKhamBenhs.FirstOrDefaultAsync();
            if (loaiKham == null)
            {
                loaiKham = new LoaiKhamBenh
                {
                    KhamTheoLichHen = true,
                    KhamTheoChuyenKhoa = true,
                    KhamTheoNgay = bacSiId == -1
                };
                _context.LoaiKhamBenhs.Add(loaiKham);
                await _context.SaveChangesAsync();
            }

            var dangKyLichKham = new DangKyLichKhamBenh
            {
                NgayKham = ngayKham,
                GioKham = gioKham,
                CaKham = caKham,
                MaHS = hoSoId.Value,
                MaLoaiKham = loaiKham.MaLoaiKham,
                MaCK = chuyenKhoaId.Value,
                MaBS = bacSiId > 0 ? bacSiId : null,
                MaBV = benhVienId.Value,
                BookingCode = bookingCode,
                LyDoKham = lyDoKham,
                TrieuChung = trieuChung
            };

            _context.DangKyLichKhamBenhs.Add(dangKyLichKham);
            await _context.SaveChangesAsync();

            // Chuyển đến trang thanh toán
            return RedirectToAction("Payment", new { id = dangKyLichKham.MaLichKB });
        }

        // Thanh toán
        [HttpGet]
        public async Task<IActionResult> Payment(int id)
        {
            var dangKyLichKham = await _context.DangKyLichKhamBenhs
                .Include(dk => dk.HoSoSucKhoe)
                .Include(dk => dk.ChuyenKhoa)
                .Include(dk => dk.BacSi)
                .Include(dk => dk.BenhVien)
                .FirstOrDefaultAsync(dk => dk.MaLichKB == id);

            if (dangKyLichKham == null)
            {
                return NotFound();
            }

            var viewModel = new PaymentViewModel
            {
                MaLichKB = id,
                BookingCode = dangKyLichKham.BookingCode,
                SoTien = 200000, // Giá mặc định
                HoTenBenhNhan = dangKyLichKham.HoSoSucKhoe?.HoTen,
                NgayKham = dangKyLichKham.NgayKham,
                GioKham = dangKyLichKham.GioKham,
                BenhVienTen = dangKyLichKham.BenhVien?.TenBV,
                ChuyenKhoaTen = dangKyLichKham.ChuyenKhoa?.TenCK,
                BacSiTen = dangKyLichKham.BacSi?.TenBS ?? "Hệ thống tự phân công",
                CaKham = dangKyLichKham.CaKham,
                PhuongThucThanhToans = await _context.PhuongThucThanhToans.ToListAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Payment(PaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.PhuongThucThanhToans = await _context.PhuongThucThanhToans.ToListAsync();
                return View(model);
            }

            var dangKyLichKham = await _context.DangKyLichKhamBenhs
                .Include(dk => dk.HoSoSucKhoe)
                .FirstOrDefaultAsync(dk => dk.MaLichKB == model.MaLichKB);

            if (dangKyLichKham == null)
            {
                return NotFound();
            }

            // Tạo phiếu khám bệnh
            // Lấy phòng khám từ chuyên khoa
            var phongKham = await _context.PhongKhams
                .Where(pk => pk.MaCK == dangKyLichKham.MaCK)
                .FirstOrDefaultAsync();

            // Kiểm tra nếu không có phòng khám cho chuyên khoa này
            if (phongKham == null)
            {
                _logger.LogWarning("Payment POST - No phong khám found for chuyen khoa: {CK}", dangKyLichKham.MaCK);
                ModelState.AddModelError("", $"Chuyên khoa '{dangKyLichKham.ChuyenKhoa?.TenCK}' chưa có phòng khám. Vui lòng liên hệ quản trị viên để tạo phòng khám trước khi đăng ký.");
                model.PhuongThucThanhToans = await _context.PhuongThucThanhToans.ToListAsync();
                return View(model);
            }

            // Lấy nhân viên y tế đầu tiên (hoặc tạo logic phân công)
            var nhanVienYTe = await _context.NhanVienYTes.FirstOrDefaultAsync();

            if (nhanVienYTe == null)
            {
                // Tạo nhân viên y tế mặc định nếu chưa có
                var benhVien = await _context.BenhViens.FindAsync(dangKyLichKham.MaBV);
                if (benhVien != null)
                {
                    nhanVienYTe = new NhanVienYTe
                    {
                        TenNV = "Nhân viên mặc định",
                        MaBV = benhVien.MaBV
                    };
                    _context.NhanVienYTes.Add(nhanVienYTe);
                    await _context.SaveChangesAsync();
                }
            }

            // Đảm bảo có phòng khám và nhân viên y tế hợp lệ
            if (phongKham == null || nhanVienYTe == null)
            {
                ModelState.AddModelError("", "Không thể tạo phiếu khám bệnh. Vui lòng liên hệ quản trị viên.");
                model.PhuongThucThanhToans = await _context.PhuongThucThanhToans.ToListAsync();
                return View(model);
            }

            // Tính số thứ tự (tính theo ngày và giờ khám) - tính khi tạo PhieuKhamBenh
            var soThuTu = await GetNextSoThuTu(dangKyLichKham.NgayKham ?? DateTime.Today, dangKyLichKham.GioKham ?? TimeSpan.Zero, dangKyLichKham.MaCK, dangKyLichKham.MaBS);

            // Tính thời gian khám dự kiến dựa trên giờ khám và số thứ tự
            // Mỗi bệnh nhân cách nhau 15 phút (có thể điều chỉnh)
            // Ví dụ: Giờ khám 8:00, số thứ tự 1 -> 8:00, số thứ tự 2 -> 8:15, số thứ tự 3 -> 8:30
            var tgKhamDuKien = CalculateTGKhamDuKien(dangKyLichKham.GioKham ?? TimeSpan.Zero, soThuTu);

            var phieuKhamBenh = new PhieuKhamBenh
            {
                HinhThucKham = "Khám theo lịch hẹn",
                NgayKham = dangKyLichKham.NgayKham,
                KhoaKham = dangKyLichKham.ChuyenKhoa?.TenCK,
                PhongKham = phongKham.TenPK,
                SoThuTuKham = soThuTu,
                TGKhamDuKien = tgKhamDuKien,
                TrangThai = "Chờ khám",
                MaLichKB = dangKyLichKham.MaLichKB,
                MaPK = phongKham.MaPK,
                MaCK = dangKyLichKham.MaCK,
                MaNV = nhanVienYTe.MaNV
            };

            _context.PhieuKhamBenhs.Add(phieuKhamBenh);
            await _context.SaveChangesAsync();

            // Tạo thanh toán
            // Xác định trạng thái thanh toán dựa trên phương thức thanh toán
            // MaPTTT = 1 là MoMo -> "Đã thanh toán"
            // MaPTTT = 2 là COD -> "Chờ thanh toán"
            string trangThaiTen = model.SelectedPhuongThucTTId == 1 ? "Đã thanh toán" : "Chờ thanh toán";
            
            var trangThaiTT = await _context.TrangThaiTTs
                .FirstOrDefaultAsync(tt => tt.TenTrangThaiTT == trangThaiTen);

            if (trangThaiTT == null)
            {
                trangThaiTT = new TrangThaiTT
                {
                    TenTrangThaiTT = trangThaiTen
                };
                _context.TrangThaiTTs.Add(trangThaiTT);
                await _context.SaveChangesAsync();
            }

            var thanhToan = new ThanhToan
            {
                SoTien = model.SoTien,
                NgayTT = model.SelectedPhuongThucTTId == 1 ? DateTime.Now : (DateTime?)null, // COD chưa thanh toán nên NgayTT = null
                MaTrangThaiTT = trangThaiTT.MaTrangThaiTT,
                MaPTTT = model.SelectedPhuongThucTTId,
                MaPhieuKham = phieuKhamBenh.MaPhieuKham,
                GhiChu = $"Thanh toán cho lịch khám {dangKyLichKham.BookingCode} - Phương thức: {(model.SelectedPhuongThucTTId == 1 ? "MoMo" : "COD")}"
            };

            _context.ThanhToans.Add(thanhToan);
            await _context.SaveChangesAsync();

            // Tạo thông báo cho bệnh nhân về việc đăng ký khám bệnh thành công
            if (dangKyLichKham.HoSoSucKhoe != null)
            {
                var ngayKhamFormatted = dangKyLichKham.NgayKham?.ToString("dd/MM/yyyy") ?? "N/A";
                var gioKhamFormatted = dangKyLichKham.GioKham?.ToString(@"hh\:mm") ?? "N/A";
                var bacSiTen = dangKyLichKham.BacSi?.TenBS ?? "Hệ thống tự phân công";
                var benhVienTen = dangKyLichKham.BenhVien?.TenBV ?? "N/A";
                var chuyenKhoaTen = dangKyLichKham.ChuyenKhoa?.TenCK ?? "N/A";
                
                var thongBao = new ThongBao
                {
                    NoiDung = $"Đăng ký khám bệnh thành công! Mã đặt lịch: {dangKyLichKham.BookingCode}. " +
                              $"Bệnh viện: {benhVienTen}, Chuyên khoa: {chuyenKhoaTen}, Bác sĩ: {bacSiTen}. " +
                              $"Ngày khám: {ngayKhamFormatted}, Giờ khám: {gioKhamFormatted}, Số thứ tự: {soThuTu}. " +
                              $"Vui lòng đến đúng giờ để được khám bệnh.",
                    NgayGui = DateTime.Now,
                    MaND = dangKyLichKham.HoSoSucKhoe.MaND
                };

                _context.ThongBaos.Add(thongBao);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Created notification for patient MaND: {MaND}, BookingCode: {BookingCode}", 
                    dangKyLichKham.HoSoSucKhoe.MaND, dangKyLichKham.BookingCode);
            }

            // Xóa session
            HttpContext.Session.Remove("Booking_BenhVienId");
            HttpContext.Session.Remove("Booking_ChuyenKhoaId");
            HttpContext.Session.Remove("Booking_BacSiId");
            HttpContext.Session.Remove("Booking_HoSoId");
            HttpContext.Session.Remove("Booking_NgayKham");
            HttpContext.Session.Remove("Booking_GioKham");
            HttpContext.Session.Remove("Booking_CaKham");
            HttpContext.Session.Remove("Booking_LyDoKham");
            HttpContext.Session.Remove("Booking_TrieuChung");

            return RedirectToAction("Success", new { id = dangKyLichKham.MaLichKB });
        }

        // Trang thành công
        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            var dangKyLichKham = await _context.DangKyLichKhamBenhs
                .Include(dk => dk.HoSoSucKhoe)
                .Include(dk => dk.ChuyenKhoa)
                .Include(dk => dk.BacSi)
                .Include(dk => dk.BenhVien)
                .FirstOrDefaultAsync(dk => dk.MaLichKB == id);

            if (dangKyLichKham == null)
            {
                return NotFound();
            }

            var phieuKhamBenh = await _context.PhieuKhamBenhs
                .Include(pk => pk.ThanhToans)
                    .ThenInclude(tt => tt.TrangThaiTT)
                .FirstOrDefaultAsync(pk => pk.MaLichKB == id);

            // Lấy trạng thái từ ThanhToan
            var trangThai = phieuKhamBenh?.ThanhToans
                .OrderByDescending(tt => tt.NgayTT)
                .FirstOrDefault()?.TrangThaiTT?.TenTrangThaiTT ?? "Chưa thanh toán";

            var viewModel = new BookingConfirmationViewModel
            {
                MaLichKB = id,
                BookingCode = dangKyLichKham.BookingCode,
                HoTenBenhNhan = dangKyLichKham.HoSoSucKhoe?.HoTen,
                NgaySinh = dangKyLichKham.HoSoSucKhoe?.NgaySinh,
                GioiTinh = dangKyLichKham.HoSoSucKhoe?.GioiTinh,
                ChuyenKhoaTen = dangKyLichKham.ChuyenKhoa?.TenCK,
                BacSiTen = dangKyLichKham.BacSi?.TenBS ?? "Hệ thống tự phân công",
                NgayKham = dangKyLichKham.NgayKham,
                GioKham = dangKyLichKham.GioKham,
                CaKham = dangKyLichKham.CaKham,
                SoThuTu = phieuKhamBenh?.SoThuTuKham,
                TGKhamDuKien = phieuKhamBenh?.TGKhamDuKien,
                TrangThai = trangThai,
                LyDoKham = dangKyLichKham.LyDoKham,
                TrieuChung = dangKyLichKham.TrieuChung,
                BenhVienTen = dangKyLichKham.BenhVien?.TenBV,
                MaBV = dangKyLichKham.MaBV,
                PhongKhamTen = phieuKhamBenh?.PhongKham ?? phieuKhamBenh?.PhongKhamEntity?.TenPK,
                MaPK = phieuKhamBenh?.MaPK
            };

            return View(viewModel);
        }

        // Xem định vị bệnh viện
        [HttpGet]
        public async Task<IActionResult> ViewLocation(int? maBV)
        {
            if (!maBV.HasValue)
            {
                return NotFound();
            }

            // Xác định địa chỉ bệnh viện dựa trên MaBV
            // Map các bệnh viện với chi nhánh
            string diaChi = "";
            string tenChiNhanh = "";
            string googleMapsUrl = "";
            string googleMapsEmbed = "";

            var benhVien = await _context.BenhViens.FindAsync(maBV.Value);
            if (benhVien == null)
            {
                return NotFound();
            }

            // Dựa vào MaBV hoặc tên bệnh viện để xác định chi nhánh
            // Mapping: 1=Hồ Chí Minh, 2=Bình Dương, 3=Hà Nội, 4=Đà Nẵng
            var tenBV = benhVien.TenBV?.ToLower() ?? "";
            
            _logger.LogInformation("ViewLocation - MaBV: {MaBV}, TenBV: {TenBV}", maBV.Value, benhVien.TenBV);
            
            // Ưu tiên kiểm tra MaBV trước (chính xác hơn)
            if (maBV.Value == 1)
            {
                tenChiNhanh = "Hồ Chí Minh";
                diaChi = "201B Nguyễn Chí Thanh, Phường 12, Quận 5, Thành phố Hồ Chí Minh";
                var encodedAddress = Uri.EscapeDataString(diaChi);
                googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={encodedAddress}";
                googleMapsEmbed = $"https://www.google.com/maps?q={encodedAddress}&output=embed&hl=vi";
            }
            else if (maBV.Value == 2)
            {
                tenChiNhanh = "Bình Dương";
                diaChi = "Đường 30/4, Phường Chánh Nghĩa, Thành phố Thủ Dầu Một, Bình Dương";
                var encodedAddress = Uri.EscapeDataString(diaChi);
                googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={encodedAddress}";
                googleMapsEmbed = $"https://www.google.com/maps?q={encodedAddress}&output=embed&hl=vi";
            }
            else if (maBV.Value == 3)
            {
                tenChiNhanh = "Hà Nội";
                diaChi = "78 Giải Phóng, Phương Mai, Đống Đa, Hà Nội";
                var encodedAddress = Uri.EscapeDataString(diaChi);
                googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={encodedAddress}";
                googleMapsEmbed = $"https://www.google.com/maps?q={encodedAddress}&output=embed&hl=vi";
            }
            else if (maBV.Value == 4)
            {
                tenChiNhanh = "Đà Nẵng";
                diaChi = "124 Hải Phòng, Thạch Thang, Hải Châu, Đà Nẵng";
                var encodedAddress = Uri.EscapeDataString(diaChi);
                googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={encodedAddress}";
                googleMapsEmbed = $"https://www.google.com/maps?q={encodedAddress}&output=embed&hl=vi";
            }
            // Nếu không match theo MaBV, kiểm tra theo tên
            else if (tenBV.Contains("hồ chí minh") || tenBV.Contains("hcm") || tenBV.Contains("tp.hcm"))
            {
                tenChiNhanh = "Hồ Chí Minh";
                diaChi = "201B Nguyễn Chí Thanh, Phường 12, Quận 5, Thành phố Hồ Chí Minh";
                var encodedAddress = Uri.EscapeDataString(diaChi);
                googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={encodedAddress}";
                googleMapsEmbed = $"https://www.google.com/maps?q={encodedAddress}&output=embed&hl=vi";
            }
            else if (tenBV.Contains("đà nẵng") || tenBV.Contains("danang"))
            {
                tenChiNhanh = "Đà Nẵng";
                diaChi = "124 Hải Phòng, Thạch Thang, Hải Châu, Đà Nẵng";
                var encodedAddress = Uri.EscapeDataString(diaChi);
                googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={encodedAddress}";
                googleMapsEmbed = $"https://www.google.com/maps?q={encodedAddress}&output=embed&hl=vi";
            }
            else if (tenBV.Contains("hà nội") || tenBV.Contains("hanoi"))
            {
                tenChiNhanh = "Hà Nội";
                diaChi = "78 Giải Phóng, Phương Mai, Đống Đa, Hà Nội";
                var encodedAddress = Uri.EscapeDataString(diaChi);
                googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={encodedAddress}";
                googleMapsEmbed = $"https://www.google.com/maps?q={encodedAddress}&output=embed&hl=vi";
            }
            else if (tenBV.Contains("bình dương") || tenBV.Contains("binhduong") || tenBV.Contains("binh duong") || tenBV.Contains("thủ dầu một") || tenBV.Contains("thu dau mot"))
            {
                tenChiNhanh = "Bình Dương";
                diaChi = "Đường 30/4, Phường Chánh Nghĩa, Thành phố Thủ Dầu Một, Bình Dương";
                var encodedAddress = Uri.EscapeDataString(diaChi);
                googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={encodedAddress}";
                googleMapsEmbed = $"https://www.google.com/maps?q={encodedAddress}&output=embed&hl=vi";
            }
            else
            {
                // Mặc định là Hồ Chí Minh nếu không xác định được
                _logger.LogWarning("ViewLocation - Cannot determine location for MaBV: {MaBV}, TenBV: {TenBV}. Using default HCM", maBV.Value, benhVien.TenBV);
                tenChiNhanh = "Hồ Chí Minh";
                diaChi = "201B Nguyễn Chí Thanh, Phường 12, Quận 5, Thành phố Hồ Chí Minh";
                var encodedAddress = Uri.EscapeDataString(diaChi);
                googleMapsUrl = $"https://www.google.com/maps/search/?api=1&query={encodedAddress}";
                googleMapsEmbed = $"https://www.google.com/maps?q={encodedAddress}&output=embed&hl=vi";
            }
            
            _logger.LogInformation("ViewLocation - Selected location: {ChiNhanh}, Address: {DiaChi}", tenChiNhanh, diaChi);

            ViewBag.TenBenhVien = benhVien.TenBV;
            ViewBag.TenChiNhanh = tenChiNhanh;
            ViewBag.DiaChi = diaChi;
            ViewBag.GoogleMapsUrl = googleMapsUrl;
            ViewBag.GoogleMapsEmbed = googleMapsEmbed;

            return View();
        }

        // Tải phiếu khám bệnh PDF
        [HttpGet]
        public async Task<IActionResult> DownloadPDF(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var dangKyLichKham = await _context.DangKyLichKhamBenhs
                .Include(dk => dk.HoSoSucKhoe)
                .Include(dk => dk.ChuyenKhoa)
                    .ThenInclude(ck => ck.BenhVien)
                .Include(dk => dk.BacSi)
                .Include(dk => dk.BenhVien)
                .Include(dk => dk.PhieuKhamBenhs)
                    .ThenInclude(pk => pk.PhongKhamEntity)
                .Include(dk => dk.PhieuKhamBenhs)
                    .ThenInclude(pk => pk.ThanhToans)
                        .ThenInclude(tt => tt.TrangThaiTT)
                .FirstOrDefaultAsync(dk => dk.MaLichKB == id);

            if (dangKyLichKham == null)
            {
                return NotFound();
            }

            // Kiểm tra quyền: chỉ bệnh nhân sở hữu hoặc bác sĩ mới được tải
            var phieuKhamBenh = dangKyLichKham.PhieuKhamBenhs.FirstOrDefault();
            if (phieuKhamBenh == null)
            {
                return NotFound("Chưa có phiếu khám bệnh");
            }

            bool hasPermission = false;
            // Kiểm tra quyền qua NguoiDung -> HoSoSucKhoe
            if (user.MaND.HasValue)
            {
                var nguoiDung = await _context.NguoiDungs
                    .Include(nd => nd.HoSoSucKhoes)
                    .FirstOrDefaultAsync(nd => nd.MaND == user.MaND.Value);
                
                if (nguoiDung != null && nguoiDung.HoSoSucKhoes.Any(hs => hs.MaHS == dangKyLichKham.MaHS))
                {
                    hasPermission = true; // Bệnh nhân sở hữu
                }
            }
            
            if (!hasPermission && user.MaBS.HasValue && dangKyLichKham.MaBS == user.MaBS.Value)
            {
                hasPermission = true; // Bác sĩ phụ trách
            }

            if (!hasPermission)
            {
                return Forbid();
            }

            // Lấy kết quả khám và toa thuốc nếu có
            var ketQuaKham = await _context.KetQuaKhams
                .Include(kq => kq.ToaThuocs)
                    .ThenInclude(tt => tt.DonThuocs)
                        .ThenInclude(dt => dt.CT_DonThuocs)
                            .ThenInclude(ct => ct.Thuoc)
                .FirstOrDefaultAsync(kq => kq.MaPhieuKham == phieuKhamBenh.MaPhieuKham);

            // Tạo PDF document với QuestPDF
            var pdfBytes = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    page.Header()
                        .AlignCenter()
                        .Text("PHIẾU KHÁM BỆNH")
                        .FontSize(20)
                        .Bold()
                        .FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(10);

                            // Mã đặt lịch
                            column.Item()
                                .AlignCenter()
                                .Text($"Mã đặt lịch: {dangKyLichKham.BookingCode}")
                                .Bold()
                                .FontSize(12);

                            column.Item().PaddingTop(10);

                            // Thông tin bệnh nhân
                            column.Item()
                                .Background(Colors.Blue.Lighten4)
                                .Padding(10)
                                .Column(col =>
                                {
                                    col.Item().Text("THÔNG TIN BỆNH NHÂN").Bold().FontSize(12);
                                    col.Item().Text($"Họ tên: {dangKyLichKham.HoSoSucKhoe?.HoTen ?? "N/A"}");
                                    col.Item().Text($"Ngày sinh: {dangKyLichKham.HoSoSucKhoe?.NgaySinh?.ToString("dd/MM/yyyy") ?? "N/A"}");
                                    col.Item().Text($"Giới tính: {dangKyLichKham.HoSoSucKhoe?.GioiTinh ?? "N/A"}");
                                    col.Item().Text($"Số điện thoại: {dangKyLichKham.HoSoSucKhoe?.SDT ?? "N/A"}");
                                    col.Item().Text($"Địa chỉ: {dangKyLichKham.HoSoSucKhoe?.DiaChi ?? "N/A"}");
                                });

                            // Thông tin khám bệnh
                            column.Item()
                                .Background(Colors.Grey.Lighten4)
                                .Padding(10)
                                .Column(col =>
                                {
                                    col.Item().Text("THÔNG TIN KHÁM BỆNH").Bold().FontSize(12);
                                    col.Item().Text($"Bệnh viện: {dangKyLichKham.BenhVien?.TenBV ?? dangKyLichKham.ChuyenKhoa?.BenhVien?.TenBV ?? "N/A"}");
                                    col.Item().Text($"Chuyên khoa: {dangKyLichKham.ChuyenKhoa?.TenCK ?? "N/A"}");
                                    col.Item().Text($"Bác sĩ: {dangKyLichKham.BacSi?.TenBS ?? "Hệ thống tự phân công"}");
                                    col.Item().Text($"Phòng khám: {phieuKhamBenh.PhongKhamEntity?.TenPK ?? "N/A"}");
                                    col.Item().Text($"Ngày khám: {dangKyLichKham.NgayKham?.ToString("dd/MM/yyyy") ?? "N/A"}");
                                    col.Item().Text($"Giờ khám: {dangKyLichKham.GioKham?.ToString(@"hh\:mm") ?? "N/A"} - {dangKyLichKham.CaKham ?? "N/A"}");
                                    col.Item().Text($"Số thứ tự: {(phieuKhamBenh.SoThuTuKham.HasValue ? phieuKhamBenh.SoThuTuKham.Value.ToString() : "N/A")}");
                                    col.Item().Text($"Thời gian khám dự kiến: {phieuKhamBenh.TGKhamDuKien?.ToString(@"hh\:mm") ?? "N/A"}");
                                    col.Item().Text($"Lý do khám: {dangKyLichKham.LyDoKham ?? "N/A"}");
                                    col.Item().Text($"Triệu chứng: {dangKyLichKham.TrieuChung ?? "N/A"}");
                                    col.Item().Text($"Trạng thái: {phieuKhamBenh.ThanhToans.OrderByDescending(tt => tt.NgayTT).FirstOrDefault()?.TrangThaiTT?.TenTrangThaiTT ?? "Chưa thanh toán"}");
                                });

                            // Kết quả khám
                            if (ketQuaKham != null)
                            {
                                column.Item()
                                    .Background(Colors.Green.Lighten4)
                                    .Padding(10)
                                    .Column(col =>
                                    {
                                        col.Item().Text("KẾT QUẢ KHÁM").Bold().FontSize(12);
                                        if (!string.IsNullOrEmpty(ketQuaKham.ChuanDoan))
                                        {
                                            col.Item().Text($"Chuẩn đoán: {ketQuaKham.ChuanDoan}");
                                        }
                                        col.Item().Text($"Kết quả: {ketQuaKham.KetQua ?? "N/A"}");
                                        if (!string.IsNullOrEmpty(ketQuaKham.GhiChu))
                                        {
                                            col.Item().Text($"Ghi chú: {ketQuaKham.GhiChu}");
                                        }
                                    });

                                // Toa thuốc
                                if (ketQuaKham.ToaThuocs.Any())
                                {
                                    var toaThuoc = ketQuaKham.ToaThuocs.First();
                                    column.Item()
                                        .Background(Colors.Orange.Lighten4)
                                        .Padding(10)
                                        .Column(col =>
                                        {
                                            col.Item().Text($"TOA THUỐC: {toaThuoc.TenToaThuoc}").Bold().FontSize(12);
                                            col.Item().PaddingTop(5);

                                            // Bảng thuốc
                                            col.Item().Table(table =>
                                            {
                                                table.ColumnsDefinition(columns =>
                                                {
                                                    columns.RelativeColumn(1);
                                                    columns.RelativeColumn(3);
                                                    columns.RelativeColumn(1);
                                                    columns.RelativeColumn(2);
                                                });

                                                table.Header(header =>
                                                {
                                                    header.Cell().Element(CellStyle).Text("STT").Bold();
                                                    header.Cell().Element(CellStyle).Text("Tên thuốc").Bold();
                                                    header.Cell().Element(CellStyle).Text("Số lượng").Bold();
                                                    header.Cell().Element(CellStyle).Text("Liều dùng").Bold();
                                                });

                                                int stt = 1;
                                                foreach (var donThuoc in toaThuoc.DonThuocs)
                                                {
                                                    foreach (var ct in donThuoc.CT_DonThuocs)
                                                    {
                                                        table.Cell().Element(CellStyle).Text(stt++.ToString());
                                                        table.Cell().Element(CellStyle).Text(ct.Thuoc?.TenThuoc ?? "N/A");
                                                        table.Cell().Element(CellStyle).Text((ct.SoLuong ?? 0).ToString());
                                                        table.Cell().Element(CellStyle).Text(ct.LieuDung ?? "N/A");
                                                    }
                                                }
                                            });
                                        });
                                }
                            }

                            // Footer
                            column.Item().PaddingTop(20).AlignCenter().Text($"Phiếu khám bệnh được tạo tự động từ hệ thống\nNgày in: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}").FontSize(8).FontColor(Colors.Grey.Medium);
                        });
                });
            })
            .GeneratePdf();

            // Trả về file PDF để tải về
            var fileName = $"PhieuKhamBenh_{dangKyLichKham.BookingCode}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }

        private static IContainer CellStyle(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Medium)
                .Padding(5)
                .Background(Colors.White);
        }

        // Hủy lịch khám
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var dangKyLichKham = await _context.DangKyLichKhamBenhs
                .Include(dk => dk.PhieuKhamBenhs)
                    .ThenInclude(pk => pk.ThanhToans)
                        .ThenInclude(tt => tt.TrangThaiTT)
                .FirstOrDefaultAsync(dk => dk.MaLichKB == id);

            if (dangKyLichKham == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return Unauthorized();
            }

            // Kiểm tra lịch khám có thuộc người dùng không
            var hoSo = await _context.HoSoSucKhoes
                .FirstOrDefaultAsync(hs => hs.MaHS == dangKyLichKham.MaHS && hs.MaND == user.MaND.Value);

            if (hoSo == null)
            {
                return Forbid();
            }

            // Lấy thanh toán gần nhất
            var thanhToan = dangKyLichKham.PhieuKhamBenhs
                .SelectMany(pk => pk.ThanhToans)
                .OrderByDescending(tt => tt.NgayTT)
                .FirstOrDefault();

            // Chỉ cho phép hủy nếu chưa hủy và (chưa thanh toán hoặc đã thanh toán)
            if (thanhToan != null)
            {
                var trangThai = thanhToan.TrangThaiTT?.TenTrangThaiTT;
                if (trangThai == "Chờ thanh toán" || trangThai == "Đã thanh toán")
                {
                    // Cập nhật trạng thái thành "Đã hủy"
                    var trangThaiHuy = await _context.TrangThaiTTs
                        .FirstOrDefaultAsync(tt => tt.TenTrangThaiTT == "Đã hủy");

                    if (trangThaiHuy == null)
                    {
                        trangThaiHuy = new TrangThaiTT
                        {
                            TenTrangThaiTT = "Đã hủy"
                        };
                        _context.TrangThaiTTs.Add(trangThaiHuy);
                        await _context.SaveChangesAsync();
                    }

                    thanhToan.MaTrangThaiTT = trangThaiHuy.MaTrangThaiTT;
                    _context.ThanhToans.Update(thanhToan);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Đã hủy lịch khám thành công.";
                }
                else if (trangThai == "Đã hủy")
                {
                    TempData["ErrorMessage"] = "Lịch khám này đã được hủy trước đó.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không thể hủy lịch khám này.";
                }
            }
            else
            {
                // Chưa có thanh toán, có thể hủy
                var trangThaiHuy = await _context.TrangThaiTTs
                    .FirstOrDefaultAsync(tt => tt.TenTrangThaiTT == "Đã hủy");

                if (trangThaiHuy == null)
                {
                    trangThaiHuy = new TrangThaiTT
                    {
                        TenTrangThaiTT = "Đã hủy"
                    };
                    _context.TrangThaiTTs.Add(trangThaiHuy);
                    await _context.SaveChangesAsync();
                }

                // Tạo thanh toán với trạng thái "Đã hủy"
                var phieuKhamBenh = await _context.PhieuKhamBenhs
                    .FirstOrDefaultAsync(pk => pk.MaLichKB == id);

                if (phieuKhamBenh != null)
                {
                    var thanhToanHuy = new ThanhToan
                    {
                        SoTien = 0,
                        NgayTT = DateTime.Now,
                        MaTrangThaiTT = trangThaiHuy.MaTrangThaiTT,
                        MaPTTT = 1, // Mặc định
                        MaPhieuKham = phieuKhamBenh.MaPhieuKham,
                        GhiChu = "Hủy lịch khám"
                    };
                    _context.ThanhToans.Add(thanhToanHuy);
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = "Đã hủy lịch khám thành công.";
            }

            return RedirectToAction("MyBookings");
        }

        // Xem kết quả khám và toa thuốc
        // id có thể là MaLichKB hoặc MaKQKham
        [HttpGet]
        public async Task<IActionResult> ViewExaminationResult(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            // Kiểm tra xem id có phải là MaKQKham không
            var ketQuaKhamCheck = await _context.KetQuaKhams
                .Include(kq => kq.PhieuKhamBenh)
                    .ThenInclude(pk => pk.DangKyLichKhamBenh)
                .FirstOrDefaultAsync(kq => kq.MaKQKham == id);

            int maLichKB;
            if (ketQuaKhamCheck != null)
            {
                // id là MaKQKham, lấy MaLichKB từ PhieuKhamBenh
                maLichKB = ketQuaKhamCheck.PhieuKhamBenh?.DangKyLichKhamBenh?.MaLichKB ?? 0;
                if (maLichKB == 0)
                {
                    return NotFound("Không tìm thấy lịch khám bệnh");
                }
            }
            else
            {
                // id là MaLichKB
                maLichKB = id;
            }

            var dangKyLichKham = await _context.DangKyLichKhamBenhs
                .Include(dk => dk.HoSoSucKhoe)
                .Include(dk => dk.ChuyenKhoa)
                .Include(dk => dk.BacSi)
                .Include(dk => dk.BenhVien)
                .Include(dk => dk.PhieuKhamBenhs)
                    .ThenInclude(pk => pk.KetQuaKhams)
                        .ThenInclude(kq => kq.ToaThuocs)
                            .ThenInclude(tt => tt.DonThuocs)
                                .ThenInclude(dt => dt.CT_DonThuocs)
                                    .ThenInclude(ct => ct.Thuoc)
                .Include(dk => dk.PhieuKhamBenhs)
                    .ThenInclude(pk => pk.KetQuaKhams)
                        .ThenInclude(kq => kq.ToaThuocs)
                            .ThenInclude(tt => tt.ThanhToan)
                                .ThenInclude(tt => tt.TrangThaiTT)
                .FirstOrDefaultAsync(dk => dk.MaLichKB == maLichKB);

            if (dangKyLichKham == null)
            {
                return NotFound();
            }

            // Kiểm tra quyền: Quản trị viên có quyền xem tất cả, hoặc bệnh nhân sở hữu
            bool isAdmin = User.IsInRole("Quản Trị Viên");
            if (!isAdmin)
            {
                if (!user.MaND.HasValue)
                {
                    return Forbid();
                }
                
                var hoSo = await _context.HoSoSucKhoes
                    .FirstOrDefaultAsync(hs => hs.MaHS == dangKyLichKham.MaHS && hs.MaND == user.MaND.Value);

                if (hoSo == null)
                {
                    return Forbid();
                }
            }

            var phieuKhamBenh = dangKyLichKham.PhieuKhamBenhs.FirstOrDefault();
            if (phieuKhamBenh == null)
            {
                return NotFound("Chưa có phiếu khám bệnh");
            }

            var ketQuaKham = phieuKhamBenh.KetQuaKhams.FirstOrDefault();
            var toaThuoc = ketQuaKham?.ToaThuocs.FirstOrDefault();

            ViewBag.DangKyLichKham = dangKyLichKham;
            ViewBag.PhieuKhamBenh = phieuKhamBenh;
            ViewBag.KetQuaKham = ketQuaKham;
            ViewBag.ToaThuoc = toaThuoc;

            return View();
        }

        // Thanh toán toa thuốc
        [HttpGet]
        public async Task<IActionResult> PayPrescription(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var toaThuoc = await _context.ToaThuocs
                .Include(tt => tt.KetQuaKham)
                    .ThenInclude(kq => kq.PhieuKhamBenh)
                        .ThenInclude(pk => pk.DangKyLichKhamBenh)
                            .ThenInclude(dk => dk.HoSoSucKhoe)
                .Include(tt => tt.DonThuocs)
                    .ThenInclude(dt => dt.CT_DonThuocs)
                        .ThenInclude(ct => ct.Thuoc)
                .Include(tt => tt.ThanhToan)
                    .ThenInclude(tt => tt.TrangThaiTT)
                .FirstOrDefaultAsync(tt => tt.MaToaThuoc == id);

            if (toaThuoc == null)
            {
                return NotFound();
            }

            // Kiểm tra quyền
            var maHS = toaThuoc.KetQuaKham?.PhieuKhamBenh?.DangKyLichKhamBenh?.MaHS;
            if (maHS.HasValue)
            {
                var hoSo = await _context.HoSoSucKhoes
                    .FirstOrDefaultAsync(hs => hs.MaHS == maHS.Value && hs.MaND == user.MaND.Value);

                if (hoSo == null)
                {
                    return Forbid();
                }
            }

            // Tính tổng tiền toa thuốc
            decimal tongTien = 0;
            foreach (var donThuoc in toaThuoc.DonThuocs)
            {
                foreach (var ct in donThuoc.CT_DonThuocs)
                {
                    if (ct.Thuoc?.Gia.HasValue == true && ct.SoLuong.HasValue)
                    {
                        tongTien += ct.Thuoc.Gia.Value * ct.SoLuong.Value;
                    }
                }
            }

            ViewBag.ToaThuoc = toaThuoc;
            ViewBag.TongTien = tongTien;
            ViewBag.PhuongThucThanhToans = await _context.PhuongThucThanhToans.ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PayPrescription(int id, int maPTTT)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var toaThuoc = await _context.ToaThuocs
                .Include(tt => tt.KetQuaKham)
                    .ThenInclude(kq => kq.PhieuKhamBenh)
                        .ThenInclude(pk => pk.DangKyLichKhamBenh)
                            .ThenInclude(dk => dk.HoSoSucKhoe)
                .Include(tt => tt.DonThuocs)
                    .ThenInclude(dt => dt.CT_DonThuocs)
                        .ThenInclude(ct => ct.Thuoc)
                .FirstOrDefaultAsync(tt => tt.MaToaThuoc == id);

            if (toaThuoc == null)
            {
                return NotFound();
            }

            // Kiểm tra quyền
            var maHS = toaThuoc.KetQuaKham?.PhieuKhamBenh?.DangKyLichKhamBenh?.MaHS;
            if (maHS.HasValue)
            {
                var hoSo = await _context.HoSoSucKhoes
                    .FirstOrDefaultAsync(hs => hs.MaHS == maHS.Value && hs.MaND == user.MaND.Value);

                if (hoSo == null)
                {
                    return Forbid();
                }
            }

            // Kiểm tra đã thanh toán chưa
            if (toaThuoc.MaTT.HasValue)
            {
                var existingThanhToan = await _context.ThanhToans
                    .Include(tt => tt.TrangThaiTT)
                    .FirstOrDefaultAsync(tt => tt.MaTT == toaThuoc.MaTT.Value);

                if (existingThanhToan != null && existingThanhToan.TrangThaiTT?.TenTrangThaiTT == "Đã thanh toán")
                {
                    TempData["ErrorMessage"] = "Toa thuốc này đã được thanh toán!";
                    return RedirectToAction("ViewExaminationResult", new { id = toaThuoc.KetQuaKham?.PhieuKhamBenh?.DangKyLichKhamBenh?.MaLichKB });
                }
            }

            // Tính tổng tiền
            decimal tongTien = 0;
            foreach (var donThuoc in toaThuoc.DonThuocs)
            {
                foreach (var ct in donThuoc.CT_DonThuocs)
                {
                    if (ct.Thuoc?.Gia.HasValue == true && ct.SoLuong.HasValue)
                    {
                        tongTien += ct.Thuoc.Gia.Value * ct.SoLuong.Value;
                    }
                }
            }

            // Xác định trạng thái thanh toán
            string trangThaiTen = maPTTT == 1 ? "Đã thanh toán" : "Chờ thanh toán";
            var trangThaiTT = await _context.TrangThaiTTs
                .FirstOrDefaultAsync(tt => tt.TenTrangThaiTT == trangThaiTen);

            if (trangThaiTT == null)
            {
                ModelState.AddModelError("", "Không tìm thấy trạng thái thanh toán. Vui lòng liên hệ quản trị viên.");
                ViewBag.ToaThuoc = toaThuoc;
                ViewBag.TongTien = tongTien;
                ViewBag.PhuongThucThanhToans = await _context.PhuongThucThanhToans.ToListAsync();
                return View();
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Kiểm tra và trừ số lượng thuốc trong kho
                var medicineErrors = new List<string>();
                foreach (var donThuoc in toaThuoc.DonThuocs)
                {
                    foreach (var ct in donThuoc.CT_DonThuocs)
                    {
                        var thuoc = await _context.Thuocs.FindAsync(ct.MaThuoc);
                        if (thuoc == null)
                        {
                            medicineErrors.Add($"Thuốc với mã {ct.MaThuoc} không tồn tại.");
                            continue;
                        }

                        if (!thuoc.SoLuong.HasValue || thuoc.SoLuong.Value < (ct.SoLuong ?? 0))
                        {
                            medicineErrors.Add($"Thuốc '{thuoc.TenThuoc}' không đủ số lượng. Còn lại: {thuoc.SoLuong ?? 0}, yêu cầu: {ct.SoLuong ?? 0}");
                            continue;
                        }

                        // Trừ số lượng thuốc trong kho khi thanh toán
                        thuoc.SoLuong -= ct.SoLuong ?? 0;
                    }
                }

                // Nếu có lỗi về số lượng thuốc, rollback và báo lỗi
                if (medicineErrors.Any())
                {
                    await transaction.RollbackAsync();
                    foreach (var error in medicineErrors)
                    {
                        ModelState.AddModelError("", error);
                    }
                    ViewBag.ToaThuoc = toaThuoc;
                    ViewBag.TongTien = tongTien;
                    ViewBag.PhuongThucThanhToans = await _context.PhuongThucThanhToans.ToListAsync();
                    return View();
                }

                // Tạo thanh toán
                var thanhToan = new ThanhToan
                {
                    SoTien = tongTien,
                    NgayTT = maPTTT == 1 ? DateTime.Now : null,
                    MaTrangThaiTT = trangThaiTT.MaTrangThaiTT,
                    MaPTTT = maPTTT,
                    MaPhieuKham = toaThuoc.KetQuaKham?.PhieuKhamBenh?.MaPhieuKham,
                    GhiChu = $"Thanh toán toa thuốc: {toaThuoc.TenToaThuoc}"
                };

                _context.ThanhToans.Add(thanhToan);
                await _context.SaveChangesAsync();

                // Cập nhật MaTT cho ToaThuoc
                toaThuoc.MaTT = thanhToan.MaTT;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["SuccessMessage"] = maPTTT == 1 
                    ? "Thanh toán toa thuốc thành công!" 
                    : "Đã đăng ký thanh toán COD. Vui lòng thanh toán khi nhận thuốc.";

                return RedirectToAction("ViewExaminationResult", new { id = toaThuoc.KetQuaKham?.PhieuKhamBenh?.DangKyLichKhamBenh?.MaLichKB });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "Có lỗi xảy ra khi thanh toán. Vui lòng thử lại.");
                ViewBag.ToaThuoc = toaThuoc;
                ViewBag.TongTien = tongTien;
                ViewBag.PhuongThucThanhToans = await _context.PhuongThucThanhToans.ToListAsync();
                return View();
            }
        }

        // Xem lịch khám của tôi
        [HttpGet]
        public async Task<IActionResult> MyBookings(string period = "week")
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, "Quản Trị Viên");
            
            IQueryable<DangKyLichKhamBenh> bookingsQuery;

            if (isAdmin)
            {
                // Quản trị viên: xem tất cả lịch đăng ký
                bookingsQuery = _context.DangKyLichKhamBenhs
                    .Include(dk => dk.HoSoSucKhoe)
                    .Include(dk => dk.ChuyenKhoa)
                    .Include(dk => dk.BacSi)
                    .Include(dk => dk.BenhVien)
                    .Include(dk => dk.PhieuKhamBenhs)
                        .ThenInclude(pk => pk.ThanhToans)
                            .ThenInclude(tt => tt.TrangThaiTT)
                    .Include(dk => dk.PhieuKhamBenhs)
                        .ThenInclude(pk => pk.KetQuaKhams)
                            .ThenInclude(kq => kq.ToaThuocs)
                                .ThenInclude(tt => tt.ThanhToan)
                                    .ThenInclude(tt => tt.TrangThaiTT)
                    .Where(dk => !dk.PhieuKhamBenhs.Any(pk => pk.ThanhToans
                         .Any(tt => tt.TrangThaiTT != null && tt.TrangThaiTT.TenTrangThaiTT == "Đã hủy")));

                // Lọc theo thời gian
                var now = DateTime.Now;
                if (period == "week")
                {
                    var startOfWeek = now.AddDays(-(int)now.DayOfWeek);
                    bookingsQuery = bookingsQuery.Where(dk => dk.NgayKham.HasValue && 
                        dk.NgayKham.Value >= startOfWeek.Date);
                }
                else if (period == "month")
                {
                    var startOfMonth = new DateTime(now.Year, now.Month, 1);
                    bookingsQuery = bookingsQuery.Where(dk => dk.NgayKham.HasValue && 
                        dk.NgayKham.Value >= startOfMonth.Date);
                }
            }
            else
            {
                // Người dùng thường: chỉ xem lịch của mình
                if (!user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var hoSoIds = await _context.HoSoSucKhoes
                .Where(hs => hs.MaND == user.MaND.Value)
                .Select(hs => hs.MaHS)
                .ToListAsync();

                bookingsQuery = _context.DangKyLichKhamBenhs
                .Include(dk => dk.HoSoSucKhoe)
                .Include(dk => dk.ChuyenKhoa)
                .Include(dk => dk.BacSi)
                .Include(dk => dk.BenhVien)
                .Include(dk => dk.PhieuKhamBenhs)
                    .ThenInclude(pk => pk.ThanhToans)
                        .ThenInclude(tt => tt.TrangThaiTT)
                .Include(dk => dk.PhieuKhamBenhs)
                    .ThenInclude(pk => pk.KetQuaKhams)
                        .ThenInclude(kq => kq.ToaThuocs)
                            .ThenInclude(tt => tt.ThanhToan)
                                .ThenInclude(tt => tt.TrangThaiTT)
                .Where(dk => hoSoIds.Contains(dk.MaHS) &&
                             !dk.PhieuKhamBenhs.Any(pk => pk.ThanhToans
                                     .Any(tt => tt.TrangThaiTT != null && tt.TrangThaiTT.TenTrangThaiTT == "Đã hủy")));
            }

            var bookings = await bookingsQuery
                .OrderByDescending(dk => dk.NgayKham)
                .ToListAsync();

            // Tính thống kê cho quản trị viên
            if (isAdmin)
            {
                var now = DateTime.Now;
                var startOfWeek = now.AddDays(-(int)now.DayOfWeek);
                var startOfMonth = new DateTime(now.Year, now.Month, 1);

                var allBookings = await _context.DangKyLichKhamBenhs
                    .Where(dk => !dk.PhieuKhamBenhs.Any(pk => pk.ThanhToans
                         .Any(tt => tt.TrangThaiTT != null && tt.TrangThaiTT.TenTrangThaiTT == "Đã hủy")))
                    .ToListAsync();

                var bookingsThisWeek = allBookings.Count(dk => dk.NgayKham.HasValue && 
                    dk.NgayKham.Value >= startOfWeek.Date);
                var bookingsThisMonth = allBookings.Count(dk => dk.NgayKham.HasValue && 
                    dk.NgayKham.Value >= startOfMonth.Date);

                ViewBag.IsAdmin = true;
                ViewBag.BookingsThisWeek = bookingsThisWeek;
                ViewBag.BookingsThisMonth = bookingsThisMonth;
                ViewBag.SelectedPeriod = period;
            }
            else
            {
                ViewBag.IsAdmin = false;
            }

            return View(bookings);
        }

        // Helper methods
        private string GenerateBookingCode()
        {
            var random = new Random();
            var code = new StringBuilder();
            code.Append("BK");
            code.Append(DateTime.Now.ToString("yyyyMMdd"));
            code.Append(random.Next(1000, 9999).ToString());
            return code.ToString();
        }

        /// <summary>
        /// Xác định khung giờ (30 phút) từ TimeSpan
        /// Ví dụ: 7:00 -> khung 7:00-7:30, 7:30 -> khung 7:30-8:00
        /// </summary>
        private TimeSpan GetTimeSlotStart(TimeSpan gioKham)
        {
            // Làm tròn xuống đến 30 phút gần nhất
            int totalMinutes = (int)gioKham.TotalMinutes;
            int slotMinutes = (totalMinutes / 30) * 30;
            return TimeSpan.FromMinutes(slotMinutes);
        }

        /// <summary>
        /// Đếm số lượng đăng ký trong một khung giờ cụ thể (30 phút)
        /// Mỗi khung giờ chỉ cho phép tối đa 2 người
        /// </summary>
        private async Task<int> GetBookingCountInTimeSlot(DateTime ngayKham, TimeSpan gioKham, int chuyenKhoaId, int? bacSiId)
        {
            var timeSlotStart = GetTimeSlotStart(gioKham);
            var timeSlotEnd = timeSlotStart.Add(TimeSpan.FromMinutes(30));

            // Lấy danh sách MaLichKB đã bị hủy
            var cancelledBookingIds = await _context.PhieuKhamBenhs
                .Where(pk => pk.ThanhToans.Any(tt => tt.TrangThaiTT != null && tt.TrangThaiTT.TenTrangThaiTT == "Đã hủy"))
                .Select(pk => pk.MaLichKB)
                .Distinct()
                .ToListAsync();

            // Đếm số lượng đăng ký trong khung giờ này
            var count = await _context.DangKyLichKhamBenhs
                .Where(dk => dk.NgayKham.HasValue &&
                             dk.NgayKham.Value.Date == ngayKham.Date &&
                             dk.MaCK == chuyenKhoaId &&
                             (bacSiId == null || bacSiId == -1 || dk.MaBS == bacSiId) &&
                             dk.GioKham.HasValue &&
                             dk.GioKham.Value >= timeSlotStart &&
                             dk.GioKham.Value < timeSlotEnd &&
                             !cancelledBookingIds.Contains(dk.MaLichKB))
                .CountAsync();

            return count;
        }

        /// <summary>
        /// Tính số thứ tự dựa trên khung giờ CỐ ĐỊNH
        /// Mỗi khung giờ (30 phút) có 2 số thứ tự cố định
        /// Ví dụ: 7:00 → số 1,2; 7:30 → số 3,4; 8:00 → số 5,6; 8:30 → số 7,8; 9:00 → số 9,10...
        /// Số thứ tự được gán dựa trên giờ đăng ký, không phụ thuộc vào số người đã đăng ký trước
        /// </summary>
        private async Task<int> GetNextSoThuTu(DateTime ngayKham, TimeSpan gioKham, int chuyenKhoaId, int? bacSiId)
        {
            // Lấy danh sách MaLichKB đã bị hủy
            var cancelledBookingIds = await _context.PhieuKhamBenhs
                .Where(pk => pk.ThanhToans.Any(tt => tt.TrangThaiTT != null && tt.TrangThaiTT.TenTrangThaiTT == "Đã hủy"))
                .Select(pk => pk.MaLichKB)
                .Distinct()
                .ToListAsync();

            // Lấy tất cả các khung giờ trong ngày, sắp xếp theo thứ tự thời gian
            var allTimeSlots = new List<TimeSpan>();
            
            // Ca sáng: 7:00 - 11:30, mỗi 30 phút
            for (int hour = 7; hour <= 11; hour++)
            {
                allTimeSlots.Add(new TimeSpan(hour, 0, 0));
                if (hour < 11)
                {
                    allTimeSlots.Add(new TimeSpan(hour, 30, 0));
                }
            }

            // Ca chiều: 13:00 - 16:30, mỗi 30 phút
            for (int hour = 13; hour <= 16; hour++)
            {
                allTimeSlots.Add(new TimeSpan(hour, 0, 0));
                if (hour < 16)
                {
                    allTimeSlots.Add(new TimeSpan(hour, 30, 0));
                }
            }

            // Tìm khung giờ hiện tại
            var currentTimeSlot = GetTimeSlotStart(gioKham);
            
            // Tìm vị trí (index) của khung giờ hiện tại trong danh sách
            int slotIndex = allTimeSlots.IndexOf(currentTimeSlot);
            
            if (slotIndex == -1)
            {
                // Nếu không tìm thấy (không nên xảy ra), trả về 1
                return 1;
            }

            // Tính số thứ tự cơ bản dựa trên vị trí khung giờ
            // Khung giờ đầu tiên (index 0) → số 1, 2
            // Khung giờ thứ hai (index 1) → số 3, 4
            // Khung giờ thứ ba (index 2) → số 5, 6
            // Công thức: số thứ tự đầu = index * 2 + 1
            int soThuTuCoBan = slotIndex * 2 + 1;

            // Kiểm tra xem trong khung giờ này đã có bao nhiêu người đăng ký
            var countInSlot = await _context.DangKyLichKhamBenhs
                .Where(dk => dk.NgayKham.HasValue &&
                             dk.NgayKham.Value.Date == ngayKham.Date &&
                             dk.MaCK == chuyenKhoaId &&
                             (bacSiId == null || bacSiId == -1 || dk.MaBS == bacSiId) &&
                             dk.GioKham.HasValue &&
                             dk.GioKham.Value >= currentTimeSlot &&
                             dk.GioKham.Value < currentTimeSlot.Add(TimeSpan.FromMinutes(30)) &&
                             !cancelledBookingIds.Contains(dk.MaLichKB))
                .CountAsync();

            // Nếu chưa có ai → số thứ tự 1 của khung (ví dụ: 1, 3, 5, 7, 9...)
            // Nếu đã có 1 người → số thứ tự 2 của khung (ví dụ: 2, 4, 6, 8, 10...)
            int soThuTu = soThuTuCoBan + countInSlot;

            return soThuTu;
        }

        /// <summary>
        /// Tính thời gian khám dự kiến dựa trên giờ khám đã chọn và số thứ tự
        /// Mỗi bệnh nhân cách nhau 15 phút
        /// </summary>
        private TimeSpan CalculateTGKhamDuKien(TimeSpan gioKham, int soThuTu)
        {
            // Mỗi bệnh nhân cách nhau 15 phút
            // Số thứ tự 1 -> giờ khám gốc, số thứ tự 2 -> +15 phút, số thứ tự 3 -> +30 phút, ...
            var minutesToAdd = (soThuTu - 1) * 15;
            return gioKham.Add(TimeSpan.FromMinutes(minutesToAdd));
        }

        /// <summary>
        /// API endpoint để kiểm tra số lượng đăng ký trong các khung giờ
        /// Trả về dictionary với key là time slot (hh:mm) và value là số lượng đăng ký
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> CheckTimeSlotAvailability(string date, int chuyenKhoaId, int? bacSiId)
        {
            if (string.IsNullOrEmpty(date) || !DateTime.TryParse(date, out DateTime ngayKham))
            {
                return BadRequest(new { error = "Ngày không hợp lệ" });
            }

            var result = new Dictionary<string, int>();

            // Lấy tất cả các khung giờ
            var allTimeSlots = new List<TimeSpan>();
            
            // Ca sáng: 7:00 - 11:30, mỗi 30 phút
            for (int hour = 7; hour <= 11; hour++)
            {
                allTimeSlots.Add(new TimeSpan(hour, 0, 0));
                if (hour < 11)
                {
                    allTimeSlots.Add(new TimeSpan(hour, 30, 0));
                }
            }

            // Ca chiều: 13:00 - 16:30, mỗi 30 phút
            for (int hour = 13; hour <= 16; hour++)
            {
                allTimeSlots.Add(new TimeSpan(hour, 0, 0));
                if (hour < 16)
                {
                    allTimeSlots.Add(new TimeSpan(hour, 30, 0));
                }
            }

            // Đếm số lượng đăng ký cho mỗi khung giờ
            foreach (var slot in allTimeSlots)
            {
                var count = await GetBookingCountInTimeSlot(ngayKham, slot, chuyenKhoaId, bacSiId);
                result[slot.ToString(@"hh\:mm")] = count;
            }

            return Json(result);
        }
    }
}

