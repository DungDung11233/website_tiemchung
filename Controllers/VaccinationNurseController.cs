using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Controllers
{
    [Authorize(Roles = "Nhân Viên Y Tế")]
    public class VaccinationNurseController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<VaccinationNurseController> _logger;

        public VaccinationNurseController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<VaccinationNurseController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: VaccinationNurse
        public async Task<IActionResult> Index(string status = "Đã thanh toán")
        {
            var appointments = await _context.PhieuTiems
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.DangKyLichTiem)
                        .ThenInclude(d => d.HoSoSucKhoe)
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.DangKyLichTiem)
                        .ThenInclude(d => d.LoaiVacXin)
                .Include(p => p.VacXin)
                    .ThenInclude(v => v.LoaiVacXin)
                .Include(p => p.PhongKham)
                .Include(p => p.KetQuaTiem)
                .Where(p => p.TrangThaiThanhToan == status)
                .OrderBy(p => p.NgayTiem)
                .ThenBy(p => p.SoThuTuTiem)
                .ToListAsync();


            ViewBag.Status = status;
            ViewBag.Statuses = new List<string> { "Đã thanh toán", "Đã tiêm" };

            return View(appointments);
        }

        // GET: VaccinationNurse/Administer/5
        public async Task<IActionResult> Administer(int id)
        {
            var phieuTiem = await _context.PhieuTiems
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.DangKyLichTiem)
                        .ThenInclude(d => d.HoSoSucKhoe)
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.DangKyLichTiem)
                        .ThenInclude(d => d.LoaiVacXin)
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.BacSi)
                .Include(p => p.VacXin)
                    .ThenInclude(v => v.LoaiVacXin)
                .Include(p => p.PhongKham)
                .Include(p => p.KetQuaTiem)
                .FirstOrDefaultAsync(p => p.MaPhieuTiem == id);

            if (phieuTiem == null)
            {
                TempData["Error"] = "Không tìm thấy phiếu tiêm.";
                return RedirectToAction("Index");
            }

            if (phieuTiem.TrangThaiThanhToan != "Đã thanh toán")
            {
                TempData["Error"] = "Phiếu tiêm chưa được thanh toán!";
                return RedirectToAction("Index");
            }

            if (phieuTiem.KetQuaTiem != null)
            {
                TempData["Error"] = "Phiếu tiêm này đã được thực hiện.";
                return RedirectToAction("Details", new { id });
            }

            // Tính tổng số lượng vắc xin trong kho theo loại vắc xin
            int tongSoLuong = 0;
            if (phieuTiem.KhamLamSang?.DangKyLichTiem?.MaLoaiVX != null)
            {
                tongSoLuong = await _context.VacXins
                    .Where(v => v.MaLoaiVX == phieuTiem.KhamLamSang.DangKyLichTiem.MaLoaiVX)
                    .SumAsync(v => v.SoLuong);
            }
            ViewBag.TongSoLuongVacXin = tongSoLuong;

            return View(phieuTiem);
        }

        // POST: VaccinationNurse/Administer/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Administer(int id, KetQuaTiem model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin người dùng.";
                return RedirectToAction("Index");
            }

            // Get or create nurse info
            NhanVienYTe? nhanVien = null;

            // If user has MaNV, get existing NhanVienYTe
            if (user.MaNV.HasValue)
            {
                nhanVien = await _context.NhanVienYTes
                    .FirstOrDefaultAsync(nv => nv.MaNV == user.MaNV.Value);
            }

            // If no NhanVienYTe exists, create a new one automatically
            if (nhanVien == null)
            {
                // Get user's NguoiDung info
                var nguoiDung = user.MaND.HasValue 
                    ? await _context.NguoiDungs.FindAsync(user.MaND.Value)
                    : null;

                // Get first BenhVien as default
                var benhVien = await _context.BenhViens.FirstOrDefaultAsync();
                if (benhVien == null)
                {
                    TempData["Error"] = "Chưa có bệnh viện nào trong hệ thống. Vui lòng liên hệ quản trị viên.";
                    return RedirectToAction("Index");
                }

                // Create new NhanVienYTe record
                nhanVien = new NhanVienYTe
                {
                    TenNV = nguoiDung?.HoTen ?? user.UserName,
                    ChucVu = "Nhân viên y tế",
                    MaBV = benhVien.MaBV
                };

                _context.NhanVienYTes.Add(nhanVien);
                await _context.SaveChangesAsync();

                // Link ApplicationUser to NhanVienYTe
                user.MaNV = nhanVien.MaNV;
                await _userManager.UpdateAsync(user);

                _logger.LogInformation("Đã tự động tạo và liên kết NhanVienYTe cho user {UserName} với MaNV {MaNV}", 
                    user.UserName, nhanVien.MaNV);
            }

            var phieuTiem = await _context.PhieuTiems
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.DangKyLichTiem)
                        .ThenInclude(d => d.HoSoSucKhoe)
                .Include(p => p.VacXin)
                .FirstOrDefaultAsync(p => p.MaPhieuTiem == id);

            if (phieuTiem == null)
            {
                TempData["Error"] = "Không tìm thấy phiếu tiêm.";
                return RedirectToAction("Index");
            }

            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                // 1. Tạo kết quả tiêm
                var ketQuaTiem = new KetQuaTiem
                {
                    MaPhieuTiem = id,
                    MaNV = nhanVien.MaNV,
                    NgayTiem = DateTime.Now,
                    ViTriTiem = model.ViTriTiem,
                    MuiThu = phieuTiem.MuiTiem ?? 1,
                    PhanUng = model.PhanUng,
                    NgayHenTiemTiep = model.NgayHenTiemTiep,
                    TrangThai = string.IsNullOrEmpty(model.PhanUng) ? "Đã tiêm" : "Có phản ứng",
                    GhiChu = model.GhiChu
                };
                _context.KetQuaTiems.Add(ketQuaTiem);
                await _context.SaveChangesAsync();

                // 2. Giảm số lượng vắc xin trong kho
                if (phieuTiem.VacXin != null)
                {
                    if (phieuTiem.VacXin.SoLuong > 0)
                    {
                        phieuTiem.VacXin.SoLuong--; // Trừ 1 vắc xin cho mỗi lần tiêm
                        await _context.SaveChangesAsync();
                        _logger.LogInformation("Đã trừ 1 vắc xin. Số lượng còn lại: {SoLuong} cho MaVacXin: {MaVacXin}", 
                            phieuTiem.VacXin.SoLuong, phieuTiem.VacXin.MaVX);
                    }
                    else
                    {
                        _logger.LogWarning("Không thể trừ số lượng vắc xin vì SoLuong = 0 cho MaVacXin: {MaVacXin}", 
                            phieuTiem.VacXin.MaVX);
                    }
                }
                else
                {
                    _logger.LogWarning("Không tìm thấy VacXin để trừ số lượng cho MaPhieuTiem: {MaPhieuTiem}", id);
                }

                // 3. Cập nhật trạng thái
                phieuTiem.TrangThaiThanhToan = "Đã tiêm";
                if (phieuTiem.KhamLamSang?.DangKyLichTiem != null)
                {
                    phieuTiem.KhamLamSang.DangKyLichTiem.TrangThai = "Đã tiêm";
                }
                await _context.SaveChangesAsync();

                // 4. Thông báo hoàn thành
                if (phieuTiem.KhamLamSang?.DangKyLichTiem?.HoSoSucKhoe != null)
                {
                    var thongBao = new ThongBao
                    {
                        MaND = phieuTiem.KhamLamSang.DangKyLichTiem.HoSoSucKhoe.MaND,
                        MaKQ = ketQuaTiem.MaKQTiem,
                        TieuDe = "Hoàn thành tiêm chủng",
                        NoiDung = $"Bạn đã được tiêm chủng thành công!\n" +
                                  $"- Vị trí tiêm: {model.ViTriTiem}\n" +
                                  $"- Mũi thứ: {ketQuaTiem.MuiThu}\n" +
                                  (model.NgayHenTiemTiep.HasValue
                                      ? $"- Ngày hẹn tiêm tiếp: {model.NgayHenTiemTiep:dd/MM/yyyy}"
                                      : ""),
                        NgayTao = DateTime.Now,
                        NgayGui = DateTime.Now,
                        DaDoc = false
                    };
                    _context.ThongBaos.Add(thongBao);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                TempData["Success"] = $"Đã hoàn thành tiêm chủng thành công cho bệnh nhân {phieuTiem.KhamLamSang?.DangKyLichTiem?.HoSoSucKhoe?.HoTen ?? "N/A"}!";
                return RedirectToAction("Index", new { status = "Đã tiêm" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error administering vaccination");
                TempData["Error"] = "Có lỗi xảy ra khi tiêm chủng. Vui lòng thử lại.";
                return View(phieuTiem);
            }
        }

        // GET: VaccinationNurse/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var phieuTiem = await _context.PhieuTiems
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.DangKyLichTiem)
                        .ThenInclude(d => d.HoSoSucKhoe)
                            .ThenInclude(h => h.NguoiDung)
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.DangKyLichTiem)
                        .ThenInclude(d => d.LoaiVacXin)
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.BacSi)
                        .ThenInclude(b => b.ChuyenKhoa)
                .Include(p => p.KhamLamSang)
                    .ThenInclude(k => k.PhongKham)
                .Include(p => p.VacXin)
                    .ThenInclude(v => v.LoaiVacXin)
                .Include(p => p.PhongKham)
                .Include(p => p.KetQuaTiem)
                    .ThenInclude(kq => kq.NhanVienYTe)
                .Include(p => p.ThanhToan)
                    .ThenInclude(tt => tt.PhuongThucThanhToan)
                .FirstOrDefaultAsync(p => p.MaPhieuTiem == id);

            if (phieuTiem == null)
            {
                TempData["Error"] = "Không tìm thấy phiếu tiêm.";
                return RedirectToAction("Index");
            }

            return View(phieuTiem);
        }
    }
}

