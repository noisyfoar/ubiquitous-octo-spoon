using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FileAdminPanel.Data;
using FileAdminPanel.Models;
using Microsoft.AspNetCore.Authorization;

namespace FileAdminPanel.Controllers
{
    [Authorize]
    public class BuildsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BuildsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Builds - Read
        public async Task<IActionResult> Index()
        {
            var builds = await _db.Builds
                .Include(b => b.User)
                .ToListAsync();
            return View(builds);
        }

        // GET: Builds/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var build = await _db.Builds
                .Include(b => b.User)
                .Include(b => b.BuildModules)
                    .ThenInclude(bm => bm.Module)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (build == null) return NotFound();

            return View(build);
        }

        // GET: Builds/Create
        public IActionResult Create()
        {
            ViewBag.UserId = new SelectList(_db.Users.Where(u => u.IsActive), "Id", "Username");
            return View();
        }

        // POST: Builds/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,VersionTag,UserId,IsPublished")] Build build)
        {
            if (ModelState.IsValid)
            {
                build.CreatedAt = DateTime.UtcNow;
                _db.Add(build);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.UserId = new SelectList(_db.Users.Where(u => u.IsActive), "Id", "Username", build.UserId);
            return View(build);
        }

        // GET: Builds/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var build = await _db.Builds.FindAsync(id);
            if (build == null) return NotFound();

            ViewBag.UserId = new SelectList(_db.Users.Where(u => u.IsActive), "Id", "Username", build.UserId);
            return View(build);
        }

        // POST: Builds/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,VersionTag,CreatedAt,UserId,IsPublished")] Build build)
        {
            if (id != build.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(build);
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BuildExists(build.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.UserId = new SelectList(_db.Users.Where(u => u.IsActive), "Id", "Username", build.UserId);
            return View(build);
        }

        // GET: Builds/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var build = await _db.Builds
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (build == null) return NotFound();

            return View(build);
        }

        // POST: Builds/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var build = await _db.Builds.FindAsync(id);
            if (build != null)
            {
                _db.Builds.Remove(build);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BuildExists(int id)
        {
            return _db.Builds.Any(e => e.Id == id);
        }
    }
}
