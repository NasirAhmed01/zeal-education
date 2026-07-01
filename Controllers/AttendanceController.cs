using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Attendance
        public async Task<IActionResult> Index(int? batchId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var query = _context.Attendance
                .Include(a => a.Candidate)
                .Include(a => a.Batch)
                .AsQueryable();

            if (batchId.HasValue)
            {
                query = query.Where(a => a.BatchId == batchId.Value);
            }

            var attendance = await query.OrderByDescending(a => a.AttendanceDate).ToListAsync();

            // Pass batches to view for filter
            ViewBag.Batches = new SelectList(
                await _context.Batches.Where(b => b.Status == "Active").ToListAsync(),
                "BatchId",
                "BatchName",
                batchId
            );

            return View(attendance);
        }

        // POST: Mark Attendance
        [HttpPost]
        public async Task<IActionResult> MarkAttendance(int batchId, List<AttendanceRecord> records)
        {
            if (!records.Any())
            {
                TempData["ErrorMessage"] = "Please mark attendance for at least one student.";
                return RedirectToAction(nameof(Index));
            }

            var batch = await _context.Batches
                .Include(b => b.Candidates)
                .FirstOrDefaultAsync(b => b.BatchId == batchId);

            if (batch == null)
                return NotFound();

            foreach (var record in records)
            {
                var attendance = new Attendance
                {
                    CandidateId = record.CandidateId,
                    BatchId = batchId,
                    AttendanceDate = DateTime.Now.Date,
                    Status = record.Status,
                    CreatedDate = DateTime.Now
                };

                _context.Attendance.Add(attendance);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Attendance marked successfully!";
            return RedirectToAction(nameof(Index), new { batchId });
        }

        // GET: Mark Attendance Form
        public async Task<IActionResult> MarkAttendanceForm(int batchId)
        {
            var batch = await _context.Batches
                .Include(b => b.Candidates)
                .FirstOrDefaultAsync(b => b.BatchId == batchId);

            if (batch == null)
                return NotFound();

            ViewBag.BatchId = batchId;
            ViewBag.BatchName = batch.BatchName;

            return View(batch.Candidates.ToList());
        }

        // Get Attendance Report for Student
        public async Task<IActionResult> StudentAttendanceReport()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (candidate == null)
                return NotFound();

            var attendanceRecords = await _context.Attendance
                .Where(a => a.CandidateId == candidate.CandidateId)
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();

            ViewBag.TotalClasses = attendanceRecords.Count;
            ViewBag.PresentDays = attendanceRecords.Count(a => a.Status == "Present");
            ViewBag.AbsentDays = attendanceRecords.Count(a => a.Status == "Absent");
            ViewBag.AttendancePercentage = attendanceRecords.Any() 
                ? Math.Round((decimal)attendanceRecords.Count(a => a.Status == "Present") / attendanceRecords.Count * 100, 2)
                : 0;

            return View(attendanceRecords);
        }
    }

    public class AttendanceRecord
    {
        public int CandidateId { get; set; }
        public string Status { get; set; }
    }
}