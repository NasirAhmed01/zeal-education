using ZealEducationManager.Models;

namespace ZealEducationManager.ViewModels
{
    // Base filter for all reports
    public class ReportFilterViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? BatchId { get; set; }
        public int? CourseId { get; set; }
        public string? Status { get; set; }
    }

    // Student Reports ViewModels
    public class StudentReportViewModel
    {
        public List<Candidate> Candidates { get; set; } = new List<Candidate>();
        public string ReportTitle { get; set; } = string.Empty;
        public int TotalCount { get; set; }
        public ReportFilterViewModel Filter { get; set; } = new ReportFilterViewModel();
    }

    public class StudentBatchReportViewModel
    {
        public Batch? Batch { get; set; }
        public List<Candidate> Students { get; set; } = new List<Candidate>();
        public int TotalStudents { get; set; }
        public int ActiveStudents { get; set; }
        public int CompletedStudents { get; set; }
    }

    // Fee/Financial Reports ViewModels
    public class FeeReportViewModel
    {
        public List<FeePaymentSummary> Payments { get; set; } = new List<FeePaymentSummary>();
        public decimal TotalFeesCollected { get; set; }
        public decimal TotalOutstanding { get; set; }
        public decimal TotalDiscount { get; set; }
        public ReportFilterViewModel Filter { get; set; } = new ReportFilterViewModel();
    }

    public class FeePaymentSummary
    {
        public int CandidateId { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string RegistrationNo { get; set; } = string.Empty;
        public string? BatchName { get; set; }
        public decimal TotalFees { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal BalanceAmount { get; set; }
        public decimal Discount { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
    }

    public class FinancialSummaryViewModel
    {
        public decimal TotalFeesCollected { get; set; }
        public decimal TotalFinesCollected { get; set; }
        public decimal TotalOutstanding { get; set; }
        public decimal TotalDiscount { get; set; }
        public int TotalPayments { get; set; }
        public List<MonthlyRevenue> MonthlyRevenues { get; set; } = new List<MonthlyRevenue>();
        public List<CourseRevenue> CourseRevenues { get; set; } = new List<CourseRevenue>();
    }

    public class MonthlyRevenue
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public int PaymentCount { get; set; }
    }

    public class CourseRevenue
    {
        public string CourseName { get; set; } = string.Empty;
        public decimal TotalRevenue { get; set; }
        public int StudentCount { get; set; }
    }

    // Exam Reports ViewModels
    public class ExamReportViewModel
    {
        public Exam? Exam { get; set; }
        public List<ExamResultDetail> Results { get; set; } = new List<ExamResultDetail>();
        public ExamStatistics Statistics { get; set; } = new ExamStatistics();
    }

    public class ExamResultDetail
    {
        public int ResultId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string RegistrationNo { get; set; } = string.Empty;
        public decimal MarksObtained { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal Percentage { get; set; }
        public string? Grade { get; set; }
        public string? Status { get; set; }
    }

    public class ExamStatistics
    {
        public int TotalStudents { get; set; }
        public int PassedStudents { get; set; }
        public int FailedStudents { get; set; }
        public int AbsentStudents { get; set; }
        public decimal PassPercentage { get; set; }
        public decimal AverageMarks { get; set; }
        public decimal HighestMarks { get; set; }
        public decimal LowestMarks { get; set; }
        public string? TopperName { get; set; }
    }

    public class StudentPerformanceViewModel
    {
        public Candidate? Student { get; set; }
        public List<StudentExamResult> ExamResults { get; set; } = new List<StudentExamResult>();
        public decimal OverallPercentage { get; set; }
        public int TotalExams { get; set; }
        public int PassedExams { get; set; }
        public int FailedExams { get; set; }
    }

    public class StudentExamResult
    {
        public string ExamName { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; }
        public decimal MarksObtained { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal Percentage { get; set; }
        public string? Grade { get; set; }
        public string? Status { get; set; }
    }

    // Batch Reports ViewModels
    public class BatchReportViewModel
    {
        public List<BatchSummary> Batches { get; set; } = new List<BatchSummary>();
        public string ReportTitle { get; set; } = string.Empty;
        public int TotalBatches { get; set; }
    }

    public class BatchSummary
    {
        public int BatchId { get; set; }
        public string BatchCode { get; set; } = string.Empty;
        public string BatchName { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string? FacultyName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxStudents { get; set; }
        public int CurrentStrength { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal OccupancyPercentage { get; set; }
    }

    // Outstanding Payment Report
    public class OutstandingPaymentViewModel
    {
        public List<OutstandingPayment> OutstandingPayments { get; set; } = new List<OutstandingPayment>();
        public decimal TotalOutstanding { get; set; }
        public int TotalCandidates { get; set; }
    }

    public class OutstandingPayment
    {
        public string CandidateName { get; set; } = string.Empty;
        public string RegistrationNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? BatchName { get; set; }
        public decimal TotalFees { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal BalanceAmount { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public int DaysOverdue { get; set; }
    }

    // Fine Report
    public class FineReportViewModel
    {
        public List<FineDetail> Fines { get; set; } = new List<FineDetail>();
        public decimal TotalFines { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalUnpaid { get; set; }
    }

    public class FineDetail
    {
        public string CandidateName { get; set; } = string.Empty;
        public string RegistrationNo { get; set; } = string.Empty;
        public decimal FineAmount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime FineDate { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}
