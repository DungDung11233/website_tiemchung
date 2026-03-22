using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Quản Trị Viên")]
    public class KhoThuocController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<KhoThuocController> _logger;

        public KhoThuocController(ApplicationDbContext context, ILogger<KhoThuocController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: KhoThuoc
        public async Task<IActionResult> Index()
        {
            var khoThuocs = await _context.KhoThuocs
                .Include(k => k.BenhVien)
                .Include(k => k.Thuocs)
                .OrderBy(k => k.TenKho)
                .ToListAsync();
            return View(khoThuocs);
        }

        // GET: KhoThuoc/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khoThuoc = await _context.KhoThuocs
                .Include(k => k.BenhVien)
                .Include(k => k.Thuocs)
                .FirstOrDefaultAsync(m => m.MaKhoThuoc == id);
            if (khoThuoc == null)
            {
                return NotFound();
            }

            return View(khoThuoc);
        }

        // GET: KhoThuoc/Create
        public async Task<IActionResult> Create()
        {
            ViewData["MaBV"] = new SelectList(
                await _context.BenhViens.OrderBy(bv => bv.TenBV).ToListAsync(),
                "MaBV",
                "TenBV");
            return View();
        }

        // POST: KhoThuoc/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenKho,DiaChi,DienThoai,MaBV")] KhoThuoc khoThuoc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(khoThuoc);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm kho thuốc thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaBV"] = new SelectList(
                await _context.BenhViens.OrderBy(bv => bv.TenBV).ToListAsync(),
                "MaBV",
                "TenBV",
                khoThuoc.MaBV);
            return View(khoThuoc);
        }

        // GET: KhoThuoc/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khoThuoc = await _context.KhoThuocs.FindAsync(id);
            if (khoThuoc == null)
            {
                return NotFound();
            }
            ViewData["MaBV"] = new SelectList(
                await _context.BenhViens.OrderBy(bv => bv.TenBV).ToListAsync(),
                "MaBV",
                "TenBV",
                khoThuoc.MaBV);
            return View(khoThuoc);
        }

        // POST: KhoThuoc/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaKhoThuoc,TenKho,DiaChi,DienThoai,MaBV")] KhoThuoc khoThuoc)
        {
            if (id != khoThuoc.MaKhoThuoc)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(khoThuoc);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật kho thuốc thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KhoThuocExists(khoThuoc.MaKhoThuoc))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaBV"] = new SelectList(
                await _context.BenhViens.OrderBy(bv => bv.TenBV).ToListAsync(),
                "MaBV",
                "TenBV",
                khoThuoc.MaBV);
            return View(khoThuoc);
        }

        // GET: KhoThuoc/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khoThuoc = await _context.KhoThuocs
                .Include(k => k.BenhVien)
                .Include(k => k.Thuocs)
                .FirstOrDefaultAsync(m => m.MaKhoThuoc == id);
            if (khoThuoc == null)
            {
                return NotFound();
            }

            // Kiểm tra xem kho thuốc có đang được sử dụng không
            var hasMedicines = khoThuoc.Thuocs.Any();

            ViewBag.HasMedicines = hasMedicines;
            ViewBag.MedicineCount = khoThuoc.Thuocs.Count;

            return View(khoThuoc);
        }

        // POST: KhoThuoc/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var khoThuoc = await _context.KhoThuocs
                .Include(k => k.Thuocs)
                .FirstOrDefaultAsync(k => k.MaKhoThuoc == id);
            
            if (khoThuoc != null)
            {
                // Kiểm tra xem kho thuốc có thuốc không
                if (khoThuoc.Thuocs.Any())
                {
                    TempData["ErrorMessage"] = "Không thể xóa kho thuốc này vì còn thuốc trong kho! Vui lòng xóa hoặc di chuyển các thuốc trước.";
                    return RedirectToAction(nameof(Index));
                }

                _context.KhoThuocs.Remove(khoThuoc);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa kho thuốc thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool KhoThuocExists(int id)
        {
            return _context.KhoThuocs.Any(e => e.MaKhoThuoc == id);
        }
    }
}

