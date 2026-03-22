using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Bác Sĩ")]
    public class BacSiProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BacSiProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: BacSiProfile
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // If user doesn't have MaBS, create a new BacSi record
            if (!user.MaBS.HasValue)
            {
                // Get user's NguoiDung info
                var nguoiDung = user.MaND.HasValue 
                    ? await _context.NguoiDungs.FindAsync(user.MaND.Value)
                    : null;

                // Get first ChuyenKhoa as default
                var chuyenKhoa = await _context.ChuyenKhoas.FirstOrDefaultAsync();
                if (chuyenKhoa == null)
                {
                    TempData["ErrorMessage"] = "Chưa có chuyên khoa nào trong hệ thống. Vui lòng liên hệ quản trị viên.";
                    return RedirectToAction("Index", "Home");
                }

                // Create new BacSi record
                var bacSi = new BacSi
                {
                    TenBS = nguoiDung?.HoTen ?? user.UserName,
                    Email = user.Email,
                    SDT = nguoiDung?.SDT,
                    MaCK = chuyenKhoa.MaCK
                };

                _context.BacSis.Add(bacSi);
                await _context.SaveChangesAsync();

                // Link ApplicationUser to BacSi
                user.MaBS = bacSi.MaBS;
                await _userManager.UpdateAsync(user);

                TempData["SuccessMessage"] = "Thông tin bác sĩ đã được tạo. Vui lòng cập nhật thông tin chi tiết.";
                return RedirectToAction("Edit");
            }

            var existingBacSi = await _context.BacSis
                .Include(b => b.ChuyenKhoa)
                .FirstOrDefaultAsync(b => b.MaBS == user.MaBS.Value);

            if (existingBacSi == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin bác sĩ.";
                return RedirectToAction("Index", "Home");
            }

            return View(existingBacSi);
        }

        // GET: BacSiProfile/Edit
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            BacSi? bacSi = null;

            // If user has MaBS, get existing BacSi
            if (user.MaBS.HasValue)
            {
                bacSi = await _context.BacSis
                    .Include(b => b.ChuyenKhoa)
                    .FirstOrDefaultAsync(b => b.MaBS == user.MaBS.Value);
            }

            // If no BacSi exists, create a new one
            if (bacSi == null)
            {
                // Get user's NguoiDung info
                var nguoiDung = user.MaND.HasValue 
                    ? await _context.NguoiDungs.FindAsync(user.MaND.Value)
                    : null;

                // Get first ChuyenKhoa as default
                var chuyenKhoa = await _context.ChuyenKhoas.FirstOrDefaultAsync();
                if (chuyenKhoa == null)
                {
                    TempData["ErrorMessage"] = "Chưa có chuyên khoa nào trong hệ thống. Vui lòng liên hệ quản trị viên.";
                    return RedirectToAction("Index", "Home");
                }

                // Create new BacSi record
                bacSi = new BacSi
                {
                    TenBS = nguoiDung?.HoTen ?? user.UserName,
                    Email = user.Email,
                    SDT = nguoiDung?.SDT,
                    MaCK = chuyenKhoa.MaCK
                };

                _context.BacSis.Add(bacSi);
                await _context.SaveChangesAsync();

                // Link ApplicationUser to BacSi
                user.MaBS = bacSi.MaBS;
                await _userManager.UpdateAsync(user);
            }

            ViewData["MaCK"] = new SelectList(await _context.ChuyenKhoas.ToListAsync(), "MaCK", "TenCK", bacSi.MaCK);
            return View(bacSi);
        }

        // POST: BacSiProfile/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("MaBS,TenBS,SDT,Email,KinhNghiemLamViec,MaCK")] BacSi bacSi)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // If user doesn't have MaBS or MaBS doesn't match, create new or update link
            if (!user.MaBS.HasValue || user.MaBS.Value != bacSi.MaBS)
            {
                // If this is a new record (MaBS = 0), create it
                if (bacSi.MaBS == 0)
                {
                    _context.BacSis.Add(bacSi);
                    await _context.SaveChangesAsync();
                    user.MaBS = bacSi.MaBS;
                    await _userManager.UpdateAsync(user);
                }
                else
                {
                    TempData["ErrorMessage"] = "Bạn không có quyền chỉnh sửa thông tin này.";
                    return RedirectToAction("Index", "Home");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bacSi);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BacSiExists(bacSi.MaBS))
                    {
                        TempData["ErrorMessage"] = "Không tìm thấy thông tin bác sĩ.";
                        return RedirectToAction("Index", "Home");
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

        private bool BacSiExists(int id)
        {
            return _context.BacSis.Any(e => e.MaBS == id);
        }
    }
}

