using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class FeePayment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        [Display(Name = "Candidate")]
        public int CandidateId { get; set; }

        [Required]
        [Display(Name = "Total Fees")]
        [DataType(DataType.Currency)]
        public decimal TotalFees { get; set; }

        [Required]
        [Display(Name = "Amount Paid")]
        [DataType(DataType.Currency)]
        public decimal AmountPaid { get; set; }

        [Required]
        [Display(Name = "Balance Amount")]
        [DataType(DataType.Currency)]
        public decimal BalanceAmount { get; set; }

        [Required]
        [Display(Name = "Payment Date")]
        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; }

        [StringLength(20)]
        [Display(Name = "Payment Mode")]
        public string? PaymentMode { get; set; } // Cash, Card, UPI, NetBanking, Cheque

        [StringLength(100)]
        [Display(Name = "Transaction ID")]
        public string? TransactionId { get; set; }

        [Display(Name = "Discount")]
        [DataType(DataType.Currency)]
        public decimal Discount { get; set; } = 0;

        [StringLength(500)]
        public string? Remarks { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CandidateId")]
        public virtual Candidate? Candidate { get; set; }

        // Calculated property - not stored in database
        [NotMapped]
        public string PaymentStatus => BalanceAmount > 0 ? "Pending" : "Paid";
    }
}
