using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.Models;
using ZealEducationManager.ViewModels;

namespace ZealEducationManager.Controllers
{
    public class BatchesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BatchesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===========================
        // GET: Batches
        // ===========================
        public async Task<IActionResult> Index(string searchString, int? courseId)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var batchesQuery = _context.Batches
                .Include(b => b.Course)
                .Include(b => b.Faculty)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                batchesQuery = batchesQuery.Where(b =>
                    b.BatchName.Contains(searchString) ||
                    b.BatchCode.Contains(searchString));
            }

            if (courseId.HasValue)
            {
                batchesQuery = batchesQuery.Where(b => b.CourseId == courseId);
            }

            ViewBag.Courses = new SelectList(
                await _context.Courses.Where(c => c.IsActive).ToListAsync(),
                "CourseId",
                "CourseName"
            );

            return View(await batchesQuery
                .OrderByDescending(b => b.CreatedDate)
                .ToListAsync());
        }

        // ===========================
        // GET: Batches/Details/5
        // ===========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var batch = await _context.Batches
                .Include(b => b.Course)
                .Include(b => b.Faculty)
                .Include(b => b.Candidates)
                .FirstOrDefaultAsync(b => b.BatchId == id);

            if (batch == null) return NotFound();

            return View(batch);
        }

        // ===========================
        // GET: Batches/Create
        // ===========================
        public IActionResult Create()
        {
            var viewModel = new BatchCreateViewModel
            {
                Courses = _context.Courses
                    .Where(c => c.IsActive)
                    .Select(c => new SelectListItem
                    {
                        Value = c.CourseId.ToString(),
                        Text = c.CourseName
                    }).ToList(),

                Faculties = _context.Faculties
                    .Where(f => f.IsActive)
                    .Select(f => new SelectListItem
                    {
                        Value = f.FacultyId.ToString(),
                        Text = f.FirstName + " " + f.LastName
                    }).ToList()
            };

            return View(viewModel);
        }

        // ===========================
        // POST: Batches/Create
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BatchCreateViewModel viewModel)
        {
            var batch = viewModel.Batch;

            if (await _context.Batches.AnyAsync(b => b.BatchCode == batch.BatchCode))
            {
                ModelState.AddModelError("Batch.BatchCode", "Batch code already exists.");
            }

            if (batch.FacultyId.HasValue)
            {
                bool facultyExists = await _context.Faculties
                    .AnyAsync(f => f.FacultyId == batch.FacultyId);

                if (!facultyExists)
                {
                    ModelState.AddModelError("Batch.FacultyId", "Invalid faculty selected.");
                }
            }

            if (ModelState.IsValid)
            {
                batch.CreatedDate = DateTime.Now;
                batch.CurrentStrength = 0;
                batch.Status ??= "Active";

                _context.Batches.Add(batch);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Batch created successfully!";
                return RedirectToAction(nameof(Index));
            }

            // reload dropdowns
            viewModel.Courses = _context.Courses
                .Where(c => c.IsActive)
                .Select(c => new SelectListItem
                {
                    Value = c.CourseId.ToString(),
                    Text = c.CourseName
                }).ToList();

            viewModel.Faculties = _context.Faculties
                .Where(f => f.IsActive)
                .Select(f => new SelectListItem
                {
                    Value = f.FacultyId.ToString(),
                    Text = f.FirstName + " " + f.LastName
                }).ToList();

            return View(viewModel);
        }

        // ===========================
        // GET: Batches/Edit/5
        // ===========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var batch = await _context.Batches.FindAsync(id);
            if (batch == null) return NotFound();

            var viewModel = new BatchCreateViewModel
            {
                Batch = batch,
                Courses = _context.Courses
                    .Where(c => c.IsActive)
                    .Select(c => new SelectListItem
                    {
                        Value = c.CourseId.ToString(),
                        Text = c.CourseName
                    }).ToList(),
                Faculties = _context.Faculties
                    .Where(f => f.IsActive)
                    .Select(f => new SelectListItem
                    {
                        Value = f.FacultyId.ToString(),
                        Text = f.FirstName + " " + f.LastName
                    }).ToList()
            };

            return View(viewModel);
        }

        // ===========================
        // POST: Batches/Edit/5
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BatchCreateViewModel viewModel)
        {
            var batch = viewModel.Batch;

            if (id != batch.BatchId) return NotFound();

            if (await _context.Batches.AnyAsync(b =>
                b.BatchCode == batch.BatchCode && b.BatchId != id))
            {
                ModelState.AddModelError("Batch.BatchCode", "Batch code already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(batch);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Batch updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BatchExists(batch.BatchId))
                        return NotFound();
                    throw;
                }
            }

            // reload dropdowns
            viewModel.Courses = _context.Courses
                .Where(c => c.IsActive)
                .Select(c => new SelectListItem
                {
                    Value = c.CourseId.ToString(),
                    Text = c.CourseName
                }).ToList();

            viewModel.Faculties = _context.Faculties
                .Where(f => f.IsActive)
                .Select(f => new SelectListItem
                {
                    Value = f.FacultyId.ToString(),
                    Text = f.FirstName + " " + f.LastName
                }).ToList();

            return View(viewModel);
        }

        // ===========================
        // GET: Batches/Delete/5
        // ===========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var batch = await _context.Batches
                .Include(b => b.Course)
                .Include(b => b.Faculty)
                .FirstOrDefaultAsync(b => b.BatchId == id);

            if (batch == null) return NotFound();

            return View(batch);
        }

        // ===========================
        // POST: Batches/Delete/5
        // ===========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var batch = await _context.Batches.FindAsync(id);
            if (batch != null)
            {
                batch.Status = "Inactive";
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Batch deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BatchExists(int id)
        {
            return _context.Batches.Any(b => b.BatchId == id);
        }
    }
}
