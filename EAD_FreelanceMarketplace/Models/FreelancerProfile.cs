using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EAD_FreelanceMarketplace.Models
{
    public class FreelancerProfile
    {
        [Key]
        public int FreelancerProfileId { get; set; }

        public int UserId { get; set; }
        
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;

        public string? Skills { get; set; }
        public string? Bio { get; set; }
        
        [MaxLength(50)]
        public string? ExperienceLevel { get; set; }
        
        public string? PortfolioLink { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<Gig> Gigs { get; set; } = new List<Gig>();
    }
}
