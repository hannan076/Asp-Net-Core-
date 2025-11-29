using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Session_and_partial_view.Models;

namespace Session_and_partial_view.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            HttpContext.Session.SetString("Username", "hannan");
            HttpContext.Session.SetInt32("Userid", 125);
            HttpContext.Session.SetString("Email", "hannan007653@gmail.com");
            HttpContext.Session.SetString("Phone", "01712345678");

            return View();
        }
        public IActionResult About()
        {
            ViewBag.Username = HttpContext.Session.GetString("Username");
            ViewBag.Userid = HttpContext.Session.GetInt32("Userid");
            ViewBag.Email = HttpContext.Session.GetString("Email");
            ViewBag.Phone = HttpContext.Session.GetString("Phone");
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
}
