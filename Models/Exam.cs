using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Exam
    {
        [Key]
        public int ExamId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Exam Name")]
        public string ExamName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Course")]
        public int CourseId { get; set; }

        [Required]
        [Display(Name = "Batch")]
        public int BatchId { get; set; }

        [Required]
        [Display(Name = "Exam Date")]
        [DataType(DataType.Date)]
        public DateTime ExamDate { get; set; }

        [StringLength(20)]
        [Display(Name = "Exam Time")]
        public string? ExamTime { get; set; }

        [Required]
        [Display(Name = "Duration (Minutes)")]
        [Range(30, 300)]
        public int Duration { get; set; }

        [NotMapped]
        public bool IsPassed => Status == "Pass";


        [Required]
        [Display(Name = "Total Marks")]
        [Range(1, 1000)]
        public int TotalMarks { get; set; }

        [Required]
        [Display(Name = "Passing Marks")]
        [Range(1, 1000)]
        public int PassingMarks { get; set; }

        [StringLength(20)]
        [Display(Name = "Exam Type")]
        public string? ExamType { get; set; } // Theory, Practical, Viva, Assignment

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Scheduled"; // Scheduled, Ongoing, Completed, Cancelled

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }

        [ForeignKey("BatchId")]
        public virtual Batch? Batch { get; set; }

        public virtual ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();
    }
}
