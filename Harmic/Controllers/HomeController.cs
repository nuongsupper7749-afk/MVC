using Harmic.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Harmic.Controllers
{
    public class HomeController : Controller
    {
        private readonly HarmicContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(HarmicContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var categories = _context.TbProductCategories
                .Where(c => c.IsActive == true)
                .ToList();

            var products = _context.TbProducts
                .OrderBy(p => p.ProductId)
                .ToList();

            // Lấy 6 sản phẩm mới nhất
            var arrivalProducts = products
                .OrderByDescending(p => p.ProductId)
                .Take(6)
                .ToList();

            ViewBag.ProductCategories = categories;
            ViewBag.ProductView = products;
            ViewBag.ArrivalProducts = arrivalProducts;

            ViewBag.CategoryCount = categories.Count;
            ViewBag.ProductCount = products.Count;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}