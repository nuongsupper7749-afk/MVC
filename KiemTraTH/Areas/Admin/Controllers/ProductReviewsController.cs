using KiemTraTH.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KiemTraTH.Areas.Admin.Controllers;

[Area("Admin")]
public class ProductReviewsController : Controller
{
    private readonly HarmicContext _context;

    public ProductReviewsController(HarmicContext context)
    {
        _context = context;
    }

    // Trang danh sách đánh giá sản phẩm (/Admin/ProductReviews và /Admin/ProductView)
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var reviews = await _context.TbProductReviews
            .AsNoTracking()
            .Include(r => r.Product)
            .OrderByDescending(r => r.CreatedDate)
            .ThenByDescending(r => r.ProductReviewId)
            .ToListAsync();

        return View(reviews);
    }

    // Chức năng Duyệt / Ẩn nhanh (đảo trạng thái IsActive) & Đồng bộ cột Star của tb_Product
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var review = await _context.TbProductReviews.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        review.IsActive = !review.IsActive;
        await _context.SaveChangesAsync();

        if (review.ProductId.HasValue)
        {
            await SyncProductStarAsync(review.ProductId.Value);
        }

        await transaction.CommitAsync();

        TempData["AdminMessage"] = review.IsActive
            ? "Đã duyệt đánh giá và đồng bộ lại số sao sản phẩm."
            : "Đã ẩn đánh giá và đồng bộ lại số sao sản phẩm.";

        return RedirectToAction(nameof(Index));
    }

    // Chức năng Xóa đánh giá & Đồng bộ cột Star của tb_Product
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _context.TbProductReviews.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        var productId = review.ProductId;

        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.TbProductReviews.Remove(review);
        await _context.SaveChangesAsync();

        if (productId.HasValue)
        {
            await SyncProductStarAsync(productId.Value);
        }

        await transaction.CommitAsync();

        TempData["AdminMessage"] = "Đã xóa đánh giá và đồng bộ lại số sao sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    // Tính lại trung bình Star từ các đánh giá IsActive == true thuộc sản phẩm đó (làm tròn số nguyên; không có thì = 0)
    private async Task SyncProductStarAsync(int productId)
    {
        var product = await _context.TbProducts.FindAsync(productId);
        if (product == null)
        {
            return;
        }

        var approvedStars = await _context.TbProductReviews
            .Where(r => r.ProductId == productId && r.IsActive && r.Star.HasValue)
            .Select(r => r.Star!.Value)
            .ToListAsync();

        product.Star = approvedStars.Count > 0
            ? (int)Math.Round(approvedStars.Average(), MidpointRounding.AwayFromZero)
            : 0;

        await _context.SaveChangesAsync();
    }
}
