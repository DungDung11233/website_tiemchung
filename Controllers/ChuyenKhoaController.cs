using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Quản Trị Viên")]
    public class ChuyenKhoaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChuyenKhoaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ChuyenKhoa
        public async Task<IActionResult> Index()
        {
            var chuyenKhoas = await _context.ChuyenKhoas
                .Include(c => c.BenhVien)
                .OrderBy(c => c.TenCK)
                .ToListAsync();

            return View(chuyenKhoas);
        }

        // GET: ChuyenKhoa/Create
        public async Task<IActionResult> Create()
        {
            ViewData["MaBV"] = new SelectList(await _context.BenhViens.ToListAsync(), "MaBV", "TenBV");
            return View();
        }

        // POST: ChuyenKhoa/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenCK,MoTa,MaBV")] ChuyenKhoa chuyenKhoa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chuyenKhoa);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm chuyên khoa thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaBV"] = new SelectList(await _context.BenhViens.ToListAsync(), "MaBV", "TenBV", chuyenKhoa.MaBV);
            return View(chuyenKhoa);
        }

        // GET: ChuyenKhoa/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(id);
            if (chuyenKhoa == null)
            {
                return NotFound();
            }
            ViewData["MaBV"] = new SelectList(await _context.BenhViens.ToListAsync(), "MaBV", "TenBV", chuyenKhoa.MaBV);
            return View(chuyenKhoa);
        }

        // POST: ChuyenKhoa/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaCK,TenCK,MoTa,MaBV")] ChuyenKhoa chuyenKhoa)
        {
            if (id != chuyenKhoa.MaCK)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chuyenKhoa);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật chuyên khoa thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChuyenKhoaExists(chuyenKhoa.MaCK))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["MaBV"] = new SelectList(await _context.BenhViens.ToListAsync(), "MaBV", "TenBV", chuyenKhoa.MaBV);
            return View(chuyenKhoa);
        }

        // GET: ChuyenKhoa/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chuyenKhoa = await _context.ChuyenKhoas
                .Include(c => c.BenhVien)
                .FirstOrDefaultAsync(m => m.MaCK == id);
            if (chuyenKhoa == null)
            {
                return NotFound();
            }

            return View(chuyenKhoa);
        }

        // POST: ChuyenKhoa/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chuyenKhoa = await _context.ChuyenKhoas.FindAsync(id);
            if (chuyenKhoa != null)
            {
                _context.ChuyenKhoas.Remove(chuyenKhoa);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa chuyên khoa thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ChuyenKhoaExists(int id)
        {
            return _context.ChuyenKhoas.Any(e => e.MaCK == id);
        }
    }
}

