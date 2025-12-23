using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCProject.Models;
using MVCProject.Models.Entity;

namespace MVCProject.Controllers
{
    public class TaskController : Controller
    {
        private readonly ApplicationDbContext _db;

        public TaskController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: TaskController
        public async Task<IActionResult> Index(string? q, WorkStatus? workStatus)
        {
            var query = _db.Tasks.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(t => EF.Functions.Like(t.Title, $"%{q}%"));

            if (workStatus.HasValue)
                query = query.Where(t => t.Status == workStatus.Value);

            var items = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();

            return View(items);
        }

        // GET: TaskController/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var taskItem = await _db.Tasks.FindAsync(id);
            if (taskItem == null) return NotFound();

            return View(taskItem);
        }

        // GET: TaskController/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: TaskController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(TaskItem taskItem)
        {
            if (ModelState.IsValid)
            {
                taskItem.CreatedAt = DateTime.Now;
                _db.Add(taskItem);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("Create", taskItem);
        }

        // GET: TaskController/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            // FIX 1: Fetch the item from DB to populate the View
            var taskItem = await _db.Tasks.FindAsync(id);
            if (taskItem == null) return NotFound();

            return View(taskItem);
        }

        // POST: TaskController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskItem taskItem)
        {
            if (id != taskItem.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // FIX 2: Fetch existing to preserve CreatedAt, then update fields
                    var existingTask = await _db.Tasks.FindAsync(id);
                    if (existingTask == null) return NotFound();

                    existingTask.Title = taskItem.Title;
                    existingTask.Description = taskItem.Description;
                    existingTask.DueDate = taskItem.DueDate;
                    existingTask.Status = taskItem.Status;
                    // CreatedAt is NOT updated here, so it stays valid

                    _db.Tasks.Update(existingTask);
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaskExists(id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(taskItem);
        }

        // GET: TaskController/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var taskItem = await _db.Tasks.FindAsync(id);
            if (taskItem == null) return NotFound();

            return View(taskItem);
        }

        // POST: Tasks/Delete/5
        [HttpPost, ActionName("DeleteConfirmed")] // Matches asp-action="DeleteConfirmed" in View
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var taskItem = await _db.Tasks.FindAsync(id);
            if (taskItem != null)
            {
                _db.Tasks.Remove(taskItem);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Helper method to check if task exists
        private bool TaskExists(int id)
        {
            return _db.Tasks.Any(e => e.Id == id);
        }
    }
}