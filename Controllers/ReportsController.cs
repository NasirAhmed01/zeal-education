using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.ViewModels;

namespace ZealEducationManager.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Reports Dashboard/Menu
        public async Task<IActionResult> Index()
        {
            // 1. Session Check
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            try
            {
                // 2. Fetch Academic Stats (Direct queries avoid TypeLoad issues)
                ViewBag.TotalStudents = await _context.Candidates.CountAsync();

                int totalExams = await _context.ExamResults.CountAsync();
                int passCount = await _context.ExamResults.CountAsync(r => r.Status == "Pass");

                ViewBag.PassRate = totalExams > 0 ? (passCount * 100.0 / totalExams) : 0;

                // 3. Financial Stats - Use simple sum queries
                ViewBag.Revenue = await _context.FeePayments.SumAsync(p => p.AmountPaid);
                ViewBag.Outstanding = await _context.FeePayments.SumAsync(p => p.BalanceAmount);
            }
            catch (Exception)
            {
                // Fallback values if DB is empty to prevent view crash
                ViewBag.TotalStudents = 0;
                ViewBag.PassRate = 0;
                ViewBag.Revenue = 0;
                ViewBag.Outstanding = 0;
            }

            return View();
        }
        #region Student Reports

        // 1. Students Month-wise/Year-wise Report
        public async Task<IActionResult> StudentsByPeriod(int? month, int? year)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var currentYear = DateTime.Now.Year;
            var currentMonth = DateTime.Now.Month;

            var query = _context.Candidates
                .Include(c => c.Batch)
                .ThenInclude(b => b!.Course)
                .Where(c => c.IsActive);

            // Apply filters
            if (year.HasValue)
            {
                query = query.Where(c => c.DateOfJoining.Year == year.Value);
            }

            if (month.HasValue && year.HasValue)
            {
                query = query.Where(c => c.DateOfJoining.Month == month.Value);
            }

            var candidates = await query.OrderByDescending(c => c.DateOfJoining).ToListAsync();

            var viewModel = new StudentReportViewModel
            {
                Candidates = candidates,
                ReportTitle = month.HasValue && year.HasValue 
                    ? $"Students Registered in {new DateTime(year.Value, month.Value, 1):MMMM yyyy}"
                    : year.HasValue 
                        ? $"Students Registered in {year.Value}"
                        : "All Students by Registration Date",
                TotalCount = candidates.Count,
                Filter = new ReportFilterViewModel
                {
                    StartDate = month.HasValue && year.HasValue 
                        ? new DateTime(year.Value, month.Value, 1) 
                        : null
                }
            };

            // Pass filter data to view
            ViewBag.Years = Enumerable.Range(currentYear - 5, 6).Select(y => new SelectListItem 
            { 
                Value = y.ToString(), 
                Text = y.ToString(),
                Selected = y == (year ?? currentYear)
            }).ToList();

            ViewBag.Months = Enumerable.Range(1, 12).Select(m => new SelectListItem
            {
                Value = m.ToString(),
                Text = new DateTime(2000, m, 1).ToString("MMMM"),
                Selected = m == month
            }).ToList();

            return View(viewModel);
        }

        // 2. Completed vs Currently Enrolled Students
        public async Task<IActionResult> StudentsByStatus()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var candidates = await _context.Candidates
                .Include(c => c.Batch)
                .ThenInclude(b => b!.Course)
                .OrderBy(c => c.Status)
                .ThenBy(c => c.FirstName)
                .ToListAsync();

            var viewModel = new StudentReportViewModel
            {
                Candidates = candidates,
                ReportTitle = "Students by Status (Completed vs Currently Enrolled)",
                TotalCount = candidates.Count
            };

            // Statistics for view
            ViewBag.ActiveCount = candidates.Count(c => c.Status == "Active");
            ViewBag.CompletedCount = candidates.Count(c => c.Status == "Completed");
            ViewBag.BreakCount = candidates.Count(c => c.Status == "Break");
            ViewBag.DiscontinuedCount = candidates.Count(c => c.Status == "Discontinued");

            return View(viewModel);
        }

        // 3. Students Batch-wise Report
        public async Task<IActionResult> StudentsByBatch(int? batchId)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var batches = await _context.Batches
                .Include(b => b.Course)
                .Include(b => b.Faculty)
                .Include(b => b.Candidates)
                .OrderByDescending(b => b.StartDate)
                .ToListAsync();

            ViewBag.Batches = new SelectList(batches, "BatchId", "BatchName", batchId);

            if (batchId.HasValue)
            {
                var batch = await _context.Batches
                    .Include(b => b.Course)
                    .Include(b => b.Faculty)
                    .Include(b => b.Candidates)
                    .FirstOrDefaultAsync(b => b.BatchId == batchId.Value);

                if (batch != null)
                {
                    var viewModel = new StudentBatchReportViewModel
                    {
                        Batch = batch,
                        Students = batch.Candidates.ToList(),
                        TotalStudents = batch.Candidates.Count,
                        ActiveStudents = batch.Candidates.Count(c => c.Status == "Active"),
                        CompletedStudents = batch.Candidates.Count(c => c.Status == "Completed")
                    };

                    return View(viewModel);
                }
            }

            return View(new StudentBatchReportViewModel());
        }

        // 4. Fee Payments Report
        public async Task<IActionResult> FeePayments(DateTime? startDate, DateTime? endDate, int? courseId)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var query = _context.FeePayments
                .Include(fp => fp.Candidate)
                .ThenInclude(c => c!.Batch)
                .ThenInclude(b => b!.Course)
                .AsQueryable();

            // Apply date filters
            if (startDate.HasValue)
                query = query.Where(fp => fp.PaymentDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(fp => fp.PaymentDate <= endDate.Value);

            var payments = await query.ToListAsync();

            // Group by candidate to get summary
            var paymentSummaries = payments
                .GroupBy(fp => fp.CandidateId)
                .Select(g => new FeePaymentSummary
                {
                    CandidateId = g.Key,
                    CandidateName = g.First().Candidate!.FullName,
                    RegistrationNo = g.First().Candidate!.RegistrationNo,
                    BatchName = g.First().Candidate!.Batch?.BatchName,
                    TotalFees = g.Sum(fp => fp.TotalFees),
                    AmountPaid = g.Sum(fp => fp.AmountPaid),
                    BalanceAmount = g.Sum(fp => fp.BalanceAmount),
                    Discount = g.Sum(fp => fp.Discount),
                    LastPaymentDate = g.Max(fp => fp.PaymentDate),
                    PaymentStatus = g.Sum(fp => fp.BalanceAmount) > 0 ? "Pending" : "Paid"
                })
                .ToList();

            var viewModel = new FeeReportViewModel
            {
                Payments = paymentSummaries,
                TotalFeesCollected = paymentSummaries.Sum(p => p.AmountPaid),
                TotalOutstanding = paymentSummaries.Sum(p => p.BalanceAmount),
                TotalDiscount = paymentSummaries.Sum(p => p.Discount),
                Filter = new ReportFilterViewModel
                {
                    StartDate = startDate,
                    EndDate = endDate,
                    CourseId = courseId
                }
            };

            // Pass courses for filter
            ViewBag.Courses = new SelectList(
                await _context.Courses.Where(c => c.IsActive).ToListAsync(),
                "CourseId",
                "CourseName",
                courseId
            );

            return View(viewModel);
        }

        #endregion

        #region Financial Reports

        // 5. Financial Summary Report
        public async Task<IActionResult> FinancialSummary(int? year)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var selectedYear = year ?? DateTime.Now.Year;

            // Get all payments for the year
            var payments = await _context.FeePayments
                .Include(fp => fp.Candidate)
                .ThenInclude(c => c!.Batch)
                .ThenInclude(b => b!.Course)
                .Where(fp => fp.PaymentDate.Year == selectedYear)
                .ToListAsync();

            // Get all fines for the year
            var fines = await _context.Fines
                .Where(f => f.FineDate.Year == selectedYear)
                .ToListAsync();

            // Monthly revenue calculation
            var monthlyRevenues = payments
                .GroupBy(p => p.PaymentDate.Month)
                .Select(g => new MonthlyRevenue
                {
                    Year = selectedYear,
                    Month = g.Key,
                    MonthName = new DateTime(selectedYear, g.Key, 1).ToString("MMMM"),
                    TotalAmount = g.Sum(p => p.AmountPaid),
                    PaymentCount = g.Count()
                })
                .OrderBy(mr => mr.Month)
                .ToList();

            // Course-wise revenue
            var courseRevenues = payments
                .Where(p => p.Candidate != null && p.Candidate.Batch != null && p.Candidate.Batch.Course != null)
                .GroupBy(p => p.Candidate!.Batch!.Course!.CourseName)
                .Select(g => new CourseRevenue
                {
                    CourseName = g.Key,
                    TotalRevenue = g.Sum(p => p.AmountPaid),
                    StudentCount = g.Select(p => p.CandidateId).Distinct().Count()
                })
                .OrderByDescending(cr => cr.TotalRevenue)
                .ToList();

            var viewModel = new FinancialSummaryViewModel
            {
                TotalFeesCollected = payments.Sum(p => p.AmountPaid),
                TotalFinesCollected = fines.Where(f => f.IsPaid).Sum(f => f.FineAmount),
                TotalOutstanding = payments.Sum(p => p.BalanceAmount),
                TotalDiscount = payments.Sum(p => p.Discount),
                TotalPayments = payments.Count,
                MonthlyRevenues = monthlyRevenues,
                CourseRevenues = courseRevenues
            };

            // Pass years for filter
            var currentYear = DateTime.Now.Year;
            ViewBag.Years = Enumerable.Range(currentYear - 5, 6)
                .Select(y => new SelectListItem
                {
                    Value = y.ToString(),
                    Text = y.ToString(),
                    Selected = y == selectedYear
                })
                .ToList();

            return View(viewModel);
        }

        // 6. Outstanding Payments Report
        public async Task<IActionResult> OutstandingPayments()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            // Get all candidates with outstanding payments
            var paymentsWithBalance = await _context.FeePayments
                .Include(fp => fp.Candidate)
                .ThenInclude(c => c!.Batch)
                .Where(fp => fp.BalanceAmount > 0)
                .ToListAsync();

            var outstandingPayments = paymentsWithBalance
                .GroupBy(fp => fp.CandidateId)
                .Select(g => new OutstandingPayment
                {
                    CandidateName = g.First().Candidate!.FullName,
                    RegistrationNo = g.First().Candidate!.RegistrationNo,
                    Email = g.First().Candidate!.Email,
                    Phone = g.First().Candidate!.Phone,
                    BatchName = g.First().Candidate!.Batch?.BatchName,
                    TotalFees = g.Sum(fp => fp.TotalFees),
                    AmountPaid = g.Sum(fp => fp.AmountPaid),
                    BalanceAmount = g.Sum(fp => fp.BalanceAmount),
                    LastPaymentDate = g.Max(fp => fp.PaymentDate),
                    DaysOverdue = g.Any()
                        ? (DateTime.Now - g.Max(fp => fp.PaymentDate)).Days
                        : 0
                })
                .OrderByDescending(op => op.BalanceAmount)
                .ToList();

            var viewModel = new OutstandingPaymentViewModel
            {
                OutstandingPayments = outstandingPayments,
                TotalOutstanding = outstandingPayments.Sum(op => op.BalanceAmount),
                TotalCandidates = outstandingPayments.Count
            };

            return View(viewModel);
        }

        // 7. Fine Collection Report
        public async Task<IActionResult> FineReport(bool? isPaid)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var query = _context.Fines
                .Include(f => f.Candidate)
                .AsQueryable();

            if (isPaid.HasValue)
                query = query.Where(f => f.IsPaid == isPaid.Value);

            var fines = await query
                .OrderByDescending(f => f.FineDate)
                .ToListAsync();

            var fineDetails = fines.Select(f => new FineDetail
            {
                CandidateName = f.Candidate!.FullName,
                RegistrationNo = f.Candidate!.RegistrationNo,
                FineAmount = f.FineAmount,
                Reason = f.Reason,
                FineDate = f.FineDate,
                IsPaid = f.IsPaid,
                PaymentDate = f.PaymentDate
            }).ToList();

            var viewModel = new FineReportViewModel
            {
                Fines = fineDetails,
                TotalFines = fineDetails.Sum(f => f.FineAmount),
                TotalPaid = fineDetails.Where(f => f.IsPaid).Sum(f => f.FineAmount),
                TotalUnpaid = fineDetails.Where(f => !f.IsPaid).Sum(f => f.FineAmount)
            };

            ViewBag.IsPaidFilter = isPaid;

            return View(viewModel);
        }

        #endregion

        #region Batch Reports

        // 8. Batch Status Report (Starting/Ending Batches)
        public async Task<IActionResult> BatchStatus(string? status)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var query = _context.Batches
                .Include(b => b.Course)
                .Include(b => b.Faculty)
                .Include(b => b.Candidates)
                .AsQueryable();

            string reportTitle = "All Batches";

            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Starting")
                {
                    // Batches starting in next 30 days
                    var futureDate = DateTime.Now.AddDays(30);
                    query = query.Where(b => b.StartDate >= DateTime.Now && b.StartDate <= futureDate);
                    reportTitle = "Starting Batches (Next 30 Days)";
                }
                else if (status == "Ending")
                {
                    // Batches ending in next 30 days
                    var futureDate = DateTime.Now.AddDays(30);
                    query = query.Where(b => b.EndDate.HasValue && b.EndDate >= DateTime.Now && b.EndDate <= futureDate);
                    reportTitle = "Ending Batches (Next 30 Days)";
                }
                else
                {
                    query = query.Where(b => b.Status == status);
                    reportTitle = $"{status} Batches";
                }
            }

            var batches = await query.OrderBy(b => b.StartDate).ToListAsync();

            var batchSummaries = batches.Select(b => new BatchSummary
            {
                BatchId = b.BatchId,
                BatchCode = b.BatchCode,
                BatchName = b.BatchName,
                CourseName = b.Course?.CourseName ?? "N/A",
                FacultyName = b.Faculty?.FullName,
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                MaxStudents = b.MaxStudents,
                CurrentStrength = b.Candidates.Count,
                Status = b.Status,
                OccupancyPercentage = b.MaxStudents > 0 
                    ? Math.Round((decimal)b.Candidates.Count / b.MaxStudents * 100, 2) 
                    : 0
            }).ToList();

            var viewModel = new BatchReportViewModel
            {
                Batches = batchSummaries,
                ReportTitle = reportTitle,
                TotalBatches = batchSummaries.Count
            };

            ViewBag.StatusFilter = status;

            return View(viewModel);
        }

        #endregion

        #region Exam Reports

        // 9. Exam Performance Report (Exam-wise)
        public async Task<IActionResult> ExamPerformance(int? examId)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var exams = await _context.Exams
                .Include(e => e.Course)
                .Include(e => e.Batch)
                .Where(e => e.Status == "Completed")
                .OrderByDescending(e => e.ExamDate)
                .ToListAsync();

            ViewBag.Exams = new SelectList(exams, "ExamId", "ExamName", examId);

            if (examId.HasValue)
            {
                var exam = await _context.Exams
                    .Include(e => e.Course)
                    .Include(e => e.Batch)
                    .Include(e => e.ExamResults)
                    .ThenInclude(er => er.Candidate)
                    .FirstOrDefaultAsync(e => e.ExamId == examId.Value);

                if (exam != null && exam.ExamResults.Any())
                {
                    var results = exam.ExamResults.Select(er => new ExamResultDetail
                    {
                        ResultId = er.ResultId,
                        StudentName = er.Candidate!.FullName,
                        RegistrationNo = er.Candidate!.RegistrationNo,
                        MarksObtained = er.MarksObtained,
                        TotalMarks = exam.TotalMarks,
                        Percentage = exam.TotalMarks > 0 
                            ? Math.Round((er.MarksObtained / exam.TotalMarks) * 100, 2) 
                            : 0,
                        Grade = er.Grade,
                        Status = er.Status
                    }).OrderByDescending(r => r.MarksObtained).ToList();

                    var passedResults = results.Where(r => r.Status == "Pass").ToList();
                    var failedResults = results.Where(r => r.Status == "Fail").ToList();
                    var absentResults = results.Where(r => r.Status == "Absent").ToList();

                    var statistics = new ExamStatistics
                    {
                        TotalStudents = results.Count,
                        PassedStudents = passedResults.Count,
                        FailedStudents = failedResults.Count,
                        AbsentStudents = absentResults.Count,
                        PassPercentage = results.Count > 0 
                            ? Math.Round((decimal)passedResults.Count / results.Count * 100, 2) 
                            : 0,
                        AverageMarks = results.Count > 0 
                            ? Math.Round(results.Where(r => r.Status != "Absent").Average(r => r.MarksObtained), 2) 
                            : 0,
                        HighestMarks = results.Any() ? results.Max(r => r.MarksObtained) : 0,
                        LowestMarks = results.Where(r => r.Status != "Absent").Any() 
                            ? results.Where(r => r.Status != "Absent").Min(r => r.MarksObtained) 
                            : 0,
                        TopperName = results.FirstOrDefault()?.StudentName
                    };

                    var viewModel = new ExamReportViewModel
                    {
                        Exam = exam,
                        Results = results,
                        Statistics = statistics
                    };

                    return View(viewModel);
                }
            }

            return View(new ExamReportViewModel());
        }

        // 10. Student Performance Report (Student-wise)
        public async Task<IActionResult> StudentPerformance(int? candidateId)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var candidates = await _context.Candidates
                .Where(c => c.IsActive)
                .OrderBy(c => c.FirstName)
                .ToListAsync();

            ViewBag.Candidates = new SelectList(candidates, "CandidateId", "FullName", candidateId);

            if (candidateId.HasValue)
            {
                var student = await _context.Candidates
                    .Include(c => c.Batch)
                    .ThenInclude(b => b!.Course)
                    .Include(c => c.ExamResults)
                    .ThenInclude(er => er.Exam)
                    .FirstOrDefaultAsync(c => c.CandidateId == candidateId.Value);

                if (student != null && student.ExamResults.Any())
                {
                    var examResults = student.ExamResults.Select(er => new StudentExamResult
                    {
                        ExamName = er.Exam!.ExamName,
                        ExamDate = er.Exam.ExamDate,
                        MarksObtained = er.MarksObtained,
                        TotalMarks = er.Exam.TotalMarks,
                        Percentage = er.Exam.TotalMarks > 0 
                            ? Math.Round((er.MarksObtained / er.Exam.TotalMarks) * 100, 2) 
                            : 0,
                        Grade = er.Grade,
                        Status = er.Status
                    }).OrderByDescending(r => r.ExamDate).ToList();

                    var viewModel = new StudentPerformanceViewModel
                    {
                        Student = student,
                        ExamResults = examResults,
                        TotalExams = examResults.Count,
                        PassedExams = examResults.Count(r => r.Status == "Pass"),
                        FailedExams = examResults.Count(r => r.Status == "Fail"),
                        OverallPercentage = examResults.Any() 
                            ? Math.Round(examResults.Average(r => r.Percentage), 2) 
                            : 0
                    };

                    return View(viewModel);
                }
            }

            return View(new StudentPerformanceViewModel());
        }

        #endregion
    }
}
