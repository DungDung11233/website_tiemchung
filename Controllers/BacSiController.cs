using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Quản Trị Viên")]
    public class BacSiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BacSiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BacSi
        public async Task<IActionResult> Index()
        {
            var bacSis = await _context.BacSis
                .Include(b => b.ChuyenKhoa)
                .OrderBy(b => b.TenBS)
                .ToListAsync();

            return View(bacSis);
        }

        // GET: BacSi/Create
        public async Task<IActionResult> Create()
        {
            ViewData["MaCK"] = new SelectList(await _context.ChuyenKhoas.ToListAsync(), "MaCK", "TenCK");
            return View();
        }

        // POST: BacSi/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenBS,SDT,Email,KinhNghiemLamViec,MaCK")] BacSi bacSi)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bacSi);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm bác sĩ thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaCK"] = new SelectList(await _context.ChuyenKhoas.ToListAsync(), "MaCK", "TenCK", bacSi.MaCK);
            return View(bacSi);
        }

        // GET: BacSi/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bacSi = await _context.BacSis.FindAsync(id);
            if (bacSi == null)
            {
                return NotFound();
            }
            ViewData["MaCK"] = new SelectList(await _context.ChuyenKhoas.ToListAsync(), "MaCK", "TenCK", bacSi.MaCK);
            return View(bacSi);
        }

        // POST: BacSi/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaBS,TenBS,SDT,Email,KinhNghiemLamViec,MaCK")] BacSi bacSi)
        {
            if (id != bacSi.MaBS)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bacSi);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật bác sĩ thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BacSiExists(bacSi.MaBS))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["MaCK"] = new SelectList(await _context.ChuyenKhoas.ToListAsync(), "MaCK", "TenCK", bacSi.MaCK);
            return View(bacSi);
        }

        // GET: BacSi/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bacSi = await _context.BacSis
                .Include(b => b.ChuyenKhoa)
                .FirstOrDefaultAsync(m => m.MaBS == id);
            if (bacSi == null)
            {
                return NotFound();
            }

            return View(bacSi);
        }

        // POST: BacSi/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bacSi = await _context.BacSis.FindAsync(id);
            if (bacSi != null)
            {
                _context.BacSis.Remove(bacSi);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa bác sĩ thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BacSiExists(int id)
        {
            return _context.BacSis.Any(e => e.MaBS == id);
        }
    }
}

