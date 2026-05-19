using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FileAdminPanel.Data;
using FileAdminPanel.Models;
using Microsoft.AspNetCore.Authorization;

namespace FileAdminPanel.Controllers
{
    [Authorize]
    public class FilesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public FilesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Files - Read (только чтение)
        public async Task<IActionResult> Index(int? moduleId)
        {
            IQueryable<DistributableFile> query = _db.DistributableFiles
                .Include(f => f.Module)
                .Include(f => f.Conditions);

            if (moduleId.HasValue)
            {
                query = query.Where(f => f.ModuleId == moduleId);
            }

            var files = await query.ToListAsync();
            
            if (moduleId.HasValue)
            {
                ViewBag.ModuleName = await _db.Modules
                    .Where(m => m.Id == moduleId.Value)
                    .Select(m => m.Name)
                    .FirstOrDefaultAsync();
            }

            return View(files);
        }

        // GET: Files/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var file = await _db.DistributableFiles
                .Include(f => f.Module)
                .Include(f => f.Conditions)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (file == null) return NotFound();

            return View(file);
        }
    }
}
