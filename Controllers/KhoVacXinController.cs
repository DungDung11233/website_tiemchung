using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Quản Trị Viên")]
    public class KhoVacXinController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<KhoVacXinController> _logger;

        public KhoVacXinController(ApplicationDbContext context, ILogger<KhoVacXinController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: KhoVacXin
        public async Task<IActionResult> Index()
        {
            var khoVacXins = await _context.KhoVacXins
                .Include(k => k.BenhVien)
                .Include(k => k.VacXins)
                .OrderBy(k => k.TenKhoVX)
                .ToListAsync();

            return View(khoVacXins);
        }

        // GET: KhoVacXin/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khoVacXin = await _context.KhoVacXins
                .Include(k => k.BenhVien)
                .Include(k => k.VacXins)
                    .ThenInclude(v => v.LoaiVacXin)
                .FirstOrDefaultAsync(m => m.MaKhoVX == id);

            if (khoVacXin == null)
            {
                return NotFound();
            }

            return View(khoVacXin);
        }

        // GET: KhoVacXin/Create
        public IActionResult Create()
        {
            ViewBag.BenhViens = new SelectList(_context.BenhViens.OrderBy(b => b.TenBV), "MaBV", "TenBV");
            return View();
        }

        // POST: KhoVacXin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenKhoVX,MaBV")] KhoVacXin khoVacXin)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(khoVacXin);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Đã tạo kho vắc xin '{khoVacXin.TenKhoVX}' thành công.";
                    _logger.LogInformation("Created KhoVacXin: {TenKhoVX}, MaBV: {MaBV}", khoVacXin.TenKhoVX, khoVacXin.MaBV);
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating KhoVacXin");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi tạo kho vắc xin. Vui lòng thử lại.");
                }
            }

            ViewBag.BenhViens = new SelectList(_context.BenhViens.OrderBy(b => b.TenBV), "MaBV", "TenBV", khoVacXin.MaBV);
            return View(khoVacXin);
        }

        // GET: KhoVacXin/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khoVacXin = await _context.KhoVacXins.FindAsync(id);
            if (khoVacXin == null)
            {
                return NotFound();
            }

            ViewBag.BenhViens = new SelectList(_context.BenhViens.OrderBy(b => b.TenBV), "MaBV", "TenBV", khoVacXin.MaBV);
            return View(khoVacXin);
        }

        // POST: KhoVacXin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaKhoVX,TenKhoVX,MaBV")] KhoVacXin khoVacXin)
        {
            if (id != khoVacXin.MaKhoVX)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(khoVacXin);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Đã cập nhật kho vắc xin '{khoVacXin.TenKhoVX}' thành công.";
                    _logger.LogInformation("Updated KhoVacXin: {MaKhoVX}, TenKhoVX: {TenKhoVX}", khoVacXin.MaKhoVX, khoVacXin.TenKhoVX);
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KhoVacXinExists(khoVacXin.MaKhoVX))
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
                    _logger.LogError(ex, "Error updating KhoVacXin");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật kho vắc xin. Vui lòng thử lại.");
                }
            }

            ViewBag.BenhViens = new SelectList(_context.BenhViens.OrderBy(b => b.TenBV), "MaBV", "TenBV", khoVacXin.MaBV);
            return View(khoVacXin);
        }

        // GET: KhoVacXin/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khoVacXin = await _context.KhoVacXins
                .Include(k => k.BenhVien)
                .Include(k => k.VacXins)
                .FirstOrDefaultAsync(m => m.MaKhoVX == id);

            if (khoVacXin == null)
            {
                return NotFound();
            }

            return View(khoVacXin);
        }

        // POST: KhoVacXin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var khoVacXin = await _context.KhoVacXins
                .Include(k => k.VacXins)
                .FirstOrDefaultAsync(k => k.MaKhoVX == id);

            if (khoVacXin == null)
            {
                return NotFound();
            }

            // Kiểm tra xem kho vắc xin có vắc xin nào không
            if (khoVacXin.VacXins.Any())
            {
                TempData["ErrorMessage"] = $"Không thể xóa kho vắc xin '{khoVacXin.TenKhoVX}' vì còn {khoVacXin.VacXins.Count} vắc xin trong kho. Vui lòng xóa hoặc chuyển các vắc xin trước.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.KhoVacXins.Remove(khoVacXin);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"Đã xóa kho vắc xin '{khoVacXin.TenKhoVX}' thành công.";
                _logger.LogInformation("Deleted KhoVacXin: {MaKhoVX}, TenKhoVX: {TenKhoVX}", khoVacXin.MaKhoVX, khoVacXin.TenKhoVX);
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting KhoVacXin");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa kho vắc xin. Vui lòng thử lại.";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool KhoVacXinExists(int id)
        {
            return _context.KhoVacXins.Any(e => e.MaKhoVX == id);
        }
    }
}

