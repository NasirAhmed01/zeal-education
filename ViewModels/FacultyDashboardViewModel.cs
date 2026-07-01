using ZealEducationManager.Models;

namespace ZealEducationManager.ViewModels
{
    public class FacultyDashboardViewModel
    {
        public Faculty Faculty { get; set; }

        public int TotalBatches { get; set; }
        public int TotalStudents { get; set; }
        public int TotalCandidates { get; set; }
        public int TotalCourses { get; set; }
        public int ActiveBatches { get; set; }
        public int PendingEnquiries { get; set; }

        public List<Exam> UpcomingExams { get; set; } = new();
        public List<Batch> Batches { get; set; } = new();

        public List<Enquiry> RecentEnquiries { get; set; } = new();
        public List<Candidate> RecentCandidates { get; set; } = new();
    }
}
