using Microsoft.AspNetCore.Mvc;
using FileWatcherWebsite.Data;

namespace FileWatcherWebsite.Controllers
{
    public class LogsController : Controller
    {
        private readonly FileWatcherRepository _repo;

        public LogsController(FileWatcherRepository repo)
        {
            _repo = repo;
        }

        // GET: /Logs
        public async Task<IActionResult> Index()
        {
            var logs = await _repo.GetLogsAsync();
            return View(logs);
        }
    }
}