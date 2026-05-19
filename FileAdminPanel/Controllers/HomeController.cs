using Microsoft.AspNetCore.Mvc;
using FileAdminPanel.Data;
using Microsoft.EntityFrameworkCore;

namespace FileAdminPanel.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.UsersCount = await _db.Users.CountAsync();
            ViewBag.BuildsCount = await _db.Builds.CountAsync();
            ViewBag.ModulesCount = await _db.Modules.CountAsync();
            ViewBag.FilesCount = await _db.DistributableFiles.CountAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
