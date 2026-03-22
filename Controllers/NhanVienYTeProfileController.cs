using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Nhân viên y tế")]
    public class NhanVienYTeProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NhanVienYTeProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: NhanVienYTeProfile
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // If user doesn't have MaNV, create a new NhanVienYTe record
            if (!user.MaNV.HasValue)
            {
                // Get user's NguoiDung info
                var nguoiDung = user.MaND.HasValue 
                    ? await _context.NguoiDungs.FindAsync(user.MaND.Value)
                    : null;

                // Get first BenhVien as default
                var benhVien = await _context.BenhViens.FirstOrDefaultAsync();
                if (benhVien == null)
                {
                    TempData["ErrorMessage"] = "Chưa có bệnh viện nào trong hệ thống. Vui lòng liên hệ quản trị viên.";
                    return RedirectToAction("Index", "Home");
                }

                // Create new NhanVienYTe record
                var nhanVienYTe = new NhanVienYTe
                {
                    TenNV = nguoiDung?.HoTen ?? user.UserName,
                    ChucVu = "Nhân viên y tế",
                    MaBV = benhVien.MaBV
                };

                _context.NhanVienYTes.Add(nhanVienYTe);
                await _context.SaveChangesAsync();

                // Link ApplicationUser to NhanVienYTe
                user.MaNV = nhanVienYTe.MaNV;
                await _userManager.UpdateAsync(user);

                TempData["SuccessMessage"] = "Thông tin nhân viên y tế đã được tạo. Vui lòng cập nhật thông tin chi tiết.";
                return RedirectToAction("Edit");
            }

            var existingNhanVienYTe = await _context.NhanVienYTes
                .Include(n => n.BenhVien)
                .FirstOrDefaultAsync(n => n.MaNV == user.MaNV.Value);

            if (existingNhanVienYTe == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin nhân viên y tế.";
                return RedirectToAction("Index", "Home");
            }

            return View(existingNhanVienYTe);
        }

        // GET: NhanVienYTeProfile/Edit
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            NhanVienYTe? nhanVienYTe = null;

            // If user has MaNV, get existing NhanVienYTe
            if (user.MaNV.HasValue)
            {
                nhanVienYTe = await _context.NhanVienYTes
                    .Include(n => n.BenhVien)
                    .FirstOrDefaultAsync(n => n.MaNV == user.MaNV.Value);
            }

            // If no NhanVienYTe exists, create a new one
            if (nhanVienYTe == null)
            {
                // Get user's NguoiDung info
                var nguoiDung = user.MaND.HasValue 
                    ? await _context.NguoiDungs.FindAsync(user.MaND.Value)
                    : null;

                // Get first BenhVien as default
                var benhVien = await _context.BenhViens.FirstOrDefaultAsync();
                if (benhVien == null)
                {
                    TempData["ErrorMessage"] = "Chưa có bệnh viện nào trong hệ thống. Vui lòng liên hệ quản trị viên.";
                    return RedirectToAction("Index", "Home");
                }

                // Create new NhanVienYTe record
                nhanVienYTe = new NhanVienYTe
                {
                    TenNV = nguoiDung?.HoTen ?? user.UserName,
                    ChucVu = "Nhân viên y tế",
                    MaBV = benhVien.MaBV
                };

                _context.NhanVienYTes.Add(nhanVienYTe);
                await _context.SaveChangesAsync();

                // Link ApplicationUser to NhanVienYTe
                user.MaNV = nhanVienYTe.MaNV;
                await _userManager.UpdateAsync(user);
            }

            ViewBag.BenhViens = new SelectList(await _context.BenhViens.OrderBy(b => b.TenBV).ToListAsync(), "MaBV", "TenBV", nhanVienYTe.MaBV);
            return View(nhanVienYTe);
        }

        // POST: NhanVienYTeProfile/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("MaNV,TenNV,ChucVu,MaBV")] NhanVienYTe nhanVienYTe)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // If user doesn't have MaNV or MaNV doesn't match, create new or update link
            if (!user.MaNV.HasValue || user.MaNV.Value != nhanVienYTe.MaNV)
            {
                // If this is a new record (MaNV = 0), create it
                if (nhanVienYTe.MaNV == 0)
                {
                    _context.NhanVienYTes.Add(nhanVienYTe);
                    await _context.SaveChangesAsync();
                    user.MaNV = nhanVienYTe.MaNV;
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
                    _context.Update(nhanVienYTe);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NhanVienYTeExists(nhanVienYTe.MaNV))
                    {
                        TempData["ErrorMessage"] = "Không tìm thấy thông tin nhân viên y tế.";
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewBag.BenhViens = new SelectList(await _context.BenhViens.OrderBy(b => b.TenBV).ToListAsync(), "MaBV", "TenBV", nhanVienYTe.MaBV);
            return View(nhanVienYTe);
        }

        private bool NhanVienYTeExists(int id)
        {
            return _context.NhanVienYTes.Any(e => e.MaNV == id);
        }
    }
}

