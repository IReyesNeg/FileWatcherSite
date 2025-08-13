using System.Diagnostics;
using FileWatcherWebsite.Models;
using Microsoft.AspNetCore.Mvc;

namespace FileWatcherWebsite.Controllers
{
    // "http:localhost:12345/home" or "http:localhost:12345"
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // "http:localhost:12345/home/index" or "http:localhost:12345"
        public IActionResult Index()
        {
            return View();
        }

        // "http:localhost:12345/home/privacy"
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult NewPage()
        {
            var newPageData = new NewPageViewModel();
            newPageData.Title = "Welcome to Ian Reyes' Website!";
            return View(newPageData);
        }

        // "http:localhost:12345/home/error
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
