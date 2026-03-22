using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Quản Trị Viên")]
    public class VacXinController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<VacXinController> _logger;

        public VacXinController(ApplicationDbContext context, ILogger<VacXinController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: VacXin
        public async Task<IActionResult> Index(int? khoVacXinId)
        {
            var query = _context.VacXins
                .Include(v => v.LoaiVacXin)
                .Include(v => v.KhoVacXin)
                    .ThenInclude(k => k.BenhVien)
                .AsQueryable();

            if (khoVacXinId.HasValue)
            {
                query = query.Where(v => v.MaKhoVX == khoVacXinId.Value);
                var khoVacXin = await _context.KhoVacXins.FindAsync(khoVacXinId.Value);
                ViewBag.KhoVacXinName = khoVacXin?.TenKhoVX;
            }

            var vacXins = await query.OrderBy(v => v.TenVX).ToListAsync();

            ViewBag.KhoVacXinId = khoVacXinId;
            return View(vacXins);
        }

        // GET: VacXin/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vacXin = await _context.VacXins
                .Include(v => v.LoaiVacXin)
                .Include(v => v.KhoVacXin)
                    .ThenInclude(k => k.BenhVien)
                .FirstOrDefaultAsync(m => m.MaVX == id);

            if (vacXin == null)
            {
                return NotFound();
            }

            return View(vacXin);
        }

        // GET: VacXin/Create
        public IActionResult Create(int? khoVacXinId)
        {
            ViewBag.KhoVacXins = new SelectList(_context.KhoVacXins.Include(k => k.BenhVien).OrderBy(k => k.TenKhoVX), "MaKhoVX", "TenKhoVX", khoVacXinId);
            ViewBag.LoaiVacXins = new SelectList(_context.LoaiVacXins.OrderBy(l => l.TenLoaiVX), "MaLoaiVX", "TenLoaiVX");
            ViewBag.KhoVacXinId = khoVacXinId;
            return View();
        }

        // POST: VacXin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenVX,ThanhPhan,SoLuong,MaLoaiVX,MaKhoVX")] VacXin vacXin, int? returnToKho)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(vacXin);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Đã thêm vắc xin '{vacXin.TenVX}' thành công.";
                    _logger.LogInformation("Created VacXin: {TenVX}, MaKhoVX: {MaKhoVX}", vacXin.TenVX, vacXin.MaKhoVX);
                    
                    if (returnToKho.HasValue && returnToKho.Value > 0)
                    {
                        return RedirectToAction(nameof(Index), new { khoVacXinId = returnToKho.Value });
                    }
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating VacXin");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi thêm vắc xin. Vui lòng thử lại.");
                }
            }

            ViewBag.KhoVacXins = new SelectList(_context.KhoVacXins.Include(k => k.BenhVien).OrderBy(k => k.TenKhoVX), "MaKhoVX", "TenKhoVX", vacXin.MaKhoVX);
            ViewBag.LoaiVacXins = new SelectList(_context.LoaiVacXins.OrderBy(l => l.TenLoaiVX), "MaLoaiVX", "TenLoaiVX", vacXin.MaLoaiVX);
            ViewBag.KhoVacXinId = returnToKho;
            return View(vacXin);
        }

        // GET: VacXin/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vacXin = await _context.VacXins.FindAsync(id);
            if (vacXin == null)
            {
                return NotFound();
            }

            ViewBag.KhoVacXins = new SelectList(_context.KhoVacXins.Include(k => k.BenhVien).OrderBy(k => k.TenKhoVX), "MaKhoVX", "TenKhoVX", vacXin.MaKhoVX);
            ViewBag.LoaiVacXins = new SelectList(_context.LoaiVacXins.OrderBy(l => l.TenLoaiVX), "MaLoaiVX", "TenLoaiVX", vacXin.MaLoaiVX);
            return View(vacXin);
        }

        // POST: VacXin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaVX,TenVX,ThanhPhan,SoLuong,MaLoaiVX,MaKhoVX")] VacXin vacXin)
        {
            if (id != vacXin.MaVX)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vacXin);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Đã cập nhật vắc xin '{vacXin.TenVX}' thành công.";
                    _logger.LogInformation("Updated VacXin: {MaVX}, TenVX: {TenVX}", vacXin.MaVX, vacXin.TenVX);
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VacXinExists(vacXin.MaVX))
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
                    _logger.LogError(ex, "Error updating VacXin");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật vắc xin. Vui lòng thử lại.");
                }
            }

            ViewBag.KhoVacXins = new SelectList(_context.KhoVacXins.Include(k => k.BenhVien).OrderBy(k => k.TenKhoVX), "MaKhoVX", "TenKhoVX", vacXin.MaKhoVX);
            ViewBag.LoaiVacXins = new SelectList(_context.LoaiVacXins.OrderBy(l => l.TenLoaiVX), "MaLoaiVX", "TenLoaiVX", vacXin.MaLoaiVX);
            return View(vacXin);
        }

        // GET: VacXin/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vacXin = await _context.VacXins
                .Include(v => v.LoaiVacXin)
                .Include(v => v.KhoVacXin)
                    .ThenInclude(k => k.BenhVien)
                .FirstOrDefaultAsync(m => m.MaVX == id);

            if (vacXin == null)
            {
                return NotFound();
            }

            return View(vacXin);
        }

        // POST: VacXin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vacXin = await _context.VacXins.FindAsync(id);
            
            if (vacXin == null)
            {
                return NotFound();
            }

            try
            {
                _context.VacXins.Remove(vacXin);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"Đã xóa vắc xin '{vacXin.TenVX}' thành công.";
                _logger.LogInformation("Deleted VacXin: {MaVX}, TenVX: {TenVX}", vacXin.MaVX, vacXin.TenVX);
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting VacXin");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa vắc xin. Vui lòng thử lại.";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool VacXinExists(int id)
        {
            return _context.VacXins.Any(e => e.MaVX == id);
        }
    }
}

