using KiemTraTH.Models;
using KiemTraTH.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KiemTraTH.Controllers;

public class PromotionsController : Controller
{
    private readonly HarmicContext _context;

    public PromotionsController(HarmicContext context)
    {
        _context = context;
    }

    // Yêu cầu 1: Trang danh sách sản phẩm khuyến mãi phía Client
    [HttpGet("/san-pham-khuyen-mai")]
    public async Task<IActionResult> Index(int? categoryProductId, int? minPrice, int? maxPrice)
    {
        // Lấy danh sách danh mục đang hoạt động cho dropdown bộ lọc
        var categories = await _context.TbProductCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Position)
            .ThenBy(c => c.Title)
            .ToListAsync();

        // Điều kiện lọc bắt buộc: IsActive == true, Price > 0, PriceSale > 0, PriceSale < Price, Quantity > 0
        var query = _context.TbProducts
            .AsNoTracking()
            .Include(p => p.CategoryProduct)
            .Include(p => p.TbProductReviews)
            .Where(p => p.IsActive
                        && p.Price.HasValue && p.Price.Value > 0
                        && p.PriceSale.HasValue && p.PriceSale.Value > 0
                        && p.PriceSale.Value < p.Price.Value
                        && p.Quantity.HasValue && p.Quantity.Value > 0);

        // Bộ lọc kết hợp theo danh mục và khoảng giá khuyến mãi
        if (categoryProductId.HasValue)
        {
            query = query.Where(p => p.CategoryProductId == categoryProductId.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.PriceSale >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.PriceSale <= maxPrice.Value);
        }

        var products = await query
            .OrderBy(p => p.ProductId)
            .ToListAsync();

        var items = products.Select(p =>
        {
            var price = p.Price!.Value;
            var priceSale = p.PriceSale!.Value;
            var discountPercent = (int)Math.Round(
                (double)(price - priceSale) / price * 100,
                MidpointRounding.AwayFromZero);

            // Tính động số sao trung bình chỉ từ các đánh giá có IsActive == true
            var approvedReviews = p.TbProductReviews
                .Where(r => r.IsActive && r.Star.HasValue)
                .ToList();

            var averageStar = approvedReviews.Count > 0
                ? approvedReviews.Average(r => r.Star!.Value)
                : 0.0;

            return new PromotionProductItemViewModel
            {
                ProductId = p.ProductId,
                Title = p.Title ?? string.Empty,
                Image = string.IsNullOrWhiteSpace(p.Image)
                    ? "/assets/images/product/medium-size/1-1-270x300.jpg"
                    : p.Image,
                CategoryTitle = p.CategoryProduct?.Title ?? "Chưa phân loại",
                Price = price,
                PriceSale = priceSale,
                Quantity = p.Quantity ?? 0,
                DiscountPercent = discountPercent,
                AverageStar = averageStar,
                ApprovedReviewCount = approvedReviews.Count
            };
        }).ToList();

        var viewModel = new PromotionIndexViewModel
        {
            CategoryProductId = categoryProductId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Categories = categories,
            Products = items
        };

        return View(viewModel);
    }

    // Yêu cầu 2: Hiển thị form gửi đánh giá sản phẩm theo ProductId
    [HttpGet("/danh-gia-san-pham/{productId:int}")]
    public async Task<IActionResult> Review(int productId)
    {
        var product = await _context.TbProducts
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive);

        if (product == null)
        {
            return NotFound();
        }

        var viewModel = new ProductReviewCreateViewModel
        {
            ProductId = product.ProductId,
            ProductTitle = product.Title,
            Star = 5
        };

        return View(viewModel);
    }

    // Yêu cầu 2: Xử lý lưu đánh giá có kiểm duyệt phía Server
    [HttpPost("/danh-gia-san-pham/{productId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(int productId, ProductReviewCreateViewModel model)
    {
        var product = await _context.TbProducts
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive);

        if (product == null)
        {
            return NotFound();
        }

        model.ProductId = product.ProductId;
        model.ProductTitle = product.Title;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Gán CreatedDate và IsActive = false bắt buộc ở phía Server (chống Overposting)
        var review = new TbProductReview
        {
            ProductId = product.ProductId,
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
            Phone = model.Phone.Trim(),
            Star = model.Star,
            Detail = model.Detail.Trim(),
            CreatedDate = DateTime.Now,
            IsActive = false
        };

        _context.TbProductReviews.Add(review);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đánh giá của bạn đã được ghi nhận và đang chờ duyệt";
        return RedirectToAction(nameof(Index));
    }
}
