using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Models.ViewModels;
using Microsoft.Extensions.Logging;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Bệnh Nhân,Quản Trị Viên")]
    public class HoSoSucKhoeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HoSoSucKhoeController> _logger;

        public HoSoSucKhoeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, ILogger<HoSoSucKhoeController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: HoSoSucKhoe
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Check if user is Admin
            var isAdmin = await _userManager.IsInRoleAsync(user, "Quản Trị Viên");

            IQueryable<HoSoSucKhoe> query = _context.HoSoSucKhoes.Include(h => h.NguoiDung);

            // If not admin, only show their own records
            if (!isAdmin)
            {
                if (!user.MaND.HasValue)
                {
                    return RedirectToAction("Profile", "Account");
                }
                query = query.Where(h => h.MaND == user.MaND.Value);
            }

            var hoSoSucKhoes = await query
                .OrderByDescending(h => h.MaHS)
                .ToListAsync();

            var viewModels = hoSoSucKhoes.Select(h => new HoSoSucKhoeViewModel
            {
                MaHS = h.MaHS,
                HoTen = h.HoTen,
                NgaySinh = h.NgaySinh,
                GioiTinh = h.GioiTinh,
                SDT = h.SDT,
                DiaChi = h.DiaChi,
                SoCCCD = h.SoCCCD,
                MoiQuanHe = h.MoiQuanHe,
                ChieuCao = h.ChieuCao,
                CanNang = h.CanNang,
                NhomMau = h.NhomMau,
                BenhNen = h.BenhNen,
                DiUng = h.DiUng,
                MaND = h.MaND
            }).ToList();

            ViewBag.IsAdmin = isAdmin;
            return View(viewModels);
        }

        // GET: HoSoSucKhoe/Create
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Profile", "Account");
            }

            var viewModel = new HoSoSucKhoeViewModel
            {
                MaND = user.MaND.Value
            };

            return View(viewModel);
        }

        // POST: HoSoSucKhoe/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HoSoSucKhoeViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Profile", "Account");
            }

            if (ModelState.IsValid)
            {
                var hoSoSucKhoe = new HoSoSucKhoe
                {
                    HoTen = viewModel.HoTen,
                    NgaySinh = viewModel.NgaySinh,
                    GioiTinh = viewModel.GioiTinh,
                    SDT = viewModel.SDT,
                    DiaChi = viewModel.DiaChi,
                    SoCCCD = viewModel.SoCCCD,
                    MoiQuanHe = viewModel.MoiQuanHe,
                    ChieuCao = viewModel.ChieuCao,
                    CanNang = viewModel.CanNang,
                    NhomMau = viewModel.NhomMau,
                    BenhNen = viewModel.BenhNen,
                    DiUng = viewModel.DiUng,
                    MaND = user.MaND.Value
                };

                _context.Add(hoSoSucKhoe);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm hồ sơ sức khỏe thành công!";
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        // GET: HoSoSucKhoe/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, "Quản Trị Viên");

            IQueryable<HoSoSucKhoe> query = _context.HoSoSucKhoes.Include(h => h.NguoiDung)
                .Where(h => h.MaHS == id);

            // If not admin, only allow editing own records
            if (!isAdmin)
            {
                if (!user.MaND.HasValue)
                {
                    return RedirectToAction("Profile", "Account");
                }
                query = query.Where(h => h.MaND == user.MaND.Value);
            }

            var hoSoSucKhoe = await query.FirstOrDefaultAsync();

            if (hoSoSucKhoe == null)
            {
                return NotFound();
            }

            var viewModel = new HoSoSucKhoeViewModel
            {
                MaHS = hoSoSucKhoe.MaHS,
                HoTen = hoSoSucKhoe.HoTen,
                NgaySinh = hoSoSucKhoe.NgaySinh,
                GioiTinh = hoSoSucKhoe.GioiTinh,
                SDT = hoSoSucKhoe.SDT,
                DiaChi = hoSoSucKhoe.DiaChi,
                SoCCCD = hoSoSucKhoe.SoCCCD,
                MoiQuanHe = hoSoSucKhoe.MoiQuanHe,
                ChieuCao = hoSoSucKhoe.ChieuCao,
                CanNang = hoSoSucKhoe.CanNang,
                NhomMau = hoSoSucKhoe.NhomMau,
                BenhNen = hoSoSucKhoe.BenhNen,
                DiUng = hoSoSucKhoe.DiUng,
                MaND = hoSoSucKhoe.MaND
            };

            return View(viewModel);
        }

        // POST: HoSoSucKhoe/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HoSoSucKhoeViewModel viewModel)
        {
            if (id != viewModel.MaHS)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, "Quản Trị Viên");

            // If not admin, only allow editing own records
            if (!isAdmin)
            {
                if (!user.MaND.HasValue || viewModel.MaND != user.MaND.Value)
                {
                    TempData["ErrorMessage"] = "Bạn không có quyền chỉnh sửa hồ sơ này.";
                    return RedirectToAction("Index");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    IQueryable<HoSoSucKhoe> query = _context.HoSoSucKhoes.Where(h => h.MaHS == id);

                    // If not admin, only allow editing own records
                    if (!isAdmin)
                    {
                        if (!user.MaND.HasValue)
                        {
                            return RedirectToAction("Profile", "Account");
                        }
                        query = query.Where(h => h.MaND == user.MaND.Value);
                    }

                    var hoSoSucKhoe = await query.FirstOrDefaultAsync();

                    if (hoSoSucKhoe == null)
                    {
                        return NotFound();
                    }

                    hoSoSucKhoe.HoTen = viewModel.HoTen;
                    hoSoSucKhoe.NgaySinh = viewModel.NgaySinh;
                    hoSoSucKhoe.GioiTinh = viewModel.GioiTinh;
                    hoSoSucKhoe.SDT = viewModel.SDT;
                    hoSoSucKhoe.DiaChi = viewModel.DiaChi;
                    hoSoSucKhoe.SoCCCD = viewModel.SoCCCD;
                    hoSoSucKhoe.MoiQuanHe = viewModel.MoiQuanHe;
                    hoSoSucKhoe.ChieuCao = viewModel.ChieuCao;
                    hoSoSucKhoe.CanNang = viewModel.CanNang;
                    hoSoSucKhoe.NhomMau = viewModel.NhomMau;
                    hoSoSucKhoe.BenhNen = viewModel.BenhNen;
                    hoSoSucKhoe.DiUng = viewModel.DiUng;
                    // Allow admin to change MaND
                    if (isAdmin && viewModel.MaND.HasValue)
                    {
                        hoSoSucKhoe.MaND = viewModel.MaND.Value;
                    }

                    _context.Update(hoSoSucKhoe);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật hồ sơ sức khỏe thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HoSoSucKhoeExists(viewModel.MaHS))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(viewModel);
        }

        // GET: HoSoSucKhoe/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, "Quản Trị Viên");

            IQueryable<HoSoSucKhoe> query = _context.HoSoSucKhoes.Include(h => h.NguoiDung)
                .Where(h => h.MaHS == id);

            // If not admin, only allow deleting own records
            if (!isAdmin)
            {
                if (!user.MaND.HasValue)
                {
                    return RedirectToAction("Profile", "Account");
                }
                query = query.Where(h => h.MaND == user.MaND.Value);
            }

            var hoSoSucKhoe = await query.FirstOrDefaultAsync();

            if (hoSoSucKhoe == null)
            {
                return NotFound();
            }

            var viewModel = new HoSoSucKhoeViewModel
            {
                MaHS = hoSoSucKhoe.MaHS,
                HoTen = hoSoSucKhoe.HoTen,
                NgaySinh = hoSoSucKhoe.NgaySinh,
                GioiTinh = hoSoSucKhoe.GioiTinh,
                SDT = hoSoSucKhoe.SDT,
                DiaChi = hoSoSucKhoe.DiaChi,
                SoCCCD = hoSoSucKhoe.SoCCCD,
                MoiQuanHe = hoSoSucKhoe.MoiQuanHe,
                ChieuCao = hoSoSucKhoe.ChieuCao,
                CanNang = hoSoSucKhoe.CanNang,
                NhomMau = hoSoSucKhoe.NhomMau,
                BenhNen = hoSoSucKhoe.BenhNen,
                DiUng = hoSoSucKhoe.DiUng,
                MaND = hoSoSucKhoe.MaND
            };

            return View(viewModel);
        }

        // POST: HoSoSucKhoe/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, "Quản Trị Viên");

            IQueryable<HoSoSucKhoe> query = _context.HoSoSucKhoes.Where(h => h.MaHS == id);

            // If not admin, only allow deleting own records
            if (!isAdmin)
            {
                if (!user.MaND.HasValue)
                {
                    return RedirectToAction("Profile", "Account");
                }
                query = query.Where(h => h.MaND == user.MaND.Value);
            }

            var hoSoSucKhoe = await query.FirstOrDefaultAsync();

            if (hoSoSucKhoe != null)
            {
                try
                {
                    // Lấy tất cả các DangKyLichKhamBenh liên quan
                    var dangKyLichKhamBenhs = await _context.DangKyLichKhamBenhs
                        .Where(d => d.MaHS == id)
                        .ToListAsync();

                    // Xóa các ThanhToan liên quan đến PhieuKhamBenh
                    foreach (var dangKy in dangKyLichKhamBenhs)
                    {
                        var phieuKhamBenhs = await _context.PhieuKhamBenhs
                            .Where(p => p.MaLichKB == dangKy.MaLichKB)
                            .ToListAsync();

                        foreach (var phieuKham in phieuKhamBenhs)
                        {
                            // Xóa các ThanhToan có MaPhieuKham
                            var thanhToans = await _context.ThanhToans
                                .Where(t => t.MaPhieuKham == phieuKham.MaPhieuKham)
                                .ToListAsync();
                            _context.ThanhToans.RemoveRange(thanhToans);

                            // Xóa các KetQuaKham liên quan
                            var ketQuaKhams = await _context.KetQuaKhams
                                .Where(k => k.MaPhieuKham == phieuKham.MaPhieuKham)
                                .ToListAsync();
                            _context.KetQuaKhams.RemoveRange(ketQuaKhams);
                        }

                        // Xóa các PhieuKhamBenh
                        _context.PhieuKhamBenhs.RemoveRange(phieuKhamBenhs);
                    }

                    // Xóa các DangKyLichKhamBenh
                    _context.DangKyLichKhamBenhs.RemoveRange(dangKyLichKhamBenhs);

                    // Lấy tất cả các DangKyLichTiem liên quan
                    var dangKyLichTiems = await _context.DangKyLichTiems
                        .Where(d => d.MaHS == id)
                        .Include(d => d.KhamLamSang)
                        .ToListAsync();

                    // Xóa các ThanhToan và PhieuTiem liên quan
                    foreach (var dangKyTiem in dangKyLichTiems)
                    {
                        // Lấy KhamLamSang liên quan
                        if (dangKyTiem.KhamLamSang != null)
                        {
                            var khamLamSang = dangKyTiem.KhamLamSang;
                            
                            // Lấy các PhieuTiem liên quan đến KhamLamSang
                            var phieuTiems = await _context.PhieuTiems
                                .Where(p => p.MaKLS == khamLamSang.MaKLS)
                                .ToListAsync();

                            foreach (var phieuTiem in phieuTiems)
                            {
                                // Xóa các ThanhToan có MaPhieuTiem
                                var thanhToans = await _context.ThanhToans
                                    .Where(t => t.MaPhieuTiem == phieuTiem.MaPhieuTiem)
                                    .ToListAsync();
                                _context.ThanhToans.RemoveRange(thanhToans);

                                // Xóa các KetQuaTiem liên quan
                                var ketQuaTiems = await _context.KetQuaTiems
                                    .Where(k => k.MaPhieuTiem == phieuTiem.MaPhieuTiem)
                                    .ToListAsync();
                                _context.KetQuaTiems.RemoveRange(ketQuaTiems);
                            }

                            // Xóa các PhieuTiem
                            _context.PhieuTiems.RemoveRange(phieuTiems);

                            // Xóa KhamLamSang
                            _context.KhamLamSangs.Remove(khamLamSang);
                        }
                    }

                    // Xóa các DangKyLichTiem
                    _context.DangKyLichTiems.RemoveRange(dangKyLichTiems);

                    // Cuối cùng xóa HoSoSucKhoe
                    _context.HoSoSucKhoes.Remove(hoSoSucKhoe);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Xóa hồ sơ sức khỏe thành công!";
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi khi xóa hồ sơ sức khỏe với ID: {Id}", id);
                    TempData["ErrorMessage"] = "Không thể xóa hồ sơ sức khỏe này vì có dữ liệu liên quan. Vui lòng kiểm tra lại.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool HoSoSucKhoeExists(int id)
        {
            return _context.HoSoSucKhoes.Any(e => e.MaHS == id);
        }
    }
}

