using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Helper: Gets the Candidate profile linked to the logged-in session
        private async Task<Candidate> GetLoggedInStudent()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return null;

            return await _context.Candidates
                .Include(c => c.Batch).ThenInclude(b => b.Faculty)
                .Include(c => c.Batch).ThenInclude(b => b.Course)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        // ===========================
        // STUDENT DASHBOARD
        // ===========================

        public async Task<IActionResult> Index()
        {
            var student = await GetLoggedInStudent();
            if (student == null) return RedirectToAction("Login", "Account");

            // Calculate Attendance Percentage
            var attendanceRecords = await _context.Attendance
                .Where(a => a.CandidateId == student.CandidateId)
                .ToListAsync();

            double attendancePct = 0;
            if (attendanceRecords.Any())
            {
                var presentCount = attendanceRecords.Count(a => a.Status == "Present" || a.Status == "Late");
                attendancePct = (double)presentCount / attendanceRecords.Count * 100;
            }

            ViewBag.AttendancePercentage = Math.Round(attendancePct, 1);
            ViewBag.UpcomingExamsCount = await _context.Exams
                .CountAsync(e => e.BatchId == student.BatchId && e.ExamDate >= DateTime.Today);

            return View(student);
        }

        // ===========================
        // MY ATTENDANCE HISTORY
        // ===========================
        public async Task<IActionResult> AttendanceHistory()
        {
            var student = await GetLoggedInStudent();
            if (student == null) return RedirectToAction("Login", "Account");

            var history = await _context.Attendance
                .Where(a => a.CandidateId == student.CandidateId)
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();

            return View(history);
        }

        // ===========================
        // MY EXAM SCHEDULE
        // ===========================
        public async Task<IActionResult> Exams()
        {
            var student = await GetLoggedInStudent();
            if (student == null || student.BatchId == null) return RedirectToAction("Index");

            var exams = await _context.Exams
                .Include(e => e.Course)
                .Where(e => e.BatchId == student.BatchId)
                .OrderBy(e => e.ExamDate)
                .ToListAsync();

            return View(exams);
        }

        public async Task<IActionResult> DownloadProgressReport()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            var student = await _context.Candidates
                .Include(c => c.Batch).ThenInclude(b => b.Course)
                .Include(c => c.Batch).ThenInclude(b => b.Faculty)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (student == null) return NotFound();

            ViewBag.Attendance = await _context.Attendance
                .Where(a => a.CandidateId == student.CandidateId).ToListAsync();

            ViewBag.Results = await _context.ExamResults
                .Include(r => r.Exam)
                .Where(r => r.CandidateId == student.CandidateId).ToListAsync();

            return View("ProgressReportPdf", student);
        }
    }
}