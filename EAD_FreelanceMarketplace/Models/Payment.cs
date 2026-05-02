using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EAD_FreelanceMarketplace.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        public int OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = null!;

        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "Dummy Payment";

        [MaxLength(50)]
        public string PaymentStatus { get; set; } = "Paid";

        public decimal PaidAmount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;
    }
}
