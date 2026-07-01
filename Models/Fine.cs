using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Fine
    {
        [Key]
        public int FineId { get; set; }

        [Required]
        [Display(Name = "Candidate")]
        public int CandidateId { get; set; }

        [Required]
        [Display(Name = "Fine Amount")]
        [DataType(DataType.Currency)]
        public decimal FineAmount { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Fine Date")]
        [DataType(DataType.Date)]
        public DateTime FineDate { get; set; }

        [Display(Name = "Is Paid")]
        public bool IsPaid { get; set; } = false;

        [Display(Name = "Payment Date")]
        [DataType(DataType.Date)]
        public DateTime? PaymentDate { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CandidateId")]
        public virtual Candidate? Candidate { get; set; }
    }
}
