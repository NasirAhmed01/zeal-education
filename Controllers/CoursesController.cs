using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(ApplicationDbContext context, ILogger<CoursesController> logger)
        {
            _context = context;
            _logger = logger;
        }


        // GET: Courses
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Correct: Sending a List to the Index View
            return View(await _context.Courses.ToListAsync());
        }

        // GET: Courses/Create
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Correct: Sending a NEW single Course object to the Create View
            return View(new Course());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CourseId,CourseCode,CourseName,Description,DurationMonths,CourseFees,IsActive")] Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Course created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Courses/Edit/5
        // GET: Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // We include Batches so the "Active Batches" count in your view works correctly
            var course = await _context.Courses
                .Include(c => c.Batches)
                .FirstOrDefaultAsync(m => m.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CourseId,CourseCode,CourseName,Description,DurationMonths,CourseFees,IsActive")] Course course)
        {
            if (id != course.CourseId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Course updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(course.CourseId)) return NotFound();
                    throw;
                }
            }
            return View(course);
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var course = await _context.Courses
                .Include(c => c.Batches)
                .FirstOrDefaultAsync(m => m.CourseId == id);

            if (course == null)
                return NotFound();

            // Check for dependencies
            var dependencyCount = await _context.Batches
                .CountAsync(b => b.CourseId == id.Value);

            if (dependencyCount > 0)
            {
                ViewBag.HasDependencies = true;
                ViewBag.DependencyMessage = $"This course cannot be deleted as it has {dependencyCount} associated batch(es). Please delete or reassign the batches first.";
            }

            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var course = await _context.Courses
                    .Include(c => c.Batches)
                    .FirstOrDefaultAsync(c => c.CourseId == id);

                if (course == null)
                {
                    TempData["ErrorMessage"] = "Course not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Check if course has associated batches
                var batchCount = await _context.Batches
                    .CountAsync(b => b.CourseId == id);

                if (batchCount > 0)
                {
                    TempData["ErrorMessage"] = $"Cannot delete this course. It has {batchCount} associated batch(es). Please delete the batches first or use the Force Delete option.";
                    return RedirectToAction(nameof(Delete), new { id });
                }

                // Check if course has associated exams
                var examCount = await _context.Exams
                    .CountAsync(e => e.CourseId == id);

                if (examCount > 0)
                {
                    TempData["ErrorMessage"] = $"Cannot delete this course. It has {examCount} associated exam(s). Please delete the exams first.";
                    return RedirectToAction(nameof(Delete), new { id });
                }

                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Course deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error while deleting course");
                TempData["ErrorMessage"] = "A database error occurred while deleting the course. Please ensure all related records are removed first.";
                return RedirectToAction(nameof(Delete), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course");
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ForceDelete(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                TempData["ErrorMessage"] = "Only admins can force delete courses.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var course = await _context.Courses.FindAsync(id);
                if (course == null)
                {
                    TempData["ErrorMessage"] = "Course not found.";
                    return RedirectToAction(nameof(Index));
                }

                // 1?? Exams + Exam Results
                var exams = await _context.Exams
                    .Where(e => e.CourseId == id)
                    .ToListAsync();

                if (exams.Any())
                {
                    var examIds = exams.Select(e => e.ExamId).ToList();

                    var examResults = await _context.ExamResults
                        .Where(er => examIds.Contains(er.ExamId))
                        .ToListAsync();

                    _context.ExamResults.RemoveRange(examResults);
                    _context.Exams.RemoveRange(exams);
                }

                // 2?? Batches + Candidates
                var batches = await _context.Batches
                    .Where(b => b.CourseId == id)
                    .ToListAsync();

                if (batches.Any())
                {
                    var batchIds = batches.Select(b => b.BatchId).ToList();

                    var candidates = await _context.Candidates
                       .Where(c => batchIds.Contains(c.BatchId))
                        .ToListAsync();

                    foreach (var candidate in candidates)
                    {
                        candidate.IsActive = false;
                        candidate.Status = "Discontinued";
                    }


                    _context.Batches.RemoveRange(batches);
                }

                // 3?? Course
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Course and all related data deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error force deleting course");
                TempData["ErrorMessage"] = "An unexpected error occurred while deleting the course.";
                return RedirectToAction(nameof(Index));
            }
        }


        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.CourseId == id);
        }
    }
}
