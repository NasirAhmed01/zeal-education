using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    public class ExamsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExamsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            // Get user role from database
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return RedirectToAction("Login", "Account");

            // Redirect faculty to their exams page
            if (user.Role == "Faculty")  // assuming Role is stored as string
                return RedirectToAction("Exams", "Faculty");
            // Or: return Redirect("/Faculty/Exams"); if not using areas

            // Only admin can access
            var exams = await _context.Exams
                .Include(e => e.Course)
                .Include(e => e.Batch)
                .OrderByDescending(e => e.ExamDate)
                .ToListAsync();

            return View(exams);
        }


        // ============================
        // GET: Exams for Logged-in Faculty
        // ============================
        public async Task<IActionResult> FacultyIndex()
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            // Get faculty linked to the logged-in user
            var faculty = await _context.Faculties.FirstOrDefaultAsync(f => f.UserId == userId);
            if (faculty == null)
            {
                TempData["ErrorMessage"] = "Your faculty account is not approved yet.";
                return RedirectToAction("PendingApproval", "Account");
            }

            // Get exams only for batches assigned to this faculty
            var exams = await _context.Exams
                .Include(e => e.Course)
                .Include(e => e.Batch)
                .Where(e => e.Batch.FacultyId == faculty.FacultyId)
                .OrderByDescending(e => e.ExamDate)
                .ToListAsync();

            return View(exams);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var exam = await _context.Exams
                .Include(e => e.Course)
                .Include(e => e.Batch)
                .Include(e => e.ExamResults)
                .ThenInclude(er => er.Candidate)
                .FirstOrDefaultAsync(m => m.ExamId == id);

            if (exam == null) return NotFound();
            return View(exam);
        }

        public IActionResult Create()
        {
            ViewBag.Courses = new SelectList(_context.Courses.Where(c => c.IsActive), "CourseId", "CourseName");
            ViewBag.Batches = new SelectList(_context.Batches.Where(b => b.Status == "Active"), "BatchId", "BatchName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Exam exam)
        {
            if (ModelState.IsValid)
            {
                exam.CreatedDate = DateTime.Now;
                _context.Add(exam);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Exam scheduled successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName", exam.CourseId);
            ViewBag.Batches = new SelectList(_context.Batches, "BatchId", "BatchName", exam.BatchId);
            return View(exam);
        }


        // GET: Faculty/FacultyCreate
        public async Task<IActionResult> FacultyCreate()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var facultyBatches = _context.Batches.Where(b => b.Faculty.UserId == userId);
            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName");
            ViewBag.Batches = new SelectList(facultyBatches, "BatchId", "BatchName");

            return View();
        }

        // POST: Faculty/FacultyCreate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FacultyCreate(Exam exam)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                exam.CreatedDate = DateTime.Now;
                _context.Add(exam);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Exam scheduled successfully!";
                return RedirectToAction(nameof(Index)); // Or wherever you want to go after
            }

            var facultyBatches = _context.Batches.Where(b => b.Faculty.UserId == userId);
            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName", exam.CourseId);
            ViewBag.Batches = new SelectList(facultyBatches, "BatchId", "BatchName", exam.BatchId);

            return View(exam);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var exam = await _context.Exams.FindAsync(id);
            if (exam == null) return NotFound();
            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName", exam.CourseId);
            ViewBag.Batches = new SelectList(_context.Batches, "BatchId", "BatchName", exam.BatchId);
            return View(exam);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Exam exam)
        {
            if (id != exam.ExamId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exam);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Exam updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Exams.Any(e => e.ExamId == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName", exam.CourseId);
            ViewBag.Batches = new SelectList(_context.Batches, "BatchId", "BatchName", exam.BatchId);
            return View(exam);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var exam = await _context.Exams
                .Include(e => e.Course)
                .Include(e => e.Batch)
                .FirstOrDefaultAsync(m => m.ExamId == id);
            if (exam == null) return NotFound();
            return View(exam);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exam = await _context.Exams.FindAsync(id);
            if (exam != null)
            {
                _context.Exams.Remove(exam);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Exam deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        // Marks Entry - GET
        public async Task<IActionResult> EnterMarks(int? id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            if (id == null) return NotFound();

            var exam = await _context.Exams
                .Include(e => e.Course)
                .Include(e => e.Batch)
                .ThenInclude(b => b!.Candidates)
                .FirstOrDefaultAsync(e => e.ExamId == id);

            if (exam == null) return NotFound();

            // Get existing results for this exam
            var existingResults = await _context.ExamResults
                .Where(er => er.ExamId == id)
                .ToListAsync();

            ViewBag.ExistingResults = existingResults;

            return View(exam);
        }

        // Marks Entry - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnterMarks(int examId, Dictionary<int, decimal> marks, Dictionary<int, string> grades, Dictionary<int, string> statuses)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var exam = await _context.Exams.FindAsync(examId);
            if (exam == null) return NotFound();

            try
            {
                foreach (var candidateId in marks.Keys)
                {
                    var marksObtained = marks[candidateId];
                    var grade = grades.ContainsKey(candidateId) ? grades[candidateId] : null;
                    var status = statuses.ContainsKey(candidateId) ? statuses[candidateId] : "Absent";

                    // Check if result already exists
                    var existingResult = await _context.ExamResults
                        .FirstOrDefaultAsync(er => er.ExamId == examId && er.CandidateId == candidateId);

                    if (existingResult != null)
                    {
                        // Update existing result
                        existingResult.MarksObtained = marksObtained;
                        existingResult.Grade = grade;
                        existingResult.Status = status;
                    }
                    else
                    {
                        // Create new result
                        var result = new ExamResult
                        {
                            ExamId = examId,
                            CandidateId = candidateId,
                            MarksObtained = marksObtained,
                            Grade = grade,
                            Status = status,
                            CreatedDate = DateTime.Now
                        };
                        _context.ExamResults.Add(result);
                    }
                }

                await _context.SaveChangesAsync();
                
                // Update exam status to Completed
                exam.Status = "Completed";
                _context.Update(exam);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Marks entered successfully!";
                return RedirectToAction(nameof(Index), new { id = examId });
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Error saving marks. Please try again.";
                return RedirectToAction(nameof(EnterMarks), new { id = examId });
            }
        }

        // View Results
        public async Task<IActionResult> ViewResults(int? id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            if (id == null) return NotFound();

            var exam = await _context.Exams
                .Include(e => e.Course)
                .Include(e => e.Batch)
                .Include(e => e.ExamResults)
                .ThenInclude(er => er.Candidate)
                .FirstOrDefaultAsync(e => e.ExamId == id);

            if (exam == null) return NotFound();

            return View(exam);
        }
    }
}
