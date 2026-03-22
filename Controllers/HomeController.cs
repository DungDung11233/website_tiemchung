using System.Diagnostics;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Models.ViewModels;
using DoAnChuyenNganh.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index(int? chuyenKhoaId, string? searchKeyword)
        {
            var viewModel = new HomeViewModel
            {
                // Lấy danh sách vắc xin với thông tin loại vắc xin
                VacXins = await _context.VacXins
                    .Include(v => v.LoaiVacXin)
                    .OrderBy(v => v.TenVX)
                    .ToListAsync(),
                
                // Lấy danh sách loại vắc xin
                LoaiVacXins = await _context.LoaiVacXins
                    .OrderBy(l => l.TenLoaiVX)
                    .ToListAsync(),
                
                // Lấy danh sách chuyên khoa
                ChuyenKhoas = await _context.ChuyenKhoas
                    .OrderBy(c => c.TenCK)
                    .ToListAsync(),
                
                SelectedChuyenKhoaId = chuyenKhoaId,
                SearchKeyword = searchKeyword
            };

            // Tìm kiếm bác sĩ theo chuyên khoa và từ khóa
            IQueryable<BacSi> bacSiQuery = _context.BacSis
                .Include(b => b.ChuyenKhoa)
                .AsQueryable();

            if (chuyenKhoaId.HasValue && chuyenKhoaId.Value > 0)
            {
                bacSiQuery = bacSiQuery.Where(b => b.MaCK == chuyenKhoaId.Value);
            }

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                bacSiQuery = bacSiQuery.Where(b => 
                    (b.TenBS != null && b.TenBS.Contains(searchKeyword)) ||
                    (b.KinhNghiemLamViec != null && b.KinhNghiemLamViec.Contains(searchKeyword)) ||
                    (b.ChuyenKhoa != null && b.ChuyenKhoa.TenCK != null && b.ChuyenKhoa.TenCK.Contains(searchKeyword))
                );
            }

            viewModel.BacSis = await bacSiQuery
                .OrderBy(b => b.TenBS)
                .ToListAsync();

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Authorize(Roles = "Quản Trị Viên")]
        public IActionResult Branches()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
