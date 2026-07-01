using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;

namespace ZealEducationManager.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Dashboard (optional later)
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> PendingFaculty()
        {
            var pendingFaculty = await _context.Users
                .Where(u => u.Role == "Faculty" && u.ApprovalStatus == "Pending")
                .ToListAsync();

            return View(pendingFaculty);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveFaculty(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.ApprovalStatus = "Approved";
            user.IsActive = true;
            await _context.SaveChangesAsync();

            // Check if profile exists; if not, go to Create. If yes, go to Edit.
            var faculty = await _context.Faculties.FirstOrDefaultAsync(f => f.UserId == id);

            if (faculty == null)
            {
                return RedirectToAction("Create", "Faculty", new { userId = user.UserId });
            }

            return RedirectToAction("Edit", "Faculty", new { id = faculty.FacultyId });
        }

        // POST: Admin/RejectFaculty
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectFaculty(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            // We change status to Rejected so they no longer show in the 'Pending' list
            user.ApprovalStatus = "Rejected";
            user.IsActive = false;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Faculty registration has been rejected.";
            return RedirectToAction(nameof(PendingFaculty));
        }
        public async Task<IActionResult> FacultyList()
        {
            // Only fetch users who have Role = "Faculty"
            var faculties = await _context.Faculties
                .Include(f => f.User) // join with User to get email/username
                .ToListAsync();

            return View(faculties);
        }

       
    }
}
