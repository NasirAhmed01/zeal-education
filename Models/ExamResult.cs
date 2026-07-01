using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class ExamResult
    {
        [Key]
        public int ResultId { get; set; }

        [Required]
        [Display(Name = "Exam")]
        public int ExamId { get; set; }

        [Required]
        [Display(Name = "Candidate")]
        public int CandidateId { get; set; }

        [Required]
        [Display(Name = "Marks Obtained")]
        [Range(0, 1000)]
        public decimal MarksObtained { get; set; }

        [StringLength(5)]
        public string? Grade { get; set; }

        [StringLength(20)]
        public string? Status { get; set; } // Pass, Fail, Absent

        [StringLength(500)]
        public string? Remarks { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("ExamId")]
        public virtual Exam? Exam { get; set; }

        [ForeignKey("CandidateId")]
        public virtual Candidate? Candidate { get; set; }
    }
}
