using System.Diagnostics;
using KiemTraTH.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KiemTraTH.Controllers;

public class HomeController : Controller
{
    private readonly HarmicContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(HarmicContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _context.TbProductCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Position)
            .ThenBy(c => c.CategoryProductId)
            .ToListAsync();

        var products = await _context.TbProducts
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.ProductId)
            .ToListAsync();

        ViewBag.ProductCategories = categories;
        ViewBag.ProductView = products;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
