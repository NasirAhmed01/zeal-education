using System.ComponentModel.DataAnnotations;

namespace ZealEducationManager.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Course Code")]
        public string CourseCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Course Name")]
        public string CourseName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Duration (Months)")]
        [Range(1, 24)]
        public int DurationMonths { get; set; }

        [Required]
        [Display(Name = "Course Fees")]
        [DataType(DataType.Currency)]
        public decimal CourseFees { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Modified Date")]
        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Batch> Batches { get; set; } = new List<Batch>();
        public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
        public virtual ICollection<Enquiry> Enquiries { get; set; } = new List<Enquiry>();
    }
}
