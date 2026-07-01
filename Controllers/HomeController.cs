using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.Models;
using ZealEducationManager.ViewModels;

namespace ZealEducationManager.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // CRITICAL FIX: Check if user is logged in with better session validation
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("Role");

            if (userId == null || string.IsNullOrEmpty(role))
            {
                // Session is not valid, redirect to login
                return RedirectToAction("Login", "Account");
            }

            // CRITICAL FIX: Redirect based on role FIRST to prevent loops
            // Only Admin should see the Index page
            if (role == "Faculty")
            {
                return RedirectToAction("FacultyDashboard");
            }
            else if (role == "Student")
            {
                return RedirectToAction("StudentDashboard");
            }

            // Admin Dashboard - build the dashboard data
            var dashboard = new DashboardViewModel
            {
                TotalCandidates = await _context.Candidates.CountAsync(c => c.IsActive),
                TotalFaculty = await _context.Faculties.CountAsync(f => f.IsActive),
                TotalCourses = await _context.Courses.CountAsync(c => c.IsActive),
                ActiveBatches = await _context.Batches.CountAsync(b => b.Status == "Active"),
                PendingEnquiries = await _context.Enquiries.CountAsync(e =>
                    e.Status == "New" || e.Status == "FollowUp"),

                UpcomingExams = await _context.Exams.CountAsync(e =>
                    e.Status == "Scheduled" && e.ExamDate >= DateTime.Today),

                PendingFaculty = await _context.Users
         .CountAsync(u => u.Role == "Faculty" && u.ApprovalStatus == "Pending"),

                RecentPendingFaculty = await _context.Users
         .Where(u => u.Role == "Faculty" && u.ApprovalStatus == "Pending")
         .OrderByDescending(u => u.CreatedDate)
         .Take(5)
         .ToListAsync(),

                RecentEnquiries = await _context.Enquiries
         .Include(e => e.Course)
         .OrderByDescending(e => e.EnquiryDate)
         .Take(5)
         .ToListAsync(),

                RecentCandidates = await _context.Candidates
         .Include(c => c.Batch)
         .ThenInclude(b => b!.Course)
         .OrderByDescending(c => c.CreatedDate)
         .Take(5)
         .ToListAsync()
            };



            return View(dashboard);
        }
        public async Task<IActionResult> FacultyDashboard()
        {
            // 🔒 Session check
            int? userId = HttpContext.Session.GetInt32("UserId");
            string role = HttpContext.Session.GetString("Role") ?? "";

            if (userId == null || role != "Faculty")
                return RedirectToAction("Login", "Account");

            // 🔹 Get Faculty using UserId (BEST PRACTICE)
            var faculty = await _context.Faculties
                .Include(f => f.Batches)
                .FirstOrDefaultAsync(f => f.UserId == userId);

            if (faculty == null)
                return RedirectToAction("Login", "Account");

            int facultyId = faculty.FacultyId;

            var model = new FacultyDashboardViewModel
            {
                Faculty = faculty,

                // 📦 Total batches
                TotalBatches = await _context.Batches
                    .CountAsync(b => b.FacultyId == facultyId),

                // 🟢 Active batches
                ActiveBatches = await _context.Batches
                    .CountAsync(b => b.FacultyId == facultyId && b.Status == "Active"),

                // 👨‍🎓 Total students in faculty batches
                TotalStudents = await _context.Candidates
                    .CountAsync(c => c.Batch != null && c.Batch.FacultyId == facultyId),

                TotalCandidates = await _context.Candidates
                    .CountAsync(c => c.IsActive && c.Batch != null && c.Batch.FacultyId == facultyId),

                // 📚 Courses taught (distinct)
                TotalCourses = await _context.Batches
                    .Where(b => b.FacultyId == facultyId && b.Course != null && b.Course.IsActive)
                    .Select(b => b.CourseId)
                    .Distinct()
                    .CountAsync(),

                // 📩 Pending enquiries related to faculty courses
                PendingEnquiries = await _context.Enquiries
                    .CountAsync(e =>
                        (e.Status == "New" || e.Status == "FollowUp") &&
                        _context.Batches.Any(b =>
                            b.FacultyId == facultyId &&
                            b.CourseId == e.CourseId
                        )
                    ),

                // 📝 Upcoming exams
                UpcomingExams = await _context.Exams
                    .Include(e => e.Course)
                    .Include(e => e.Batch)
                    .Where(e =>
                        e.Batch != null &&
                        e.Batch.FacultyId == facultyId &&
                        e.Status == "Scheduled" &&
                        e.ExamDate >= DateTime.Today
                    )
                    .OrderBy(e => e.ExamDate)
                    .Take(5)
                    .ToListAsync(),

                // 📋 Recent enquiries
                RecentEnquiries = await _context.Enquiries
                    .Include(e => e.Course)
                    .Where(e =>
                        _context.Batches.Any(b =>
                            b.FacultyId == facultyId &&
                            b.CourseId == e.CourseId
                        )
                    )
                    .OrderByDescending(e => e.EnquiryDate)
                    .Take(5)
                    .ToListAsync(),

                // 🆕 Recent students
                RecentCandidates = await _context.Candidates
                    .Include(c => c.Batch)
                    .ThenInclude(b => b!.Course)
                    .Where(c => c.Batch != null && c.Batch.FacultyId == facultyId)
                    .OrderByDescending(c => c.CreatedDate)
                    .Take(5)
                    .ToListAsync(),

                // 📦 Faculty batches list
                Batches = await _context.Batches
                    .Include(b => b.Course)
                    .Where(b => b.FacultyId == facultyId)
                    .OrderByDescending(b => b.CreatedDate)
                    .ToListAsync()
            };

            return View(model);
        }


        // ==========================
        // STUDENT DASHBOARD
        // ==========================
        private async Task<Candidate?> GetLoggedInStudent()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var email = HttpContext.Session.GetString("Email");

            if (userId == null) return null;

            var candidate = await _context.Candidates
                .Include(c => c.Batch).ThenInclude(b => b.Faculty)
                .Include(c => c.Batch).ThenInclude(b => b.Course)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            // Auto-heal old data
            if (candidate == null && !string.IsNullOrEmpty(email))
            {
                candidate = await _context.Candidates
                    .Include(c => c.Batch).ThenInclude(b => b.Faculty)
                    .Include(c => c.Batch).ThenInclude(b => b.Course)
                    .FirstOrDefaultAsync(c => c.Email == email);

                if (candidate != null)
                {
                    candidate.UserId = userId.Value;
                    await _context.SaveChangesAsync();
                }
            }

            return candidate;
        }

        public async Task<IActionResult> StudentDashboard()
        {
            var student = await GetLoggedInStudent();
            if (student == null) return RedirectToAction("PendingApproval", "Account");

            // Attendance %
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

            // Upcoming exams count
            ViewBag.UpcomingExamsCount = await _context.Exams
                .CountAsync(e => e.BatchId == student.BatchId && e.ExamDate >= DateTime.Today);

            return View(student);
        }
        public IActionResult landingpage()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
