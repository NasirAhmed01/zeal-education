using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe.Checkout;
using ZealEducationManager.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===========================
        // STUDENT SIDE: Wallet & Fines
        // ===========================
        public async Task<IActionResult> MyFees()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var student = await _context.Candidates
                .Include(c => c.Batch).ThenInclude(b => b.Course)
                .Include(c => c.FeePayments)
                .Include(c => c.Fines)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCheckoutSession(decimal amount, string type, int? fineId = null)
        {
            var domain = $"{Request.Scheme}://{Request.Host}";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = (long)(amount * 100), // Stripe expects cents
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"{type} Payment - Zeal Education",
                                Description = type == "Fine" ? "Academic Fine Payment" : "Course Tuition Fee",
                            },
                        },
                        Quantity = 1,
                    },
                },
                Mode = "payment",
                SuccessUrl = domain + $"/Payments/Success?amount={amount}&type={type}&fineId={fineId}",
                CancelUrl = domain + "/Payments/MyFees",
            };

            var service = new SessionService();
            Session session = service.Create(options);

            return Redirect(session.Url);
        }

        public async Task<IActionResult> Success(decimal amount, string type, int? fineId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var student = await _context.Candidates
                .Include(c => c.Batch).ThenInclude(b => b.Course)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (student != null)
            {
                if (type == "Tuition")
                {
                    var payment = new FeePayment
                    {
                        CandidateId = student.CandidateId,
                        AmountPaid = amount,
                        PaymentDate = DateTime.Now,

                        // --- THE FIX IS HERE ---
                        // Change "Stripe" to "Card" because your Database 
                        // already has a rule allowing "Card".
                        PaymentMode = "Card",

                        TransactionId = "STR_" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                        TotalFees = student.Batch?.Course?.CourseFees ?? 0,
                        BalanceAmount = (student.Batch?.Course?.CourseFees ?? 0) - (student.FeePayments?.Sum(f => f.AmountPaid) ?? 0) - amount
                    };
                    _context.FeePayments.Add(payment);
                }
                else if (type == "Fine" && fineId.HasValue)
                {
                    var fine = await _context.Fines.FindAsync(fineId.Value);
                    if (fine != null)
                    {
                        fine.IsPaid = true;
                        fine.PaymentDate = DateTime.Now;
                    }
                }

                // This line will no longer crash because "Card" passes the DB check!
                await _context.SaveChangesAsync();
            }

            ViewBag.Amount = amount;
            return View();
        }

        // ===========================
        // ADMIN SIDE: Revenue Tracking
        // ===========================
        public async Task<IActionResult> AdminFeePanel()
        {
            var payments = await _context.FeePayments
                .Include(p => p.Candidate)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            ViewBag.TotalRevenue = payments.Sum(p => p.AmountPaid);
            return View(payments);
        }
    }
}