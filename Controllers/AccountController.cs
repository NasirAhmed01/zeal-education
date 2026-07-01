using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using ZealEducationManager.Data;
using ZealEducationManager.Models;
using ZealEducationManager.ViewModels;

namespace ZealEducationManager.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // 1️⃣ Get user
            var user = await _context.Users
                .SingleOrDefaultAsync(u => u.Email == model.Email);

            // 2️⃣ Auth check
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password ?? "", user.PasswordHash ?? ""))
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }

            // 3️⃣ Status checks
            if (!user.IsActive)
            {
                ModelState.AddModelError("", "Your account is inactive. Please contact admin.");
                return View(model);
            }

            if (user.Role == "Faculty" && (user.ApprovalStatus ?? "Pending") != "Approved")
            {
                ModelState.AddModelError("", "Your faculty account is pending approval.");
                return View(model);
            }

            // 4️⃣ Student check & auto-heal
            if (user.Role == "Student")
            {
                var candidate = await _context.Candidates
                    .FirstOrDefaultAsync(c => c.UserId == user.UserId);

                if (candidate != null)
                {
                    HttpContext.Session.SetInt32("CandidateId", candidate.CandidateId);
                }
                if (candidate == null)
                {
                    candidate = await _context.Candidates
                        .FirstOrDefaultAsync(c => c.Email == user.Email);

                    if (candidate == null)
                    {
                        ModelState.AddModelError("", "Your Student account is not register.");
                        return View(model);
                    }

                    // Auto-fix
                    candidate.UserId = user.UserId;
                    await _context.SaveChangesAsync();
                }



                if (candidate.Status != "Active")
                {
                    return RedirectToAction("PendingApproval", "Account");
                }
            }

            // 5️⃣ Update Last Login
            user.LastLoginDate = DateTime.Now;
            await _context.SaveChangesAsync();

            // 6️⃣ Set Session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Username", user.Username ?? "");
            HttpContext.Session.SetString("Email", user.Email ?? "");
            HttpContext.Session.SetString("Role", user.Role ?? "Student");
            HttpContext.Session.SetString("ProfileImage", user.ProfileImage ?? "/uploads/users/default.png");

            // 7️⃣ Redirect by role
            return user.Role switch
            {
                "Admin" => RedirectToAction("Index", "Home"),
                "Faculty" => RedirectToAction("FacultyDashboard", "Home"),
                "Student" => RedirectToAction("StudentDashboard", "Home"),
                _ => RedirectToAction("Index", "Home")
            };
        }



        public IActionResult PendingApproval()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login");

            return View();
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Logged out successfully!";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.Courses = new SelectList(_context.Courses.Where(c => c.IsActive), "CourseId", "CourseName");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email already exists");
                return View(model);
            }

            // ================= PROFILE IMAGE =================
            string imagePath = "/uploads/users/default.png";

            if (model.ProfileImage != null)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/users");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(model.ProfileImage.FileName);
                using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                await model.ProfileImage.CopyToAsync(stream);

                imagePath = "/uploads/users/" + fileName;
            }

            // ================= USER =================
            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role,
                ProfileImage = imagePath,
                IsActive = model.Role != "Faculty",
                ApprovalStatus = model.Role == "Faculty" ? "Pending" : "Approved",
                CreatedDate = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // ================= FACULTY =================
            if (model.Role == "Faculty")
            {
                // 1. Get the highest existing numeric part
                int nextNumber = 1;

                var lastFaculty = await _context.Faculties
                    .OrderByDescending(f => f.FacultyId) // or use FacultyCode if codes may not be sequential
                    .FirstOrDefaultAsync();

                if (lastFaculty != null && lastFaculty.FacultyCode.Length > 3)
                {
                    string numberPart = lastFaculty.FacultyCode.Substring(3); // Skip "FAC"
                    if (int.TryParse(numberPart, out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }

                // 2. Build the new FacultyCode with leading zeros
                string facultyCode = "FAC" + nextNumber.ToString("D3"); // FAC001, FAC045, FAC120



                var faculty = new Faculty
                {
                    UserId = user.UserId,
                    FacultyCode = facultyCode,
                    FirstName = model.FirstName ?? "",
                    LastName = model.LastName ?? "",
                    Email = model.Email,
                    Phone = model.Phone,
                    Salary = 0,
                    Qualification = model.Qualification,
                    Specialization = model.Specialization,
                    JoiningDate = model.JoiningDate ?? DateTime.Now,
                    IsActive = false
                };

                _context.Faculties.Add(faculty);
                await _context.SaveChangesAsync();
            }

            // ================= STUDENT =================
            if (model.Role == "Student")
            {
                // 1. Generate the next EnquiryNo
                int nextNumber = 1;

                var lastEnquiry = await _context.Enquiries
                    .OrderByDescending(e => e.EnquiryId)
                    .FirstOrDefaultAsync();

                if (lastEnquiry != null && lastEnquiry.EnquiryNo.Length > 3)
                {
                    string numberPart = lastEnquiry.EnquiryNo.Substring(3); // skip "ENQ"
                    if (int.TryParse(numberPart, out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }

                // 2. Build the new EnquiryNo with leading zeros
                string enquiryNo = "ENQ" + nextNumber.ToString("D3"); // ENQ001, ENQ045, ENQ120

                // 3. Create an Enquiry directly from registration
                var enquiry = new Enquiry
                {
                    EnquiryNo = enquiryNo, // <--- assign it here
                    FirstName = model.StudentFirstName ?? "",
                    LastName = model.StudentLastName ?? "",
                    Phone = model.StudentPhone ?? "",
                    Email = model.Email,
                    CourseId = model.EnrollmentCourseId,
                    Status = "New",
                    EnquiryDate = DateTime.Now,
                    CreatedDate = DateTime.Now
                };

                _context.Enquiries.Add(enquiry);
                await _context.SaveChangesAsync();
            }


            TempData["SuccessMessage"] = "Registration successful. Please login.";
            return RedirectToAction("Login");
        }




        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            int id = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (id == 0) return RedirectToAction("Login");

            var user = await _context.Users.FindAsync(id);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(Models.User model, IFormFile? ProfileImage)
        {
            var user = await _context.Users.FindAsync(model.UserId);
            if (user == null) return NotFound();

            user.Username = model.Username;
            user.Email = model.Email;

            if (ProfileImage != null)
            {
                string path = Path.Combine("wwwroot/uploads/users",
                    Guid.NewGuid() + Path.GetExtension(ProfileImage.FileName));

                using var stream = new FileStream(path, FileMode.Create);
                await ProfileImage.CopyToAsync(stream);

                user.ProfileImage = "/" + path.Replace("wwwroot/", "");
                HttpContext.Session.SetString("ProfileImage", user.ProfileImage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("EditProfile");
        }
    }
}
