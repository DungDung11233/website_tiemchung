using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    // Helper class cho rating distribution
    public class RatingDistributionItem
    {
        public int Rating { get; set; }
        public int Count { get; set; }
    }

    [Authorize]
    public class PhanHoiController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<PhanHoiController> _logger;

        public PhanHoiController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<PhanHoiController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: PhanHoi
        // Hiển thị tất cả phản hồi (public để mọi người xem)
        [AllowAnonymous]
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, int? rating = null)
        {
            var query = _context.PhanHois
                .Include(p => p.NguoiDung)
                .Include(p => p.NguoiDungTraLoi)
                .AsQueryable();

            // Lọc theo đánh giá nếu có
            if (rating.HasValue && rating.Value >= 1 && rating.Value <= 5)
            {
                query = query.Where(p => p.DanhGia == rating.Value);
            }

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var phanHois = await query
                .OrderByDescending(p => p.NgayPH)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Tính trung bình đánh giá (chỉ tính những phản hồi có đánh giá)
            var reviewsWithRating = _context.PhanHois.Where(p => p.DanhGia.HasValue);
            var avgRating = await reviewsWithRating
                .AverageAsync(p => (double?)p.DanhGia) ?? 0;

            // Tổng số phản hồi có đánh giá (để tính phần trăm chính xác)
            var totalReviewsWithRating = await reviewsWithRating.CountAsync();
            
            // Tổng số phản hồi (để hiển thị)
            var totalReviews = await _context.PhanHois.CountAsync();
            
            // Phân bổ đánh giá
            var ratingDistribution = await reviewsWithRating
                .GroupBy(p => p.DanhGia.Value)
                .Select(g => new RatingDistributionItem { Rating = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Rating)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.SelectedRating = rating;
            ViewBag.AverageRating = avgRating;
            ViewBag.TotalReviews = totalReviews;
            ViewBag.TotalReviewsWithRating = totalReviewsWithRating;
            ViewBag.RatingDistribution = ratingDistribution;
            ViewBag.IsAdmin = User.IsInRole("Quản Trị Viên");

            return View(phanHois);
        }

        // GET: PhanHoi/MyFeedback
        // Xem phản hồi của bản thân
        public async Task<IActionResult> MyFeedback()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var phanHois = await _context.PhanHois
                .Include(p => p.NguoiDung)
                .Where(p => p.MaND == user.MaND.Value)
                .OrderByDescending(p => p.NgayPH)
                .ToListAsync();

            return View(phanHois);
        }

        // GET: PhanHoi/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PhanHoi/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NoiDung,DanhGia")] PhanHoi phanHoi)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    phanHoi.MaND = user.MaND.Value;
                    phanHoi.NgayPH = DateTime.Now;

                    _context.Add(phanHoi);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Cảm ơn bạn đã gửi phản hồi! Chúng tôi sẽ xem xét và cải thiện dịch vụ.";
                    _logger.LogInformation("Created PhanHoi: MaPH={MaPH}, MaND={MaND}, DanhGia={DanhGia}", 
                        phanHoi.MaPH, phanHoi.MaND, phanHoi.DanhGia);
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating PhanHoi");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi gửi phản hồi. Vui lòng thử lại.");
                }
            }

            return View(phanHoi);
        }

        // GET: PhanHoi/Edit/5
        public async Task<IActionResult> Edit(int? id)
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

            var phanHoi = await _context.PhanHois.FindAsync(id);
            if (phanHoi == null)
            {
                return NotFound();
            }

            // Chỉ cho phép chỉnh sửa phản hồi của chính mình
            if (phanHoi.MaND != user.MaND.Value)
            {
                return Forbid();
            }

            return View(phanHoi);
        }

        // POST: PhanHoi/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaPH,NoiDung,DanhGia,MaND,NgayPH")] PhanHoi phanHoi)
        {
            if (id != phanHoi.MaPH)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            // Kiểm tra quyền
            if (phanHoi.MaND != user.MaND.Value)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(phanHoi);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Đã cập nhật phản hồi thành công.";
                    _logger.LogInformation("Updated PhanHoi: MaPH={MaPH}", phanHoi.MaPH);
                    
                    return RedirectToAction(nameof(MyFeedback));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PhanHoiExists(phanHoi.MaPH))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating PhanHoi");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật phản hồi. Vui lòng thử lại.");
                }
            }

            return View(phanHoi);
        }

        // GET: PhanHoi/Reply/5 - Trả lời phản hồi (chỉ admin)
        [Authorize(Roles = "Quản Trị Viên")]
        public async Task<IActionResult> Reply(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phanHoi = await _context.PhanHois
                .Include(p => p.NguoiDung)
                .FirstOrDefaultAsync(m => m.MaPH == id);

            if (phanHoi == null)
            {
                return NotFound();
            }

            return View(phanHoi);
        }

        // POST: PhanHoi/Reply/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Quản Trị Viên")]
        public async Task<IActionResult> Reply(int id, string traLoi)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var phanHoi = await _context.PhanHois.FindAsync(id);
            if (phanHoi == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(traLoi))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập nội dung trả lời.";
                return RedirectToAction(nameof(Reply), new { id });
            }

            try
            {
                phanHoi.TraLoi = traLoi;
                phanHoi.MaNDTraLoi = user.MaND.Value;
                phanHoi.NgayTraLoi = DateTime.Now;

                _context.Update(phanHoi);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đã trả lời phản hồi thành công.";
                _logger.LogInformation("Admin replied to PhanHoi: MaPH={MaPH}, MaNDTraLoi={MaNDTraLoi}", 
                    phanHoi.MaPH, phanHoi.MaNDTraLoi);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error replying to PhanHoi");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi trả lời phản hồi. Vui lòng thử lại.";
                return RedirectToAction(nameof(Reply), new { id });
            }
        }

        // GET: PhanHoi/Delete/5
        public async Task<IActionResult> Delete(int? id)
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

            var phanHoi = await _context.PhanHois
                .Include(p => p.NguoiDung)
                .FirstOrDefaultAsync(m => m.MaPH == id);

            if (phanHoi == null)
            {
                return NotFound();
            }

            // Cho phép xóa nếu là chủ sở hữu hoặc quản trị viên
            bool isAdmin = User.IsInRole("Quản Trị Viên");
            if (!isAdmin && phanHoi.MaND != user.MaND.Value)
            {
                return Forbid();
            }

            return View(phanHoi);
        }

        // POST: PhanHoi/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var phanHoi = await _context.PhanHois.FindAsync(id);
            if (phanHoi == null)
            {
                return NotFound();
            }

            // Kiểm tra quyền: Quản trị viên có thể xóa bất kỳ, người dùng chỉ xóa của mình
            bool isAdmin = User.IsInRole("Quản Trị Viên");
            if (!isAdmin && phanHoi.MaND != user.MaND.Value)
            {
                return Forbid();
            }

            try
            {
                _context.PhanHois.Remove(phanHoi);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Đã xóa phản hồi thành công.";
                _logger.LogInformation("Deleted PhanHoi: MaPH={MaPH}, DeletedBy={DeletedBy}, IsAdmin={IsAdmin}", 
                    phanHoi.MaPH, user.MaND.Value, isAdmin);
                
                // Quản trị viên quay về Index, người dùng quay về MyFeedback
                return isAdmin ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(MyFeedback));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting PhanHoi");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa phản hồi. Vui lòng thử lại.";
                // Sử dụng lại biến isAdmin đã khai báo ở trên
                return isAdmin ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(MyFeedback));
            }
        }

        private bool PhanHoiExists(int id)
        {
            return _context.PhanHois.Any(e => e.MaPH == id);
        }
    }
}

