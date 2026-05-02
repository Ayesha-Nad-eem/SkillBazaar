using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EAD_FreelanceMarketplace.Models
{
    public class Gig
    {
        [Key]
        public int GigId { get; set; }

        public int FreelancerId { get; set; }

        [ForeignKey(nameof(FreelancerId))]
        public User Freelancer { get; set; } = null!;

        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        public decimal Price { get; set; }

        public int DeliveryDays { get; set; }

        public string? ImagePath { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Active"; // "Active", "Paused", "Deleted"

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
