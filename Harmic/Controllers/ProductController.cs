using Harmic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Harmic.Controllers
{
    public class ProductController : Controller
    {
        private readonly HarmicContext _context;

        public ProductController(HarmicContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("/product/{alias}-{id}.html")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.TbProducts == null)
            {
                return NotFound();
            }

            var product = await _context.TbProducts
                .Include(p => p.CategoryProduct)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }
            ViewBag.productReview = _context.TbProductReviews
                .Where(r => r.ProductId == id && r.IsActive)
                .ToList();

            ViewBag.productRelated = _context.TbProducts
                .Where(p => p.ProductId != id
                    && p.CategoryProductId == product.CategoryProductId)
                .OrderByDescending(p => p.ProductId)
                .Take(5)
                .ToList();

            return View("~/Views/Shared/Components/Product/Details.cshtml", product);
        }
    }
}