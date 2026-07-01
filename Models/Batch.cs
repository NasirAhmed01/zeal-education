using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Batch
    {
        [Key]
        public int BatchId { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Batch Code")]
        public string BatchCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Batch Name")]
        public string BatchName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Course")]
        public int CourseId { get; set; }

        [Display(Name = "Faculty")]
        public int? FacultyId { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [StringLength(50)]
        [Display(Name = "Batch Timing")]
        public string? BatchTiming { get; set; }

        [Display(Name = "Max Students")]
        [Range(1, 100)]
        public int MaxStudents { get; set; } = 30;

        [Display(Name = "Current Strength")]
        public int CurrentStrength { get; set; } = 0;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active, Completed, Upcoming

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }

        [ForeignKey("FacultyId")]
        public virtual Faculty? Faculty { get; set; }

        public virtual ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
        public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}
