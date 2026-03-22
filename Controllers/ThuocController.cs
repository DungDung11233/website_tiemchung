using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Quản Trị Viên")]
    public class ThuocController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ThuocController> _logger;

        public ThuocController(ApplicationDbContext context, ILogger<ThuocController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Thuoc
        public async Task<IActionResult> Index()
        {
            var thuocs = await _context.Thuocs
                .Include(t => t.KhoThuoc)
                    .ThenInclude(k => k.BenhVien)
                .OrderBy(t => t.TenThuoc)
                .ToListAsync();
            return View(thuocs);
        }

        // GET: Thuoc/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thuoc = await _context.Thuocs
                .Include(t => t.KhoThuoc)
                    .ThenInclude(k => k.BenhVien)
                .FirstOrDefaultAsync(m => m.MaThuoc == id);
            if (thuoc == null)
            {
                return NotFound();
            }

            return View(thuoc);
        }

        // GET: Thuoc/Create
        public async Task<IActionResult> Create()
        {
            ViewData["MaKhoThuoc"] = new SelectList(
                await _context.KhoThuocs
                    .Include(k => k.BenhVien)
                    .Select(k => new { k.MaKhoThuoc, TenKho = $"{k.TenKho} - {k.BenhVien.TenBV}" })
                    .ToListAsync(),
                "MaKhoThuoc",
                "TenKho");
            return View();
        }

        // POST: Thuoc/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenThuoc,DonVi,Gia,SoLuong,MaKhoThuoc")] Thuoc thuoc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(thuoc);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm thuốc thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaKhoThuoc"] = new SelectList(
                await _context.KhoThuocs
                    .Include(k => k.BenhVien)
                    .Select(k => new { k.MaKhoThuoc, TenKho = $"{k.TenKho} - {k.BenhVien.TenBV}" })
                    .ToListAsync(),
                "MaKhoThuoc",
                "TenKho",
                thuoc.MaKhoThuoc);
            return View(thuoc);
        }

        // GET: Thuoc/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thuoc = await _context.Thuocs.FindAsync(id);
            if (thuoc == null)
            {
                return NotFound();
            }
            ViewData["MaKhoThuoc"] = new SelectList(
                await _context.KhoThuocs
                    .Include(k => k.BenhVien)
                    .Select(k => new { k.MaKhoThuoc, TenKho = $"{k.TenKho} - {k.BenhVien.TenBV}" })
                    .ToListAsync(),
                "MaKhoThuoc",
                "TenKho",
                thuoc.MaKhoThuoc);
            return View(thuoc);
        }

        // POST: Thuoc/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaThuoc,TenThuoc,DonVi,Gia,SoLuong,MaKhoThuoc")] Thuoc thuoc)
        {
            if (id != thuoc.MaThuoc)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(thuoc);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật thuốc thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ThuocExists(thuoc.MaThuoc))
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
            ViewData["MaKhoThuoc"] = new SelectList(
                await _context.KhoThuocs
                    .Include(k => k.BenhVien)
                    .Select(k => new { k.MaKhoThuoc, TenKho = $"{k.TenKho} - {k.BenhVien.TenBV}" })
                    .ToListAsync(),
                "MaKhoThuoc",
                "TenKho",
                thuoc.MaKhoThuoc);
            return View(thuoc);
        }

        // GET: Thuoc/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thuoc = await _context.Thuocs
                .Include(t => t.KhoThuoc)
                    .ThenInclude(k => k.BenhVien)
                .FirstOrDefaultAsync(m => m.MaThuoc == id);
            if (thuoc == null)
            {
                return NotFound();
            }

            // Kiểm tra xem thuốc có đang được sử dụng trong đơn thuốc không
            var isUsed = await _context.CT_DonThuocs
                .AnyAsync(ct => ct.MaThuoc == id);

            ViewBag.IsUsed = isUsed;

            return View(thuoc);
        }

        // POST: Thuoc/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var thuoc = await _context.Thuocs.FindAsync(id);
            if (thuoc != null)
            {
                // Kiểm tra xem thuốc có đang được sử dụng không
                var isUsed = await _context.CT_DonThuocs
                    .AnyAsync(ct => ct.MaThuoc == id);

                if (isUsed)
                {
                    TempData["ErrorMessage"] = "Không thể xóa thuốc này vì đang được sử dụng trong đơn thuốc!";
                    return RedirectToAction(nameof(Index));
                }

                _context.Thuocs.Remove(thuoc);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa thuốc thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ThuocExists(int id)
        {
            return _context.Thuocs.Any(e => e.MaThuoc == id);
        }
    }
}

