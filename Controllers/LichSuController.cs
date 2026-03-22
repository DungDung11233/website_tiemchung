using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Models.ViewModels;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Bệnh Nhân,Quản Trị Viên")]
    public class LichSuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public LichSuController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: LichSu
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            // Check if user is Admin
            var isAdmin = await _userManager.IsInRoleAsync(user, "Quản Trị Viên");

            IQueryable<LichSu> query = _context.LichSus
                .Include(ls => ls.PhieuKhamBenh)
                    .ThenInclude(pk => pk.DangKyLichKhamBenh)
                        .ThenInclude(dk => dk.BenhVien)
                .Include(ls => ls.PhieuKhamBenh)
                    .ThenInclude(pk => pk.DangKyLichKhamBenh)
                        .ThenInclude(dk => dk.ChuyenKhoa)
                .Include(ls => ls.KetQuaKham)
                    .ThenInclude(kq => kq.BacSi)
                .OrderByDescending(ls => ls.NgayKham);

            // If not admin, only show their own records
            if (!isAdmin)
            {
                query = query.Where(ls => ls.MaND == user.MaND.Value);
            }

            var lichSus = await query.ToListAsync();

            // Lấy lịch sử tiêm chủng
            IQueryable<DangKyLichTiem> tiemChungQuery = _context.DangKyLichTiems
                .Include(d => d.HoSoSucKhoe)
                .Include(d => d.LoaiVacXin)
                .Include(d => d.KhamLamSang)
                    .ThenInclude(k => k.PhieuTiems)
                        .ThenInclude(p => p.KetQuaTiem)
                .Where(d => d.TrangThai == "Đã tiêm");

            if (!isAdmin)
            {
                // Lấy tất cả hồ sơ sức khỏe của user
                var hoSoIds = await _context.HoSoSucKhoes
                    .Where(h => h.MaND == user.MaND.Value)
                    .Select(h => h.MaHS)
                    .ToListAsync();

                tiemChungQuery = tiemChungQuery.Where(d => hoSoIds.Contains(d.MaHS));
            }

            var lichSuTiemChung = await tiemChungQuery
                .OrderByDescending(d => d.NgayTiem)
                .ToListAsync();

            var viewModel = new LichSuViewModel
            {
                LichSuKhamBenh = lichSus,
                LichSuTiemChung = lichSuTiemChung
            };

            return View(viewModel);
        }

        // GET: LichSu/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.MaND.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, "Quản Trị Viên");

            var lichSu = await _context.LichSus
                .Include(ls => ls.PhieuKhamBenh)
                    .ThenInclude(pk => pk.DangKyLichKhamBenh)
                        .ThenInclude(dk => dk.BenhVien)
                .Include(ls => ls.PhieuKhamBenh)
                    .ThenInclude(pk => pk.DangKyLichKhamBenh)
                        .ThenInclude(dk => dk.ChuyenKhoa)
                .Include(ls => ls.KetQuaKham)
                    .ThenInclude(kq => kq.BacSi)
                .Include(ls => ls.KetQuaKham)
                    .ThenInclude(kq => kq.ToaThuocs)
                        .ThenInclude(tt => tt.DonThuocs)
                            .ThenInclude(dt => dt.CT_DonThuocs)
                                .ThenInclude(ct => ct.Thuoc)
                .FirstOrDefaultAsync(ls => ls.MaLS == id);

            if (lichSu == null)
            {
                return NotFound();
            }

            // Check permission
            if (!isAdmin && lichSu.MaND != user.MaND.Value)
            {
                return Forbid();
            }

            return View(lichSu);
        }
    }
}

