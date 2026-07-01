using ZealEducationManager.Models;

namespace ZealEducationManager.ViewModels
{
    public class StudentDashboardViewModel
    {
        public Candidate Student { get; set; } = null!;
        public List<ExamResult> ExamResults { get; set; } = new();
        public List<FeePayment> FeePayments { get; set; } = new();
        public int TotalExams { get; set; }
        public int PassedExams { get; set; }
        public decimal PendingPayments { get; set; }
    }
}