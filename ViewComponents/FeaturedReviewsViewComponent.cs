using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.ViewComponents
{
    public class FeaturedReviewsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public FeaturedReviewsViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 6)
        {
            // Lấy các đánh giá cao nhất (4-5 sao) và mới nhất
            var reviews = await _context.PhanHois
                .Include(p => p.NguoiDung)
                .Where(p => p.DanhGia.HasValue && p.DanhGia.Value >= 4)
                .OrderByDescending(p => p.DanhGia)
                .ThenByDescending(p => p.NgayPH)
                .Take(count)
                .ToListAsync();

            // Nếu không có đủ đánh giá cao, lấy các đánh giá mới nhất
            if (reviews.Count < count)
            {
                var additionalReviews = await _context.PhanHois
                    .Include(p => p.NguoiDung)
                    .Where(p => p.DanhGia.HasValue && !reviews.Select(r => r.MaPH).Contains(p.MaPH))
                    .OrderByDescending(p => p.NgayPH)
                    .Take(count - reviews.Count)
                    .ToListAsync();
                
                reviews.AddRange(additionalReviews);
            }

            // Tính thống kê
            var totalReviews = await _context.PhanHois.CountAsync();
            var avgRating = await _context.PhanHois
                .Where(p => p.DanhGia.HasValue)
                .AverageAsync(p => (double?)p.DanhGia) ?? 0;

            ViewBag.TotalReviews = totalReviews;
            ViewBag.AverageRating = avgRating;

            return View(reviews);
        }
    }
}

