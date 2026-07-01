using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Enquiry
    {
        [Key]
        public int EnquiryId { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Enquiry No")]
        public string EnquiryNo { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [Required]
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Course Interested")]
        public int? CourseId { get; set; }

        [StringLength(50)]
        public string? Source { get; set; } // Walk-in, Phone, Website, Reference

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "New"; // New, Contacted, FollowUp, Enrolled, Lost

        [Required]
        [Display(Name = "Enquiry Date")]
        [DataType(DataType.Date)]
        public DateTime EnquiryDate { get; set; } = DateTime.Now;

        [Display(Name = "Follow Up Date")]
        [DataType(DataType.Date)]
        public DateTime? FollowUpDate { get; set; }

        [Display(Name = "Assigned To")]
        public int? AssignedTo { get; set; }

        [StringLength(1000)]
        public string? Remarks { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }

        [ForeignKey("AssignedTo")]
        public virtual User? AssignedUser { get; set; }

        // Computed properties - NOT MAPPED TO DATABASE
        [NotMapped]
        [Display(Name = "Student Name")]
        public string StudentName => $"{FirstName} {LastName}";

        [NotMapped]
        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}";
    }
}
