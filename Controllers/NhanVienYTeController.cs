using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Quản Trị Viên")]
    public class NhanVienYTeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<NhanVienYTeController> _logger;

        public NhanVienYTeController(ApplicationDbContext context, ILogger<NhanVienYTeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: NhanVienYTe
        public async Task<IActionResult> Index()
        {
            var nhanVienYTes = await _context.NhanVienYTes
                .Include(n => n.BenhVien)
                .OrderBy(n => n.TenNV)
                .ToListAsync();

            return View(nhanVienYTes);
        }

        // GET: NhanVienYTe/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanVienYTe = await _context.NhanVienYTes
                .Include(n => n.BenhVien)
                .FirstOrDefaultAsync(m => m.MaNV == id);

            if (nhanVienYTe == null)
            {
                return NotFound();
            }

            return View(nhanVienYTe);
        }

        // GET: NhanVienYTe/Create
        public IActionResult Create()
        {
            ViewBag.BenhViens = new SelectList(_context.BenhViens.OrderBy(b => b.TenBV), "MaBV", "TenBV");
            return View();
        }

        // POST: NhanVienYTe/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenNV,ChucVu,MaBV")] NhanVienYTe nhanVienYTe)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(nhanVienYTe);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Đã thêm nhân viên y tế '{nhanVienYTe.TenNV}' thành công.";
                    _logger.LogInformation("Created NhanVienYTe: {TenNV}, MaBV: {MaBV}", nhanVienYTe.TenNV, nhanVienYTe.MaBV);
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating NhanVienYTe");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi thêm nhân viên y tế. Vui lòng thử lại.");
                }
            }

            ViewBag.BenhViens = new SelectList(_context.BenhViens.OrderBy(b => b.TenBV), "MaBV", "TenBV", nhanVienYTe.MaBV);
            return View(nhanVienYTe);
        }

        // GET: NhanVienYTe/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanVienYTe = await _context.NhanVienYTes.FindAsync(id);
            if (nhanVienYTe == null)
            {
                return NotFound();
            }

            ViewBag.BenhViens = new SelectList(_context.BenhViens.OrderBy(b => b.TenBV), "MaBV", "TenBV", nhanVienYTe.MaBV);
            return View(nhanVienYTe);
        }

        // POST: NhanVienYTe/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaNV,TenNV,ChucVu,MaBV")] NhanVienYTe nhanVienYTe)
        {
            if (id != nhanVienYTe.MaNV)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nhanVienYTe);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Đã cập nhật thông tin nhân viên y tế '{nhanVienYTe.TenNV}' thành công.";
                    _logger.LogInformation("Updated NhanVienYTe: {MaNV}, {TenNV}", nhanVienYTe.MaNV, nhanVienYTe.TenNV);
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NhanVienYTeExists(nhanVienYTe.MaNV))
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
                    _logger.LogError(ex, "Error updating NhanVienYTe");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật thông tin nhân viên y tế. Vui lòng thử lại.");
                }
            }

            ViewBag.BenhViens = new SelectList(_context.BenhViens.OrderBy(b => b.TenBV), "MaBV", "TenBV", nhanVienYTe.MaBV);
            return View(nhanVienYTe);
        }

        // GET: NhanVienYTe/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanVienYTe = await _context.NhanVienYTes
                .Include(n => n.BenhVien)
                .FirstOrDefaultAsync(m => m.MaNV == id);

            if (nhanVienYTe == null)
            {
                return NotFound();
            }

            return View(nhanVienYTe);
        }

        // POST: NhanVienYTe/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nhanVienYTe = await _context.NhanVienYTes.FindAsync(id);
            if (nhanVienYTe == null)
            {
                return NotFound();
            }

            try
            {
                // Kiểm tra xem nhân viên y tế có đang được sử dụng không
                var hasPhieuTiem = await _context.KetQuaTiems.AnyAsync(k => k.MaNV == id);
                var hasPhieuKhamBenh = await _context.PhieuKhamBenhs.AnyAsync(p => p.MaNV == id);

                if (hasPhieuTiem || hasPhieuKhamBenh)
                {
                    TempData["ErrorMessage"] = $"Không thể xóa nhân viên y tế '{nhanVienYTe.TenNV}' vì đang có dữ liệu liên quan.";
                    return RedirectToAction(nameof(Index));
                }

                _context.NhanVienYTes.Remove(nhanVienYTe);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"Đã xóa nhân viên y tế '{nhanVienYTe.TenNV}' thành công.";
                _logger.LogInformation("Deleted NhanVienYTe: {MaNV}, {TenNV}", nhanVienYTe.MaNV, nhanVienYTe.TenNV);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting NhanVienYTe");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa nhân viên y tế. Vui lòng thử lại.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool NhanVienYTeExists(int id)
        {
            return _context.NhanVienYTes.Any(e => e.MaNV == id);
        }
    }
}

