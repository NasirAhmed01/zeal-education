using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    public class FacultyController : Controller
    {
        private readonly ApplicationDbContext _context;
        public FacultyController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            return View(await _context.Faculties.Include(f => f.User).ToListAsync());
        }

        public async Task<IActionResult> Create(int? userId)
        {
            var model = new Faculty();
            if (userId.HasValue)
            {
                var user = await _context.Users.FindAsync(userId.Value);
                if (user != null)
                {
                    model.UserId = user.UserId;
                    model.Email = user.Email;
                    var names = (user.Username ?? "").Split(' ');
                    model.FirstName = names.Length > 0 ? names[0] : "";
                    model.LastName = names.Length > 1 ? names[1] : "";
                }
            }
            model.FacultyCode = "FAC" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            model.JoiningDate = DateTime.Now;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Faculty model)
        {
            ModelState.Remove("User");
            ModelState.Remove("FacultyCode");

            if (!ModelState.IsValid) return View(model);

            model.CreatedDate = DateTime.Now;
            _context.Faculties.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Faculty profile created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var faculty = await _context.Faculties.Include(f => f.User).FirstOrDefaultAsync(f => f.FacultyId == id);
            if (faculty == null) return NotFound();
            return View(faculty);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Faculty model)
        {
            if (id != model.FacultyId) return BadRequest();

            ModelState.Remove("User");
            ModelState.Remove("FacultyCode");

            if (!ModelState.IsValid) return View(model);

            var dbEntry = await _context.Faculties.Include(f => f.User).FirstOrDefaultAsync(f => f.FacultyId == id);
            if (dbEntry == null) return NotFound();

            // Update details
            dbEntry.FirstName = model.FirstName;
            dbEntry.LastName = model.LastName;
            dbEntry.Email = model.Email;
            dbEntry.Phone = model.Phone;
            dbEntry.Qualification = model.Qualification;
            dbEntry.Specialization = model.Specialization;
            dbEntry.Salary = model.Salary;
            dbEntry.JoiningDate = model.JoiningDate;
            dbEntry.IsActive = model.IsActive;
            dbEntry.ModifiedDate = DateTime.Now;

            if (dbEntry.User != null)
            {
                dbEntry.User.Username = $"{model.FirstName} {model.LastName}";
                dbEntry.User.Email = model.Email;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Faculty/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var faculty = await _context.Faculties
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.FacultyId == id);

            if (faculty == null)
                return NotFound();

            return View(faculty);
        }
        // POST: Faculty/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // 1️⃣ Get faculty
            var faculty = await _context.Faculties
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.FacultyId == id);

            if (faculty == null)
                return NotFound();

            // 2️⃣ Unassign faculty from batches
            var batches = await _context.Batches
                .Where(b => b.FacultyId == id)
                .ToListAsync();

            foreach (var batch in batches)
            {
                batch.FacultyId = null;   // Faculty removed from batch
            }

            // 3️⃣ Remove linked user account (optional but logical)
            if (faculty.User != null)
            {
                _context.Users.Remove(faculty.User);
            }

            // 4️⃣ Remove faculty
            _context.Faculties.Remove(faculty);

            // 5️⃣ Save everything
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Faculty deleted successfully.";
            return RedirectToAction(nameof(Index));
        }


        // GET: Faculty -> Batches
        public async Task<IActionResult> Batches()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var batches = await _context.Batches
                .Include(b => b.Course)
                .Include(b => b.Candidates)
                .Where(b => b.Faculty.UserId == userId && b.Status == "Active")
                .OrderByDescending(b => b.CreatedDate)
                .ToListAsync();

            return View(batches);
        }

        // GET: Faculty -> Students in a Batch
        public async Task<IActionResult> Students(int batchId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var batch = await _context.Batches
                .Include(b => b.Candidates)
                .Include(b => b.Course)
                .FirstOrDefaultAsync(b => b.BatchId == batchId && b.Faculty.UserId == userId);

            if (batch == null) return NotFound();

            return View(batch);
        }

        // GET: Faculty -> Exams for their batches
        public async Task<IActionResult> Exams()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var facultyBatches = await _context.Batches
                .Where(b => b.Faculty.UserId == userId && b.Status == "Active")
                .Select(b => b.BatchId)
                .ToListAsync();

            var exams = await _context.Exams
                .Include(e => e.Batch)
                .Include(e => e.Course)
                .Where(e => facultyBatches.Contains(e.BatchId))
                .OrderByDescending(e => e.ExamDate)
                .ToListAsync();

            return View(exams);
        }



        // ==========================
        // GET: Mark Attendance for a Batch
        // ==========================
        public async Task<IActionResult> Attendance(int batchId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Get batch assigned to this faculty
            var batch = await _context.Batches
                .Include(b => b.Candidates)
                .FirstOrDefaultAsync(b => b.BatchId == batchId && b.Faculty.UserId == userId);

            if (batch == null) return NotFound();

            // Get existing attendance for today
            var today = DateTime.Today;
            var existing = await _context.Attendance
                .Where(a => a.BatchId == batchId && a.AttendanceDate == today)
                .ToListAsync();

            ViewBag.ExistingAttendance = existing;

            return View(batch);
        }

        // ==========================
        // POST: Save Attendance
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Attendance(int batchId, Dictionary<int, string> statuses, Dictionary<int, string> remarks)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // 1. Verify batch ownership
            var batch = await _context.Batches
                .Include(b => b.Candidates)
                .FirstOrDefaultAsync(b => b.BatchId == batchId && b.Faculty.UserId == userId);

            if (batch == null) return NotFound();

            var today = DateTime.Today;

            // 2. Optimized: Get all existing attendance for this batch today in one go
            var existingRecords = await _context.Attendance
                .Where(a => a.BatchId == batchId && a.AttendanceDate == today)
                .ToDictionaryAsync(a => a.CandidateId);

            foreach (var student in batch.Candidates)
            {
                var status = statuses.GetValueOrDefault(student.CandidateId, "Absent");
                var remark = remarks.GetValueOrDefault(student.CandidateId, "");

                if (existingRecords.TryGetValue(student.CandidateId, out var existing))
                {
                    // Update existing record
                    existing.Status = status;
                    existing.Remarks = remark;
                    _context.Update(existing);
                }
                else
                {
                    // Add new record
                    _context.Attendance.Add(new Attendance
                    {
                        BatchId = batchId,
                        CandidateId = student.CandidateId,
                        AttendanceDate = today,
                        Status = status,
                        Remarks = remark,
                        CreatedDate = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Attendance saved successfully!";
            return RedirectToAction(nameof(Attendance), new { batchId });
        }

        // ==========================
        // GET: Attendance History for a Batch
        // ==========================
        // Ensure you ONLY have ONE of these in your Controller
        [HttpGet]
        public async Task<IActionResult> AttendanceHistory(int batchId, int? month, int? year)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Default to current month/year if parameters are null
            int targetMonth = month ?? DateTime.Today.Month;
            int targetYear = year ?? DateTime.Today.Year;

            var batch = await _context.Batches
                .Include(b => b.Candidates)
                .FirstOrDefaultAsync(b => b.BatchId == batchId && b.Faculty.UserId == userId);

            if (batch == null) return NotFound();

            // 1. Calculate date range for the month
            var startDate = new DateTime(targetYear, targetMonth, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            // 2. Fetch attendance records for that specific window
            var attendanceData = await _context.Attendance
                .Where(a => a.BatchId == batchId && a.AttendanceDate >= startDate && a.AttendanceDate <= endDate)
                .ToListAsync();

            // 3. Setup ViewBags for the View
            ViewBag.AttendanceLookup = attendanceData.ToLookup(a => a.CandidateId);
            ViewBag.DaysInMonth = Enumerable.Range(1, DateTime.DaysInMonth(targetYear, targetMonth))
                                            .Select(day => new DateTime(targetYear, targetMonth, day))
                                            .ToList();

            ViewBag.BatchName = batch.BatchName;
            ViewBag.CurrentMonth = targetMonth;
            ViewBag.CurrentYear = targetYear;

            return View(batch);
        }


    }
}