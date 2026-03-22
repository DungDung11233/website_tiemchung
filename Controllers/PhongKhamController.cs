using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Quản Trị Viên")]
    public class PhongKhamController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PhongKhamController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PhongKham
        public async Task<IActionResult> Index()
        {
            var phongKhams = await _context.PhongKhams
                .Include(pk => pk.ChuyenKhoa)
                .OrderBy(pk => pk.ChuyenKhoa != null ? pk.ChuyenKhoa.TenCK : "")
                .ThenBy(pk => pk.TenPK)
                .ToListAsync();

            return View(phongKhams);
        }

        // GET: PhongKham/Create
        public async Task<IActionResult> Create()
        {
            ViewData["MaCK"] = new SelectList(await _context.ChuyenKhoas.OrderBy(ck => ck.TenCK).ToListAsync(), "MaCK", "TenCK");
            return View();
        }

        // POST: PhongKham/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenPK,MaCK")] PhongKham phongKham)
        {
            if (ModelState.IsValid)
            {
                _context.Add(phongKham);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm phòng khám thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaCK"] = new SelectList(await _context.ChuyenKhoas.OrderBy(ck => ck.TenCK).ToListAsync(), "MaCK", "TenCK", phongKham.MaCK);
            return View(phongKham);
        }

        // GET: PhongKham/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phongKham = await _context.PhongKhams.FindAsync(id);
            if (phongKham == null)
            {
                return NotFound();
            }
            ViewData["MaCK"] = new SelectList(await _context.ChuyenKhoas.OrderBy(ck => ck.TenCK).ToListAsync(), "MaCK", "TenCK", phongKham.MaCK);
            return View(phongKham);
        }

        // POST: PhongKham/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaPK,TenPK,MaCK")] PhongKham phongKham)
        {
            if (id != phongKham.MaPK)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(phongKham);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật phòng khám thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PhongKhamExists(phongKham.MaPK))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["MaCK"] = new SelectList(await _context.ChuyenKhoas.OrderBy(ck => ck.TenCK).ToListAsync(), "MaCK", "TenCK", phongKham.MaCK);
            return View(phongKham);
        }

        // GET: PhongKham/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phongKham = await _context.PhongKhams
                .Include(pk => pk.ChuyenKhoa)
                .FirstOrDefaultAsync(m => m.MaPK == id);
            if (phongKham == null)
            {
                return NotFound();
            }

            return View(phongKham);
        }

        // POST: PhongKham/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var phongKham = await _context.PhongKhams.FindAsync(id);
            if (phongKham != null)
            {
                // Kiểm tra xem phòng khám có đang được sử dụng không
                var hasPhieuKham = await _context.PhieuKhamBenhs.AnyAsync(pkb => pkb.MaPK == id);
                if (hasPhieuKham)
                {
                    TempData["ErrorMessage"] = "Không thể xóa phòng khám này vì đang có phiếu khám bệnh sử dụng!";
                    return RedirectToAction(nameof(Index));
                }

                _context.PhongKhams.Remove(phongKham);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa phòng khám thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool PhongKhamExists(int id)
        {
            return _context.PhongKhams.Any(e => e.MaPK == id);
        }
    }
}

