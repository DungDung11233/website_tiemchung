using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Quản Trị Viên")]
    public class LoaiVacXinController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LoaiVacXinController> _logger;

        public LoaiVacXinController(ApplicationDbContext context, ILogger<LoaiVacXinController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: LoaiVacXin
        public async Task<IActionResult> Index()
        {
            var loaiVacXins = await _context.LoaiVacXins
                .Include(l => l.VacXins)
                .OrderBy(l => l.TenLoaiVX)
                .ToListAsync();

            return View(loaiVacXins);
        }

        // GET: LoaiVacXin/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiVacXin = await _context.LoaiVacXins
                .Include(l => l.VacXins)
                    .ThenInclude(v => v.KhoVacXin)
                        .ThenInclude(k => k.BenhVien)
                .FirstOrDefaultAsync(m => m.MaLoaiVX == id);

            if (loaiVacXin == null)
            {
                return NotFound();
            }

            return View(loaiVacXin);
        }

        // GET: LoaiVacXin/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: LoaiVacXin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenLoaiVX")] LoaiVacXin loaiVacXin)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(loaiVacXin);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Đã thêm loại vắc xin '{loaiVacXin.TenLoaiVX}' thành công.";
                    _logger.LogInformation("Created LoaiVacXin: {TenLoaiVX}", loaiVacXin.TenLoaiVX);
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating LoaiVacXin");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi thêm loại vắc xin. Vui lòng thử lại.");
                }
            }

            return View(loaiVacXin);
        }

        // GET: LoaiVacXin/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiVacXin = await _context.LoaiVacXins.FindAsync(id);
            if (loaiVacXin == null)
            {
                return NotFound();
            }

            return View(loaiVacXin);
        }

        // POST: LoaiVacXin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaLoaiVX,TenLoaiVX")] LoaiVacXin loaiVacXin)
        {
            if (id != loaiVacXin.MaLoaiVX)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loaiVacXin);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Đã cập nhật loại vắc xin '{loaiVacXin.TenLoaiVX}' thành công.";
                    _logger.LogInformation("Updated LoaiVacXin: {MaLoaiVX}, TenLoaiVX: {TenLoaiVX}", loaiVacXin.MaLoaiVX, loaiVacXin.TenLoaiVX);
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoaiVacXinExists(loaiVacXin.MaLoaiVX))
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
                    _logger.LogError(ex, "Error updating LoaiVacXin");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật loại vắc xin. Vui lòng thử lại.");
                }
            }

            return View(loaiVacXin);
        }

        // GET: LoaiVacXin/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiVacXin = await _context.LoaiVacXins
                .Include(l => l.VacXins)
                .FirstOrDefaultAsync(m => m.MaLoaiVX == id);

            if (loaiVacXin == null)
            {
                return NotFound();
            }

            return View(loaiVacXin);
        }

        // POST: LoaiVacXin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loaiVacXin = await _context.LoaiVacXins
                .Include(l => l.VacXins)
                .FirstOrDefaultAsync(l => l.MaLoaiVX == id);

            if (loaiVacXin == null)
            {
                return NotFound();
            }

            // Kiểm tra xem loại vắc xin có vắc xin nào không
            if (loaiVacXin.VacXins.Any())
            {
                TempData["ErrorMessage"] = $"Không thể xóa loại vắc xin '{loaiVacXin.TenLoaiVX}' vì còn {loaiVacXin.VacXins.Count} vắc xin thuộc loại này. Vui lòng xóa hoặc chuyển các vắc xin trước.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.LoaiVacXins.Remove(loaiVacXin);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"Đã xóa loại vắc xin '{loaiVacXin.TenLoaiVX}' thành công.";
                _logger.LogInformation("Deleted LoaiVacXin: {MaLoaiVX}, TenLoaiVX: {TenLoaiVX}", loaiVacXin.MaLoaiVX, loaiVacXin.TenLoaiVX);
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting LoaiVacXin");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa loại vắc xin. Vui lòng thử lại.";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool LoaiVacXinExists(int id)
        {
            return _context.LoaiVacXins.Any(e => e.MaLoaiVX == id);
        }

        // GET: LoaiVacXin/SeedData - Thêm dữ liệu mẫu
        [AllowAnonymous] // Cho phép truy cập không cần đăng nhập để test
        public async Task<IActionResult> SeedData(bool force = false)
        {
            try
            {
                var currentCount = await _context.LoaiVacXins.CountAsync();
                
                // Kiểm tra xem đã có đủ dữ liệu chưa
                if (currentCount >= 10 && !force)
                {
                    return Content($"Database đã có {currentCount} loại vắc xin. Không cần thêm dữ liệu mẫu. (Sử dụng ?force=true để thêm lại)");
                }

                // Định nghĩa dữ liệu mẫu
                var sampleData = new List<(string TenLoaiVX, decimal Gia)>
                {
                    ("Vắc xin COVID-19", 200000),
                    ("Vắc xin Cúm (Influenza)", 150000),
                    ("Vắc xin Viêm gan B", 180000),
                    ("Vắc xin Viêm não Nhật Bản", 250000),
                    ("Vắc xin Sởi - Quai bị - Rubella (MMR)", 220000),
                    ("Vắc xin Bạch hầu - Ho gà - Uốn ván (DPT)", 160000),
                    ("Vắc xin Phế cầu", 300000),
                    ("Vắc xin Thủy đậu", 280000),
                    ("Vắc xin Viêm gan A", 200000),
                    ("Vắc xin HPV (Ung thư cổ tử cung)", 1500000)
                };

                var addedCount = 0;
                foreach (var (tenLoaiVX, gia) in sampleData)
                {
                    // Kiểm tra xem loại vắc xin đã tồn tại chưa
                    if (!await _context.LoaiVacXins.AnyAsync(l => l.TenLoaiVX == tenLoaiVX))
                    {
                        _context.LoaiVacXins.Add(new LoaiVacXin 
                        { 
                            TenLoaiVX = tenLoaiVX, 
                            Gia = gia 
                        });
                        addedCount++;
                    }
                }

                if (addedCount > 0)
                {
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Seeded {Count} LoaiVacXin records", addedCount);
                    return Content($"Đã thêm thành công {addedCount} loại vắc xin mới vào database! Tổng cộng hiện có {await _context.LoaiVacXins.CountAsync()} loại vắc xin.");
                }
                else
                {
                    return Content($"Tất cả {sampleData.Count} loại vắc xin đã tồn tại trong database. Không có gì để thêm.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding LoaiVacXin data");
                return Content($"Lỗi khi thêm dữ liệu: {ex.Message}");
            }
        }
    }
}

