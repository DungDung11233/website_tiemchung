using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Bệnh Nhân,Quản Trị Viên")]
    public class VaccinationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<VaccinationController> _logger;

        public VaccinationController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<VaccinationController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Vaccination
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Nếu là Quản Trị Viên → hiển thị tất cả lịch tiêm
            if (User.IsInRole("Quản Trị Viên"))
            {
                var allAppointments = await _context.DangKyLichTiems
                .Include(d => d.LoaiVacXin)
                .Include(d => d.HoSoSucKhoe)
                    .ThenInclude(h => h.NguoiDung)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhieuTiems)
                        .ThenInclude(p => p.KetQuaTiem)
                    .OrderByDescending(d => d.NgayTao)
                    .ToListAsync();

                ViewBag.IsAdmin = true;
                return View(allAppointments);
            }

            // Nếu là Bệnh Nhân → chỉ hiển thị lịch của mình
            if (user.MaND == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy tất cả hồ sơ sức khỏe của user
            var hoSoIds = await _context.HoSoSucKhoes
                .Where(h => h.MaND == user.MaND)
                .Select(h => h.MaHS)
                .ToListAsync();

            if (hoSoIds == null || !hoSoIds.Any())
            {
                TempData["Error"] = "Bạn chưa có hồ sơ sức khỏe. Vui lòng tạo hồ sơ trước.";
                return RedirectToAction("Index", "HoSoSucKhoe");
            }

            // Lấy tất cả lịch tiêm của tất cả hồ sơ sức khỏe thuộc user
            var appointments = await _context.DangKyLichTiems
                .Include(d => d.LoaiVacXin)
                .Include(d => d.HoSoSucKhoe)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhieuTiems)
                        .ThenInclude(p => p.KetQuaTiem)
                .Where(d => hoSoIds.Contains(d.MaHS))
                .OrderByDescending(d => d.NgayTao)
                .ToListAsync();

            ViewBag.IsAdmin = false;
            return View(appointments);
        }

        // GET: Vaccination/Book
        public async Task<IActionResult> Book()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaND == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Kiểm tra có hồ sơ sức khỏe không
            var hoSos = await _context.HoSoSucKhoes
                .Where(h => h.MaND == user.MaND)
                .ToListAsync();

            if (hoSos == null || !hoSos.Any())
            {
                TempData["Error"] = "Bạn chưa có hồ sơ sức khỏe. Vui lòng tạo hồ sơ trước.";
                return RedirectToAction("Create", "HoSoSucKhoe");
            }

            var loaiVacXins = await _context.LoaiVacXins
                .OrderBy(l => l.TenLoaiVX)
                .ToListAsync();
            
            if (loaiVacXins == null || !loaiVacXins.Any())
            {
                TempData["Error"] = "Hiện tại chưa có loại vắc xin nào trong hệ thống. Vui lòng liên hệ quản trị viên.";
                return RedirectToAction("Index");
            }
            
            ViewData["LoaiVacXins"] = loaiVacXins;
            ViewData["HoSoSucKhoes"] = hoSos;

            return View();
        }

        // POST: Vaccination/Book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(DangKyLichTiem model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaND == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Validate hồ sơ được chọn (model.MaHS vẫn là từ form, nhưng DangKyLichTiem không còn MaHS nữa)
            // Lấy MaHS từ form data thay vì từ model
            var maHSFromForm = Request.Form["MaHS"].FirstOrDefault();
            if (string.IsNullOrEmpty(maHSFromForm) || !int.TryParse(maHSFromForm, out int maHSValue))
            {
                TempData["Error"] = "Vui lòng chọn hồ sơ sức khỏe.";
                return RedirectToAction("Book");
            }
            
            var hoSo = await _context.HoSoSucKhoes
                .FirstOrDefaultAsync(h => h.MaHS == maHSValue && h.MaND == user.MaND);

            if (hoSo == null)
            {
                TempData["Error"] = "Hồ sơ sức khỏe không hợp lệ.";
                
                var loaiVacXins = await _context.LoaiVacXins
                    .OrderBy(l => l.TenLoaiVX)
                    .ToListAsync();
                ViewData["LoaiVacXins"] = loaiVacXins ?? new List<LoaiVacXin>();
                
                var hoSos = await _context.HoSoSucKhoes
                    .Where(h => h.MaND == user.MaND)
                    .ToListAsync();
                ViewData["HoSoSucKhoes"] = hoSos;
                
                return View(model);
            }

            // Lấy thông tin loại vắc xin để hiển thị
            var loaiVacXin = await _context.LoaiVacXins
                .FirstOrDefaultAsync(l => l.MaLoaiVX == model.MaLoaiVX);

            if (loaiVacXin == null)
            {
                TempData["Error"] = "Loại vắc xin không hợp lệ.";
                
                var loaiVacXins = await _context.LoaiVacXins
                    .OrderBy(l => l.TenLoaiVX)
                    .ToListAsync();
                ViewData["LoaiVacXins"] = loaiVacXins ?? new List<LoaiVacXin>();
                
                var hoSos = await _context.HoSoSucKhoes
                    .Where(h => h.MaND == user.MaND)
                    .ToListAsync();
                ViewData["HoSoSucKhoes"] = hoSos;
                
                return View(model);
            }

            // Lưu thông tin vào session để hiển thị trang xác nhận
            HttpContext.Session.SetInt32("VacBooking_MaHS", maHSValue);
            HttpContext.Session.SetInt32("VacBooking_MaLoaiVX", model.MaLoaiVX.Value);
            HttpContext.Session.SetString("VacBooking_NgayTiem", model.NgayTiem.Value.ToString("yyyy-MM-dd"));
            HttpContext.Session.SetString("VacBooking_ThoiGianTiem", model.ThoiGianTiem.ToString());
            HttpContext.Session.SetString("VacBooking_GhiChu", model.GhiChu ?? "");

            return RedirectToAction("ConfirmBooking");
        }

        // GET: Vaccination/ConfirmBooking - Xác nhận thông tin đặt lịch
        public async Task<IActionResult> ConfirmBooking()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaND == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy dữ liệu từ session
            var maHS = HttpContext.Session.GetInt32("VacBooking_MaHS");
            var maLoaiVX = HttpContext.Session.GetInt32("VacBooking_MaLoaiVX");
            var ngayTiemStr = HttpContext.Session.GetString("VacBooking_NgayTiem");
            var thoiGianTiemStr = HttpContext.Session.GetString("VacBooking_ThoiGianTiem");
            var ghiChu = HttpContext.Session.GetString("VacBooking_GhiChu");

            if (!maHS.HasValue || !maLoaiVX.HasValue || string.IsNullOrEmpty(ngayTiemStr))
            {
                TempData["Error"] = "Phiên làm việc đã hết hạn. Vui lòng đăng ký lại.";
                return RedirectToAction("Book");
            }

            // Lấy thông tin chi tiết
            var hoSo = await _context.HoSoSucKhoes
                .FirstOrDefaultAsync(h => h.MaHS == maHS.Value && h.MaND == user.MaND);
            
            var loaiVacXin = await _context.LoaiVacXins
                .FirstOrDefaultAsync(l => l.MaLoaiVX == maLoaiVX.Value);

            if (hoSo == null || loaiVacXin == null)
            {
                TempData["Error"] = "Thông tin không hợp lệ.";
                return RedirectToAction("Book");
            }

            var model = new DangKyLichTiem
            {
                // Không cần MaHS nữa, sẽ lưu vào KhamLamSang
                MaLoaiVX = maLoaiVX.Value,
                NgayTiem = DateTime.Parse(ngayTiemStr),
                ThoiGianTiem = TimeSpan.Parse(thoiGianTiemStr),
                GhiChu = ghiChu
            };

            ViewBag.HoSo = hoSo;
            ViewBag.LoaiVacXin = loaiVacXin;

            return View(model);
        }

        // POST: Vaccination/ConfirmBooking - Xác nhận và tạo đăng ký
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmBooking(bool confirmed)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaND == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy dữ liệu từ session
            var maHS = HttpContext.Session.GetInt32("VacBooking_MaHS");
            var maLoaiVX = HttpContext.Session.GetInt32("VacBooking_MaLoaiVX");
            var ngayTiemStr = HttpContext.Session.GetString("VacBooking_NgayTiem");
            var thoiGianTiemStr = HttpContext.Session.GetString("VacBooking_ThoiGianTiem");
            var ghiChu = HttpContext.Session.GetString("VacBooking_GhiChu");

            if (!maHS.HasValue || !maLoaiVX.HasValue || string.IsNullOrEmpty(ngayTiemStr))
            {
                TempData["Error"] = "Phiên làm việc đã hết hạn. Vui lòng đăng ký lại.";
                return RedirectToAction("Book");
            }

            var hoSo = await _context.HoSoSucKhoes
                .FirstOrDefaultAsync(h => h.MaHS == maHS.Value && h.MaND == user.MaND);

            if (hoSo == null)
            {
                TempData["Error"] = "Không tìm thấy hồ sơ sức khỏe.";
                return RedirectToAction("Book");
            }

            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                // 1. Tạo đăng ký lịch tiêm
                var dangKy = new DangKyLichTiem
                {
                    MaHS = maHS.Value,
                    MaLoaiVX = maLoaiVX.Value,
                    NgayTiem = DateTime.Parse(ngayTiemStr),
                    ThoiGianTiem = TimeSpan.Parse(thoiGianTiemStr),
                    TrangThai = "Chờ khám",
                    GhiChu = ghiChu,
                    NgayTao = DateTime.Now
                };
                _context.DangKyLichTiems.Add(dangKy);
                await _context.SaveChangesAsync();

                // 2. Tính số thứ tự khám (sequential trong ngày)
                var soThuTu = await _context.KhamLamSangs
                    .Include(k => k.DangKyLichTiem)
                    .Where(k => k.DangKyLichTiem!.NgayTiem.HasValue && 
                                k.DangKyLichTiem.NgayTiem.Value.Date == dangKy.NgayTiem!.Value.Date)
                    .CountAsync() + 1;

                // 3. Tính thời gian khám dự kiến (7:00 + 15 phút * (STT - 1))
                var gioKhamDuKien = TimeSpan.FromHours(7) + TimeSpan.FromMinutes(15 * (soThuTu - 1));

                // 3.5. Tự động gán phòng khám theo chuyên khoa tiêm chủng
                // Tìm chuyên khoa có tên chứa các từ khóa liên quan đến tiêm chủng
                // Ưu tiên tìm theo nhiều từ khóa khác nhau (không phân biệt hoa thường)
                var chuyenKhoaTiemChung = await _context.ChuyenKhoas
                    .Where(ck => ck.TenCK != null && (
                        ck.TenCK.ToLower().Contains("tiêm chủng") || 
                        ck.TenCK.ToLower().Contains("vaccination") ||
                        ck.TenCK.ToLower().Contains("chủng ngừa")))
                    .FirstOrDefaultAsync();

                // Nếu không tìm thấy, tìm chuyên khoa có tên liên quan đến y tế dự phòng hoặc nhi khoa
                if (chuyenKhoaTiemChung == null)
                {
                    chuyenKhoaTiemChung = await _context.ChuyenKhoas
                        .Where(ck => ck.TenCK != null && (
                            ck.TenCK.ToLower().Contains("y tế dự phòng") ||
                            ck.TenCK.ToLower().Contains("nhi khoa")))
                        .FirstOrDefaultAsync();
                }

                // Nếu vẫn không tìm thấy, lấy chuyên khoa đầu tiên có phòng khám
                if (chuyenKhoaTiemChung == null)
                {
                    chuyenKhoaTiemChung = await _context.ChuyenKhoas
                        .Where(ck => _context.PhongKhams.Any(pk => pk.MaCK == ck.MaCK))
                        .FirstOrDefaultAsync();
                }

                // Nếu vẫn không có, lấy chuyên khoa đầu tiên
                if (chuyenKhoaTiemChung == null)
                {
                    chuyenKhoaTiemChung = await _context.ChuyenKhoas.FirstOrDefaultAsync();
                }

                int? maPK = null;
                if (chuyenKhoaTiemChung != null)
                {
                    // Lấy phòng khám đầu tiên của chuyên khoa này
                    var phongKham = await _context.PhongKhams
                        .Where(pk => pk.MaCK == chuyenKhoaTiemChung.MaCK)
                        .OrderBy(pk => pk.MaPK) // Sắp xếp để luôn lấy cùng một phòng nếu có nhiều phòng
                        .FirstOrDefaultAsync();
                    
                    if (phongKham != null)
                    {
                        maPK = phongKham.MaPK;
                    }
                    else
                    {
                        // Nếu chuyên khoa không có phòng khám, tìm phòng khám đầu tiên có sẵn
                        var phongKhamBackup = await _context.PhongKhams
                            .OrderBy(pk => pk.MaPK)
                            .FirstOrDefaultAsync();
                        
                        if (phongKhamBackup != null)
                        {
                            maPK = phongKhamBackup.MaPK;
                        }
                    }
                }

                // 4. Tạo phiếu khám lâm sàng
                var khamLamSang = new KhamLamSang
                {
                    MaLichTiem = dangKy.MaLichTiem,
                    SoThuTuKham = soThuTu,
                    ThoiGianKhamDuKien = gioKhamDuKien,
                    MaPK = maPK, // Tự động gán phòng khám
                    NgayTao = DateTime.Now
                };
                _context.KhamLamSangs.Add(khamLamSang);
                await _context.SaveChangesAsync();

                // 5. Tạo thông báo
                var thongBao = new ThongBao
                {
                    MaND = hoSo.MaND,
                    TieuDe = "Đăng ký lịch tiêm chủng thành công",
                    NoiDung = $"Phiếu khám lâm sàng:\n" +
                              $"- Số thứ tự khám: {soThuTu}\n" +
                              $"- Thời gian khám dự kiến: {gioKhamDuKien:hh\\:mm}\n" +
                              $"- Ngày khám: {dangKy.NgayTiem:dd/MM/yyyy}\n" +
                              $"Vui lòng đến đúng giờ để được khám.",
                    NgayTao = DateTime.Now,
                    NgayGui = DateTime.Now,
                    DaDoc = false
                };
                _context.ThongBaos.Add(thongBao);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                // Xóa session
                HttpContext.Session.Remove("VacBooking_MaHS");
                HttpContext.Session.Remove("VacBooking_MaLoaiVX");
                HttpContext.Session.Remove("VacBooking_NgayTiem");
                HttpContext.Session.Remove("VacBooking_ThoiGianTiem");
                HttpContext.Session.Remove("VacBooking_GhiChu");

                // Redirect đến trang Success để hiển thị phiếu khám lâm sàng
                return RedirectToAction("Success", new { id = dangKy.MaLichTiem });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error booking vaccination appointment");
                TempData["Error"] = "Có lỗi xảy ra khi đặt lịch. Vui lòng thử lại.";
                return RedirectToAction("Book");
            }
        }

        // GET: Vaccination/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var appointment = await _context.DangKyLichTiems
                .Include(d => d.LoaiVacXin)
                .Include(d => d.HoSoSucKhoe)
                    .ThenInclude(h => h.NguoiDung)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.BacSi)
                        .ThenInclude(b => b.ChuyenKhoa)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhongKham)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhieuTiems)
                        .ThenInclude(p => p.VacXin)
                            .ThenInclude(v => v.LoaiVacXin)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhieuTiems)
                        .ThenInclude(p => p.PhongKham)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhieuTiems)
                        .ThenInclude(p => p.ThanhToan)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhieuTiems)
                        .ThenInclude(p => p.KetQuaTiem)
                            .ThenInclude(kq => kq.NhanVienYTe)
                .FirstOrDefaultAsync(d => d.MaLichTiem == id);

            if (appointment == null)
            {
                TempData["Error"] = "Không tìm thấy lịch tiêm chủng.";
                return RedirectToAction("Index");
            }

            // Kiểm tra quyền: Quản trị viên có quyền xem tất cả, hoặc bệnh nhân sở hữu
            bool isAdmin = User.IsInRole("Quản Trị Viên");
            if (!isAdmin && (user.MaND == null || appointment.HoSoSucKhoe?.MaND != user.MaND))
            {
                TempData["Error"] = "Bạn không có quyền xem lịch tiêm chủng này.";
                return RedirectToAction("Index");
            }

            return View(appointment);
        }

        // GET: Vaccination/Success/5 - Hiển thị phiếu khám lâm sàng sau khi đăng ký thành công
        public async Task<IActionResult> Success(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var appointment = await _context.DangKyLichTiems
                .Include(d => d.LoaiVacXin)
                .Include(d => d.HoSoSucKhoe)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhongKham)
                        .ThenInclude(p => p.ChuyenKhoa)
                .FirstOrDefaultAsync(d => d.MaLichTiem == id);

            if (appointment == null)
            {
                TempData["Error"] = "Không tìm thấy lịch tiêm chủng.";
                return RedirectToAction("Index");
            }

            // Kiểm tra quyền: Quản trị viên có quyền xem tất cả, hoặc bệnh nhân sở hữu
            bool isAdmin = User.IsInRole("Quản Trị Viên");
            if (!isAdmin && (user.MaND == null || appointment.HoSoSucKhoe?.MaND != user.MaND))
            {
                TempData["Error"] = "Bạn không có quyền xem lịch tiêm chủng này.";
                return RedirectToAction("Index");
            }

            if (appointment.KhamLamSang == null)
            {
                TempData["Error"] = "Phiếu khám lâm sàng chưa được tạo.";
                return RedirectToAction("Index");
            }

            return View(appointment);
        }

        // GET: Vaccination/Cancel/5
        public async Task<IActionResult> Cancel(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaND == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var appointment = await _context.DangKyLichTiems
                .Include(d => d.LoaiVacXin)
                .Include(d => d.HoSoSucKhoe)
                    .ThenInclude(h => h.NguoiDung)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.BacSi)
                .FirstOrDefaultAsync(d => d.MaLichTiem == id);

            if (appointment == null)
            {
                TempData["Error"] = "Không tìm thấy lịch tiêm chủng.";
                return RedirectToAction("Index");
            }

            // Chỉ cho phép bệnh nhân sở hữu hủy lịch, admin không thể hủy
            if (!User.IsInRole("Bệnh Nhân") || appointment.HoSoSucKhoe?.MaND != user.MaND)
            {
                TempData["Error"] = "Bạn không có quyền hủy lịch tiêm chủng này. Chỉ bệnh nhân sở hữu lịch mới có thể hủy.";
                return RedirectToAction("Index");
            }

            if (appointment.TrangThai != "Chờ khám")
            {
                TempData["Error"] = "Không thể hủy lịch tiêm chủng đã được xử lý.";
                return RedirectToAction("Details", new { id });
            }

            return View(appointment);
        }

        // POST: Vaccination/Cancel/5
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaND == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var appointment = await _context.DangKyLichTiems
                .Include(d => d.HoSoSucKhoe)
                .Include(d => d.LoaiVacXin)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhongKham)
                        .ThenInclude(p => p.ChuyenKhoa)
                .FirstOrDefaultAsync(d => d.MaLichTiem == id);

            if (appointment == null)
            {
                TempData["Error"] = "Không tìm thấy lịch tiêm chủng.";
                return RedirectToAction("Index");
            }

            // Chỉ cho phép bệnh nhân sở hữu hủy lịch, admin không thể hủy
            if (!User.IsInRole("Bệnh Nhân") || appointment.HoSoSucKhoe?.MaND != user.MaND)
            {
                TempData["Error"] = "Bạn không có quyền hủy lịch tiêm chủng này. Chỉ bệnh nhân sở hữu lịch mới có thể hủy.";
                return RedirectToAction("Index");
            }

            try
            {
                appointment.TrangThai = "Đã hủy";
                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã hủy lịch tiêm chủng thành công.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error canceling vaccination appointment");
                TempData["Error"] = "Có lỗi xảy ra khi hủy lịch. Vui lòng thử lại.";
                return RedirectToAction("Details", new { id });
            }
        }

        // GET: Vaccination/PayVaccination/5
        public async Task<IActionResult> PayVaccination(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaND == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var phieuTiem = await _context.PhieuTiems
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.DangKyLichTiem)
                        .ThenInclude(d => d.HoSoSucKhoe)
                .Include(p => p.VacXin)
                    .ThenInclude(v => v.LoaiVacXin)
                .Include(p => p.PhongKham)
                .FirstOrDefaultAsync(p => p.MaPhieuTiem == id);

            if (phieuTiem == null)
            {
                TempData["Error"] = "Không tìm thấy phiếu tiêm.";
                return RedirectToAction("Index");
            }

            // Kiểm tra quyền
            if (phieuTiem.KhamLamSang?.DangKyLichTiem?.HoSoSucKhoe?.MaND != user.MaND)
            {
                TempData["Error"] = "Bạn không có quyền thanh toán phiếu tiêm này.";
                return RedirectToAction("Index");
            }

            // Kiểm tra đã thanh toán chưa
            if (phieuTiem.TrangThaiThanhToan != "Chưa thanh toán")
            {
                TempData["Info"] = "Phiếu tiêm này đã được thanh toán.";
                return RedirectToAction("Details", new { id = phieuTiem.KhamLamSang.DangKyLichTiem.MaLichTiem });
            }

            ViewBag.PhuongThucThanhToans = await _context.PhuongThucThanhToans.ToListAsync();
            return View(phieuTiem);
        }

        // POST: Vaccination/PayVaccination/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PayVaccination(int id, int maPTTT)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaND == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var phieuTiem = await _context.PhieuTiems
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.DangKyLichTiem)
                        .ThenInclude(d => d.HoSoSucKhoe)
                .FirstOrDefaultAsync(p => p.MaPhieuTiem == id);

            if (phieuTiem == null)
            {
                TempData["Error"] = "Không tìm thấy phiếu tiêm.";
                return RedirectToAction("Index");
            }

            // Kiểm tra quyền
            if (phieuTiem.KhamLamSang?.DangKyLichTiem?.HoSoSucKhoe?.MaND != user.MaND)
            {
                TempData["Error"] = "Bạn không có quyền thanh toán phiếu tiêm này.";
                return RedirectToAction("Index");
            }

            // Kiểm tra đã thanh toán chưa
            if (phieuTiem.TrangThaiThanhToan != "Chưa thanh toán")
            {
                TempData["Info"] = "Phiếu tiêm này đã được thanh toán.";
                return RedirectToAction("Details", new { id = phieuTiem.KhamLamSang.DangKyLichTiem.MaLichTiem });
            }

            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                // 1. Tạo thanh toán
                var thanhToan = new ThanhToan
                {
                    MaPhieuTiem = id,
                    SoTien = phieuTiem.GiaTien,
                    NgayTT = DateTime.Now,
                    MaPTTT = maPTTT,
                    MaTrangThaiTT = 1 // Đã thanh toán
                };
                _context.ThanhToans.Add(thanhToan);
                await _context.SaveChangesAsync();

                // 2. Cập nhật phiếu tiêm
                phieuTiem.MaThanhToan = thanhToan.MaTT;
                phieuTiem.TrangThaiThanhToan = "Đã thanh toán";
                await _context.SaveChangesAsync();

                // 3. Thông báo cho bệnh nhân
                if (phieuTiem.KhamLamSang?.DangKyLichTiem?.HoSoSucKhoe != null)
                {
                    var thongBao = new ThongBao
                    {
                        MaND = phieuTiem.KhamLamSang.DangKyLichTiem.HoSoSucKhoe.MaND,
                        TieuDe = "Thanh toán thành công",
                        NoiDung = $"Bạn đã thanh toán thành công cho phiếu tiêm chủng.\n" +
                                  $"- Số thứ tự tiêm: {phieuTiem.SoThuTuTiem}\n" +
                                  $"- Số tiền: {phieuTiem.GiaTien:N0} VNĐ\n" +
                                  $"Vui lòng đến đúng giờ để được tiêm chủng.",
                        NgayTao = DateTime.Now,
                        NgayGui = DateTime.Now,
                        DaDoc = false
                    };
                    _context.ThongBaos.Add(thongBao);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                TempData["Success"] = "Thanh toán thành công! Vui lòng đến đúng giờ để được tiêm chủng.";
                return RedirectToAction("Details", new { id = phieuTiem.KhamLamSang.DangKyLichTiem.MaLichTiem });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error paying vaccination");
                TempData["Error"] = "Có lỗi xảy ra khi thanh toán. Vui lòng thử lại.";
                
                ViewBag.PhuongThucThanhToans = await _context.PhuongThucThanhToans.ToListAsync();
                return View(phieuTiem);
            }
        }

        // GET: Vaccination/DownloadPDF/5
        public async Task<IActionResult> DownloadPDF(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.MaND == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var appointment = await _context.DangKyLichTiems
                .Include(d => d.LoaiVacXin)
                .Include(d => d.HoSoSucKhoe)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhongKham)
                        .ThenInclude(p => p.ChuyenKhoa)
                .FirstOrDefaultAsync(d => d.MaLichTiem == id);

            if (appointment == null)
            {
                TempData["Error"] = "Không tìm thấy lịch tiêm chủng.";
                return RedirectToAction("Index");
            }

            if (appointment.HoSoSucKhoe?.MaND != user.MaND && !User.IsInRole("Quản Trị Viên"))
            {
                TempData["Error"] = "Bạn không có quyền tải phiếu này.";
                return RedirectToAction("Index");
            }

            if (appointment.KhamLamSang == null)
            {
                TempData["Error"] = "Phiếu khám lâm sàng chưa được tạo.";
                return RedirectToAction("Index");
            }

            // Tạo PDF document với QuestPDF
            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    page.Header()
                        .AlignCenter()
                        .Text("PHIẾU KHÁM LÂM SÀNG TRƯỚC TIÊM CHỦNG")
                        .FontSize(20)
                        .Bold()
                        .FontColor(Colors.Blue.Medium);

                    page.Content()
                        .Column(column =>
                        {
                            column.Spacing(10);

                            // Thông tin bệnh nhân
                            column.Item().Text("THÔNG TIN BỆNH NHÂN").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                            column.Item().PaddingBottom(5).Row(row =>
                            {
                                row.RelativeItem().Text($"Họ tên: {appointment.HoSoSucKhoe?.HoTen ?? "N/A"}");
                                row.RelativeItem().Text($"Ngày sinh: {(appointment.HoSoSucKhoe?.NgaySinh?.ToString("dd/MM/yyyy") ?? "N/A")}");
                            });
                            column.Item().PaddingBottom(5).Row(row =>
                            {
                                row.RelativeItem().Text($"Giới tính: {appointment.HoSoSucKhoe?.GioiTinh ?? "N/A"}");
                                row.RelativeItem().Text($"CCCD: {appointment.HoSoSucKhoe?.SoCCCD ?? "N/A"}");
                            });

                            column.Item().PaddingTop(10);

                            // Thông tin vắc xin
                            column.Item().Text("THÔNG TIN VẮC XIN").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                            column.Item().PaddingBottom(5).Text($"Loại vắc xin: {appointment.LoaiVacXin?.TenLoaiVX ?? "N/A"}");
                            if (appointment.LoaiVacXin?.Gia.HasValue == true)
                            {
                                column.Item().PaddingBottom(5).Text($"Giá: {appointment.LoaiVacXin.Gia.Value:N0} VNĐ");
                            }

                            column.Item().PaddingTop(10);

                            // Thông tin khám
                            column.Item().Text("THÔNG TIN KHÁM").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                            column.Item().PaddingBottom(5).Row(row =>
                            {
                                row.RelativeItem().Text($"Ngày khám: {appointment.NgayTiem?.ToString("dd/MM/yyyy") ?? "N/A"}");
                                row.RelativeItem().Text($"Thời gian khám dự kiến: {appointment.KhamLamSang.ThoiGianKhamDuKien?.ToString(@"hh\:mm") ?? "N/A"}");
                            });
                            column.Item().PaddingBottom(5).Row(row =>
                            {
                                row.RelativeItem().Text($"Số thứ tự khám: {appointment.KhamLamSang.SoThuTuKham ?? 0}");
                                if (appointment.KhamLamSang.PhongKham != null)
                                {
                                    row.RelativeItem().Text($"Phòng khám: {appointment.KhamLamSang.PhongKham.TenPK}");
                                }
                            });

                            if (!string.IsNullOrEmpty(appointment.GhiChu))
                            {
                                column.Item().PaddingTop(10);
                                column.Item().Text("GHI CHÚ").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                                column.Item().PaddingBottom(5).Text(appointment.GhiChu);
                            }

                            // Footer
                            column.Item().PaddingTop(20).AlignCenter().Text($"Phiếu khám lâm sàng được tạo tự động từ hệ thống\nNgày in: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}").FontSize(8).FontColor(Colors.Grey.Medium);
                        });
                });
            })
            .GeneratePdf();

            // Trả về file PDF để tải về
            var fileName = $"PhieuKhamLamSang_{appointment.MaLichTiem}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
