using Harmic.Models;
using Harmic.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace Harmic.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginController : Controller
    {
        private readonly HarmicContext _context;

        public LoginController(HarmicContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(TbAccount account)
        {
            if (account == null)
            {
                return NotFound();
            }
            string password = HashMD5.GetMD5(account.Password ?? string.Empty);
            var check = _context.TbAccounts.Where(m => m.Username == account.Username && m.Password == password).FirstOrDefault();
            if (check == null)
            {
                Function._Message = "Invalid Username or Password";
                return RedirectToAction("Index", "Login");
            }
            Function._Message = string.Empty;
            Function._AccountId = check.AccountId;
            Function._Username = check.Username ?? string.Empty;
            return RedirectToAction("Index", "Home");
        }
    }
}
