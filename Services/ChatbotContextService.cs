using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using System.Text;

namespace DoAnChuyenNganh.Services
{
    public class ChatbotContextService : IChatbotContextService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ChatbotContextService> _logger;

        public ChatbotContextService(ApplicationDbContext context, ILogger<ChatbotContextService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<string> GetContextAsync(string userMessage, string? userId = null)
        {
            var contextBuilder = new StringBuilder();
            var messageLower = userMessage.ToLower();

            try
            {
                // 1. Thông tin về Bác sĩ
                if (messageLower.Contains("bác sĩ") || messageLower.Contains("bac si") || 
                    messageLower.Contains("danh sách bác sĩ") || messageLower.Contains("bác sĩ nào"))
                {
                    var bacSis = await _context.BacSis
                        .Include(b => b.ChuyenKhoa)
                        .Take(10)
                        .ToListAsync();

                    if (bacSis.Any())
                    {
                        contextBuilder.AppendLine("📋 DANH SÁCH BÁC SĨ:");
                        foreach (var bs in bacSis)
                        {
                            contextBuilder.AppendLine($"• {bs.TenBS} - Chuyên khoa: {bs.ChuyenKhoa?.TenCK ?? "N/A"} - Số điện thoại: {bs.SDT ?? "N/A"}");
                        }
                        contextBuilder.AppendLine();
                    }
                }

                // 2. Thông tin về Chuyên khoa
                if (messageLower.Contains("chuyên khoa") || messageLower.Contains("chuyen khoa") ||
                    messageLower.Contains("khoa nào") || messageLower.Contains("các khoa"))
                {
                    var chuyenKhoas = await _context.ChuyenKhoas.Take(20).ToListAsync();
                    if (chuyenKhoas.Any())
                    {
                        contextBuilder.AppendLine("🏥 CÁC CHUYÊN KHOA:");
                        foreach (var ck in chuyenKhoas)
                        {
                            contextBuilder.AppendLine($"• {ck.TenCK}");
                        }
                        contextBuilder.AppendLine();
                    }
                }

                // 3. Thông tin về Vắc xin
                if (messageLower.Contains("vắc xin") || messageLower.Contains("vac xin") ||
                    messageLower.Contains("vaccine") || messageLower.Contains("tiêm chủng") ||
                    messageLower.Contains("loại vắc xin"))
                {
                    var loaiVacXins = await _context.LoaiVacXins.Take(15).ToListAsync();
                    if (loaiVacXins.Any())
                    {
                        contextBuilder.AppendLine("💉 CÁC LOẠI VẮC XIN:");
                        foreach (var lvx in loaiVacXins)
                        {
                            contextBuilder.AppendLine($"• {lvx.TenLoaiVX} - Giá: {lvx.Gia?.ToString("N0") ?? "N/A"} VNĐ");
                        }
                        contextBuilder.AppendLine();
                    }
                }

                // 4. Thông tin về Thuốc
                if (messageLower.Contains("thuốc") || messageLower.Contains("thuoc") ||
                    messageLower.Contains("danh sách thuốc") || messageLower.Contains("có thuốc gì"))
                {
                    var thuocs = await _context.Thuocs
                        .Include(t => t.KhoThuoc)
                        .Take(15)
                        .ToListAsync();

                    if (thuocs.Any())
                    {
                        contextBuilder.AppendLine("💊 DANH SÁCH THUỐC:");
                        foreach (var t in thuocs)
                        {
                            contextBuilder.AppendLine($"• {t.TenThuoc} - Đơn vị: {t.DonVi ?? "N/A"} - Giá: {t.Gia?.ToString("N0") ?? "N/A"} VNĐ");
                        }
                        contextBuilder.AppendLine();
                    }
                }

                // 5. Thông tin về Phòng khám
                if (messageLower.Contains("phòng khám") || messageLower.Contains("phong kham") ||
                    messageLower.Contains("phòng nào") || messageLower.Contains("các phòng"))
                {
                    var phongKhams = await _context.PhongKhams
                        .Include(p => p.ChuyenKhoa)
                        .Take(15)
                        .ToListAsync();

                    if (phongKhams.Any())
                    {
                        contextBuilder.AppendLine("🚪 CÁC PHÒNG KHÁM:");
                        foreach (var pk in phongKhams)
                        {
                            contextBuilder.AppendLine($"• {pk.TenPK} - Chuyên khoa: {pk.ChuyenKhoa?.TenCK ?? "N/A"}");
                        }
                        contextBuilder.AppendLine();
                    }
                }

                // 6. Thông tin về Bệnh viện
                if (messageLower.Contains("bệnh viện") || messageLower.Contains("benh vien") ||
                    messageLower.Contains("thông tin bệnh viện"))
                {
                    var benhViens = await _context.BenhViens.Take(5).ToListAsync();
                    if (benhViens.Any())
                    {
                        contextBuilder.AppendLine("🏥 THÔNG TIN BỆNH VIỆN:");
                        foreach (var bv in benhViens)
                        {
                            contextBuilder.AppendLine($"• {bv.TenBV} - Địa chỉ: {bv.DiaChi ?? "N/A"} - SĐT: {bv.SDT ?? "N/A"}");
                        }
                        contextBuilder.AppendLine();
                    }
                }

                // 7. Phương thức thanh toán
                if (messageLower.Contains("thanh toán") || messageLower.Contains("thanh toan") ||
                    messageLower.Contains("phương thức") || messageLower.Contains("cách thanh toán"))
                {
                    var pttts = await _context.PhuongThucThanhToans.ToListAsync();
                    if (pttts.Any())
                    {
                        contextBuilder.AppendLine("💳 PHƯƠNG THỨC THANH TOÁN:");
                        foreach (var pttt in pttts)
                        {
                            contextBuilder.AppendLine($"• {pttt.TenPTTT}");
                            if (!string.IsNullOrEmpty(pttt.CODDescription))
                            {
                                contextBuilder.AppendLine($"  - {pttt.CODDescription}");
                            }
                        }
                        contextBuilder.AppendLine();
                    }
                }

                // 8. Thông tin lịch khám của user (nếu có userId)
                if (!string.IsNullOrEmpty(userId) && 
                    (messageLower.Contains("lịch khám") || messageLower.Contains("lich kham") ||
                     messageLower.Contains("lịch của tôi") || messageLower.Contains("đã đặt")))
                {
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
                    if (user != null && user.MaND.HasValue)
                    {
                        var hoSo = await _context.HoSoSucKhoes
                            .FirstOrDefaultAsync(h => h.MaND == user.MaND.Value);

                        if (hoSo != null)
                        {
                            var lichKhams = await _context.DangKyLichKhamBenhs
                                .Include(l => l.ChuyenKhoa)
                                .Include(l => l.BacSi)
                                .Where(l => l.MaHS == hoSo.MaHS)
                                .OrderByDescending(l => l.NgayKham)
                                .Take(5)
                                .ToListAsync();

                            if (lichKhams.Any())
                            {
                                contextBuilder.AppendLine("📅 LỊCH KHÁM CỦA BẠN:");
                                foreach (var lk in lichKhams)
                                {
                                    var gioKham = lk.GioKham.HasValue ? lk.GioKham.Value.ToString(@"hh\:mm") : "N/A";
                                    contextBuilder.AppendLine($"• Ngày: {lk.NgayKham:dd/MM/yyyy} - Giờ: {gioKham} - Chuyên khoa: {lk.ChuyenKhoa?.TenCK ?? "N/A"} - Bác sĩ: {lk.BacSi?.TenBS ?? "N/A"} - Ca: {lk.CaKham ?? "N/A"}");
                                }
                                contextBuilder.AppendLine();
                            }
                        }
                    }
                }

                // 9. Thông tin lịch tiêm của user (nếu có userId)
                if (!string.IsNullOrEmpty(userId) &&
                    (messageLower.Contains("lịch tiêm") || messageLower.Contains("lich tiem") ||
                     messageLower.Contains("đã tiêm") || messageLower.Contains("vắc xin của tôi")))
                {
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
                    if (user != null && user.MaND.HasValue)
                    {
                        var hoSo = await _context.HoSoSucKhoes
                            .FirstOrDefaultAsync(h => h.MaND == user.MaND.Value);

                        if (hoSo != null)
                        {
                            var lichTiems = await _context.DangKyLichTiems
                                .Include(l => l.LoaiVacXin)
                                .Where(l => l.MaHS == hoSo.MaHS)
                                .OrderByDescending(l => l.NgayTiem)
                                .Take(5)
                                .ToListAsync();

                            if (lichTiems.Any())
                            {
                                contextBuilder.AppendLine("💉 LỊCH TIÊM CỦA BẠN:");
                                foreach (var lt in lichTiems)
                                {
                                    contextBuilder.AppendLine($"• Ngày: {lt.NgayTiem:dd/MM/yyyy} - Vắc xin: {lt.LoaiVacXin?.TenLoaiVX ?? "N/A"} - Trạng thái: {lt.TrangThai ?? "N/A"}");
                                }
                                contextBuilder.AppendLine();
                            }
                        }
                    }
                }

                return contextBuilder.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chatbot context");
                return string.Empty;
            }
        }
    }
}

