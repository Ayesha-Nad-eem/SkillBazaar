using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EAD_FreelanceMarketplace.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; } = null!;

        public string? Description { get; set; }

        public ICollection<Gig> Gigs { get; set; } = new List<Gig>();
    }
}
