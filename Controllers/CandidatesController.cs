using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    public class CandidatesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CandidatesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===========================
        // INDEX
        // ===========================
        public async Task<IActionResult> Index(string searchString)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var candidates = _context.Candidates
                .Include(c => c.Batch)
                .Where(c => c.IsActive);

            if (!string.IsNullOrEmpty(searchString))
            {
                candidates = candidates.Where(c =>
                    c.FirstName.Contains(searchString) ||
                    c.LastName.Contains(searchString) ||
                    c.RegistrationNo.Contains(searchString));
            }

            return View(await candidates.OrderByDescending(c => c.CreatedDate).ToListAsync());
        }

        // ===========================
        // DETAILS
        // ===========================
        public async Task<IActionResult> Details(int id)
        {
            var candidate = await _context.Candidates
                .Include(c => c.Batch)
                .FirstOrDefaultAsync(c => c.CandidateId == id);

            if (candidate == null)
                return NotFound();

            return View(candidate);
        }

        // ===========================
        // DELETE (SOFT)
        // ===========================
        public async Task<IActionResult> Delete(int id)
        {
            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate == null)
                return NotFound();

            candidate.IsActive = false;
            candidate.Status = "Discontinued";

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Candidate removed successfully";

            return RedirectToAction(nameof(Index));
        }


        // ===========================
        // EDIT
        // ===========================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var candidate = await _context.Candidates
                .Include(c => c.Batch)
                .FirstOrDefaultAsync(c => c.CandidateId == id);

            if (candidate == null)
                return NotFound();

            // Pass Batches dropdown (remove IsActive filter if Batch has no IsActive)
            ViewBag.Batches = new SelectList(await _context.Batches
                .OrderBy(b => b.BatchName)
                .ToListAsync(), "BatchId", "BatchName", candidate.BatchId);

            return View(candidate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Candidate model)
        {
            if (id != model.CandidateId)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Batches = new SelectList(await _context.Batches
                    .OrderBy(b => b.BatchName)
                    .ToListAsync(), "BatchId", "BatchName", model.BatchId);

                return View(model);
            }

            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate == null)
                return NotFound();

            // Optional: check if RegistrationNo changed and already exists
            if (await _context.Candidates.AnyAsync(c => c.RegistrationNo == model.RegistrationNo && c.CandidateId != id))
            {
                ModelState.AddModelError("RegistrationNo", "Registration number already exists");
                ViewBag.Batches = new SelectList(await _context.Batches
                    .OrderBy(b => b.BatchName)
                    .ToListAsync(), "BatchId", "BatchName", model.BatchId);
                return View(model);
            }

            // Optional: update batch strength if batch changed
            var oldCandidate = await _context.Candidates.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CandidateId == id);

            if (oldCandidate?.BatchId != model.BatchId)
            {
                if (oldCandidate?.BatchId != null)
                {
                    var oldBatch = await _context.Batches.FindAsync(oldCandidate.BatchId);
                    if (oldBatch != null) oldBatch.CurrentStrength--;
                }

                if (model.BatchId != null)
                {
                    var newBatch = await _context.Batches.FindAsync(model.BatchId);
                    if (newBatch != null) newBatch.CurrentStrength++;
                }
            }

            // Update candidate fields
            candidate.FirstName = model.FirstName;
            candidate.LastName = model.LastName;
            candidate.Phone = model.Phone;
            candidate.Email = model.Email;
            candidate.BatchId = model.BatchId;
            candidate.Status = model.Status;
            candidate.DateOfJoining = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Candidate updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Optional helper
        private bool CandidateExists(int id)
        {
            return _context.Candidates.Any(c => c.CandidateId == id);
        }
    }
}
