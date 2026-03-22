using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Quản Trị Viên")]
    public class BenhVienController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BenhVienController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BenhVien
        public async Task<IActionResult> Index()
        {
            var benhViens = await _context.BenhViens
                .OrderBy(b => b.TenBV)
                .ToListAsync();

            return View(benhViens);
        }

        // GET: BenhVien/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BenhVien/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenBV,DiaChi,SDT")] BenhVien benhVien)
        {
            if (ModelState.IsValid)
            {
                _context.Add(benhVien);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm bệnh viện thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(benhVien);
        }

        // GET: BenhVien/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var benhVien = await _context.BenhViens.FindAsync(id);
            if (benhVien == null)
            {
                return NotFound();
            }
            return View(benhVien);
        }

        // POST: BenhVien/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaBV,TenBV,DiaChi,SDT")] BenhVien benhVien)
        {
            if (id != benhVien.MaBV)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(benhVien);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật bệnh viện thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BenhVienExists(benhVien.MaBV))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(benhVien);
        }

        // GET: BenhVien/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var benhVien = await _context.BenhViens
                .FirstOrDefaultAsync(m => m.MaBV == id);
            if (benhVien == null)
            {
                return NotFound();
            }

            return View(benhVien);
        }

        // POST: BenhVien/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var benhVien = await _context.BenhViens.FindAsync(id);
            if (benhVien != null)
            {
                _context.BenhViens.Remove(benhVien);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa bệnh viện thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BenhVienExists(int id)
        {
            return _context.BenhViens.Any(e => e.MaBV == id);
        }
    }
}

