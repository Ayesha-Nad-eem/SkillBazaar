using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EAD_FreelanceMarketplace.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MaxLength(256)]
        public string PasswordHash { get; set; } = null!;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = null!; // "Admin", "Client", "Freelancer"

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Active"; // "Active", "Blocked"

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public FreelancerProfile? FreelancerProfile { get; set; }
        public ICollection<Order> OrdersAsClient { get; set; } = new List<Order>();
        public ICollection<Order> OrdersAsFreelancer { get; set; } = new List<Order>();
    }
}
