using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EAD_FreelanceMarketplace.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public int ClientId { get; set; }

        [ForeignKey(nameof(ClientId))]
        public User Client { get; set; } = null!;

        public int FreelancerId { get; set; }

        [ForeignKey(nameof(FreelancerId))]
        public User Freelancer { get; set; } = null!;

        public int GigId { get; set; }

        [ForeignKey(nameof(GigId))]
        public Gig Gig { get; set; } = null!;

        public string Requirements { get; set; } = null!;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public DateTime? DeliveryDate { get; set; }

        public decimal TotalAmount { get; set; }

        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "Dummy Payment";

        [MaxLength(50)]
        public string PaymentStatus { get; set; } = "Pending";

        [MaxLength(50)]
        public string OrderStatus { get; set; } = "Pending"; // "Pending", "Accepted", "In Progress", "Delivered", "Completed", "Cancelled"

        // Navigation properties
        public Payment? Payment { get; set; }
    }
}
