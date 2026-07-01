using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    public class EnquiriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnquiriesController(ApplicationDbContext context)
        {
            _context = context;
        }
        // ===========================
        // INDEX
        // ===========================
        public async Task<IActionResult> Index(string searchString, string statusFilter)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var enquiries = _context.Enquiries
                .Include(e => e.Course)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                enquiries = enquiries.Where(e =>
                    e.FirstName.Contains(searchString) ||
                    e.LastName.Contains(searchString) ||
                    e.Email.Contains(searchString) ||
                    e.Phone.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(statusFilter))
                enquiries = enquiries.Where(e => e.Status == statusFilter);

            return View(await enquiries.OrderByDescending(e => e.EnquiryDate).ToListAsync());
        }

        // ===========================


        // ===========================
        // APPROVE (GET)
        // ===========================
        public async Task<IActionResult> Approve(int id)
        {
            var enquiry = await _context.Enquiries
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.EnquiryId == id);

            if (enquiry == null)
                return NotFound();

            ViewBag.Batches = new SelectList(
                _context.Batches.Where(b => b.Status == "Active"),
                "BatchId",
                "BatchName"
            );

            return View(enquiry);
        }

        // ===========================
        // APPROVE (POST)
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int enquiryId, int batchId)
        {
            var enquiry = await _context.Enquiries
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.EnquiryId == enquiryId);

            if (enquiry == null)
                return NotFound();

            if (enquiry.Status == "Converted")
            {
                TempData["ErrorMessage"] = "This enquiry is already converted.";
                return RedirectToAction(nameof(Index));
            }

            var candidate = new Candidate
            {
                FirstName = enquiry.FirstName,
                LastName = enquiry.LastName,
                Email = enquiry.Email,
                Phone = enquiry.Phone,
                BatchId = batchId,
                RegistrationNo = $"REG{DateTime.Now:yyMMddHHmmss}", // ? FIXED
                CreatedDate = DateTime.Now,
                Status = "Active",
                IsActive = true
            };

            _context.Candidates.Add(candidate);

            enquiry.Status = "Converted";

            // Update batch strength
            var batch = await _context.Batches.FindAsync(batchId);
            if (batch != null)
            {
                batch.CurrentStrength++;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Enquiry approved and candidate created successfully.";
            return RedirectToAction("Index", "Candidates");
        }
        // GET: Enquiries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enquiry = await _context.Enquiries
                .Include(e => e.Course)
                .FirstOrDefaultAsync(m => m.EnquiryId == id);

            if (enquiry == null)
            {
                return NotFound();
            }

            return View(enquiry);
        }

        // GET: Enquiries/Create
        public IActionResult Create()
        {
            ViewBag.Courses = new SelectList(_context.Courses.Where(c => c.IsActive), "CourseId", "CourseName");
            return View();
        }

        // POST: Enquiries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Enquiry enquiry)
        {
            if (ModelState.IsValid)
            {
                enquiry.EnquiryDate = DateTime.Now;
                enquiry.Status = "New";
                _context.Add(enquiry);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Enquiry added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName", enquiry.CourseId);
            return View(enquiry);
        }

        // GET: Enquiries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enquiry = await _context.Enquiries.FindAsync(id);
            if (enquiry == null)
            {
                return NotFound();
            }

            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName", enquiry.CourseId);
            return View(enquiry);
        }

        // POST: Enquiries/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Enquiry enquiry)
        {
            if (id != enquiry.EnquiryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(enquiry);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Enquiry updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EnquiryExists(enquiry.EnquiryId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName", enquiry.CourseId);
            return View(enquiry);
        }

        // GET: Enquiries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enquiry = await _context.Enquiries
                .Include(e => e.Course)
                .FirstOrDefaultAsync(m => m.EnquiryId == id);

            if (enquiry == null)
            {
                return NotFound();
            }

            return View(enquiry);
        }

        // POST: Enquiries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var enquiry = await _context.Enquiries.FindAsync(id);
            if (enquiry != null)
            {
                _context.Enquiries.Remove(enquiry);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Enquiry deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EnquiryExists(int id)
        {
            return _context.Enquiries.Any(e => e.EnquiryId == id);
        }
    }
}