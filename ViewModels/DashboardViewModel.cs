using ZealEducationManager.Models;

namespace ZealEducationManager.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCandidates { get; set; }
        public int TotalFaculty { get; set; }
        public int TotalCourses { get; set; }
        public int ActiveBatches { get; set; }
        public int PendingEnquiries { get; set; }
        public int UpcomingExams { get; set; }
        public int PendingFaculty { get; set; }

        public List<User> RecentPendingFaculty { get; set; } = new();
        public List<Enquiry> RecentEnquiries { get; set; } = new List<Enquiry>();
        public List<Candidate> RecentCandidates { get; set; } = new List<Candidate>();
    }
}
