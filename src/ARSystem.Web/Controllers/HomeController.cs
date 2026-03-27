using ARSystem.Application.Interfaces;
using ARSystem.Application.Security;
using ARSystem.Web.Models;
using ARSystem.Web.Services;
using Microsoft.AspNetCore.Mvc;
using SecureAccessServiceReference;
using System.Diagnostics;

namespace ARSystem.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

		public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        //public IActionResult Index()
        public IActionResult Index()
        {
            var department = User.FindFirst(CustomClaimTypes.DepartmentCode)?.Value;
            var userName = User.FindFirst(CustomClaimTypes.FullName)?.Value;
            ViewBag.UserName = userName;
            ViewBag.Department = department;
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
