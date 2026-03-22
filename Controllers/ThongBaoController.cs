using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize]
    public class ThongBaoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ThongBaoController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: ThongBao
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var thongBaos = await _context.ThongBaos
                .Where(tb => tb.MaND == user.MaND.Value)
                .OrderByDescending(tb => tb.NgayGui)
                .ToListAsync();

            return View(thongBaos);
        }

        // GET: ThongBao/GetUnreadCount - API để lấy số thông báo chưa đọc
        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return Json(new { count = 0 });
            }

            var unreadCount = await _context.ThongBaos
                .CountAsync(tb => tb.MaND == user.MaND.Value && !tb.DaDoc);

            return Json(new { count = unreadCount });
        }

        // POST: ThongBao/MarkAsRead/5 - Đánh dấu thông báo là đã đọc
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return Json(new { success = false, message = "Người dùng không hợp lệ" });
            }

            var thongBao = await _context.ThongBaos
                .FirstOrDefaultAsync(tb => tb.MaTB == id && tb.MaND == user.MaND.Value);

            if (thongBao == null)
            {
                return Json(new { success = false, message = "Thông báo không tồn tại" });
            }

            thongBao.DaDoc = true;
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // POST: ThongBao/MarkAllAsRead - Đánh dấu tất cả thông báo là đã đọc
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return Json(new { success = false, message = "Người dùng không hợp lệ" });
            }

            var thongBaos = await _context.ThongBaos
                .Where(tb => tb.MaND == user.MaND.Value && !tb.DaDoc)
                .ToListAsync();

            foreach (var thongBao in thongBaos)
            {
                thongBao.DaDoc = true;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // GET: ThongBao/GetNotificationsPartial - Lấy partial view cho modal
        [HttpGet]
        public async Task<IActionResult> GetNotificationsPartial()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return PartialView("_NotificationList", new List<ThongBao>());
            }

            var thongBaos = await _context.ThongBaos
                .Where(tb => tb.MaND == user.MaND.Value)
                .OrderByDescending(tb => tb.NgayGui)
                .ToListAsync();

            return PartialView("_NotificationList", thongBaos);
        }

        // GET: ThongBao/Details/5 - Xem chi tiết thông báo
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var thongBao = await _context.ThongBaos
                .Include(tb => tb.KetQuaKham)
                .Include(tb => tb.KetQuaTiem)
                    .ThenInclude(kq => kq!.PhieuTiem)
                        .ThenInclude(pt => pt!.KhamLamSang)
                            .ThenInclude(kls => kls!.DangKyLichTiem)
                .FirstOrDefaultAsync(tb => tb.MaTB == id && tb.MaND == user.MaND.Value);

            if (thongBao == null)
            {
                return NotFound();
            }

            // Đánh dấu thông báo là đã đọc khi xem chi tiết
            if (!thongBao.DaDoc)
            {
                thongBao.DaDoc = true;
                await _context.SaveChangesAsync();
            }

            return View(thongBao);
        }
    }
}

