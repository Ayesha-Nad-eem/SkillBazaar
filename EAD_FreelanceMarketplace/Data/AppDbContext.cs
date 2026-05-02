using EAD_FreelanceMarketplace.Models;
using Microsoft.EntityFrameworkCore;

namespace EAD_FreelanceMarketplace.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<FreelancerProfile> FreelancerProfiles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Gig> Gigs { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=SkillBazaarDb;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships

            modelBuilder.Entity<User>()
                .HasOne(u => u.FreelancerProfile)
                .WithOne(p => p.User)
                .HasForeignKey<FreelancerProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(u => u.OrdersAsClient)
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Freelancer)
                .WithMany(u => u.OrdersAsFreelancer)
                .HasForeignKey(o => o.FreelancerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Payment)
                .WithOne(p => p.Order)
                .HasForeignKey<Payment>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Data Seeding
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FullName = "System Admin",
                    Email = "admin@skillbazaar.com",
                    PasswordHash = EAD_FreelanceMarketplace.Helpers.PasswordHasher.HashPassword("admin123"),
                    Phone = "1234567890",
                    Role = "Admin",
                    Status = "Active",
                    CreatedAt = new System.DateTime(2024, 1, 1)
                }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Web Development", Description = "Build websites and web applications" },
                new Category { CategoryId = 2, CategoryName = "Graphic Design", Description = "Logos, banners, and digital art" },
                new Category { CategoryId = 3, CategoryName = "Digital Marketing", Description = "SEO, SMM, and email marketing" },
                new Category { CategoryId = 4, CategoryName = "Writing & Translation", Description = "Articles, blog posts, and translation services" },
                new Category { CategoryId = 5, CategoryName = "Video & Animation", Description = "Video editing and animation" }
            );
        }
    }
}
