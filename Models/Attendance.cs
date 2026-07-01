using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        [Required]
        public int CandidateId { get; set; }

        [Required]
        public int BatchId { get; set; }

        [Required]
        [Display(Name = "Attendance Date")]
        public DateTime AttendanceDate { get; set; }

        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; } = "Present"; // Present, Absent, Late

        [StringLength(500)]
        public string? Remarks { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CandidateId")]
        public virtual Candidate? Candidate { get; set; }

        [ForeignKey("BatchId")]
        public virtual Batch? Batch { get; set; }
    }
}