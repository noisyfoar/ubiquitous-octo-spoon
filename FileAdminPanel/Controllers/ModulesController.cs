using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FileAdminPanel.Data;
using FileAdminPanel.Models;
using Microsoft.AspNetCore.Authorization;

namespace FileAdminPanel.Controllers
{
    [Authorize]
    public class ModulesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ModulesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Modules - Read
        public async Task<IActionResult> Index()
        {
            var modules = await _db.Modules.ToListAsync();
            return View(modules);
        }

        // GET: Modules/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var module = await _db.Modules
                .Include(m => m.Files)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (module == null) return NotFound();

            return View(module);
        }

        // GET: Modules/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Modules/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description")] Module module)
        {
            if (ModelState.IsValid)
            {
                _db.Add(module);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(module);
        }

        // GET: Modules/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var module = await _db.Modules.FindAsync(id);
            if (module == null) return NotFound();

            return View(module);
        }

        // POST: Modules/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] Module module)
        {
            if (id != module.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(module);
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ModuleExists(module.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(module);
        }

        // GET: Modules/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var module = await _db.Modules
                .Include(m => m.Files)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (module == null) return NotFound();

            return View(module);
        }

        // POST: Modules/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var module = await _db.Modules.FindAsync(id);
            if (module != null)
            {
                _db.Modules.Remove(module);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ModuleExists(int id)
        {
            return _db.Modules.Any(e => e.Id == id);
        }
    }
}
