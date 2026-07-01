using System.ComponentModel.DataAnnotations;

namespace ZealEducationManager.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(255)]
        public string? PasswordHash { get; set; }

        [Required, StringLength(20)]
        public string Role { get; set; } = "Student";

        public bool IsActive { get; set; } = true;

        [Required]
        [StringLength(20)]
        public string? ApprovalStatus { get; set; } 


        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? LastLoginDate { get; set; }

        public string? ProfileImage { get; set; }

        public virtual Faculty? Faculty { get; set; }
        public virtual Candidate? Candidate { get; set; }
    }
}
