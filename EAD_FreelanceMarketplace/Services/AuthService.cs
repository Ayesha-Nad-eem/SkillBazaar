using System;
using System.Linq;
using EAD_FreelanceMarketplace.Data;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.Helpers;

namespace EAD_FreelanceMarketplace.Services
{
    public class AuthService
    {
        public User Login(string email, string password)
        {
            using (var context = new AppDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Email == email);
                if (user != null && PasswordHasher.VerifyPassword(password, user.PasswordHash))
                {
                    if (user.Status == "Blocked")
                    {
                        throw new Exception("Your account has been blocked by the admin.");
                    }
                    return user;
                }
            }
            return null; // Invalid credentials
        }

        public bool Signup(User newUser, string plainPassword)
        {
            using (var context = new AppDbContext())
            {
                if (context.Users.Any(u => u.Email == newUser.Email))
                {
                    return false; // Email already exists
                }

                newUser.PasswordHash = PasswordHasher.HashPassword(plainPassword);
                newUser.CreatedAt = DateTime.Now;
                newUser.Status = "Active";

                context.Users.Add(newUser);
                context.SaveChanges();

                // If freelancer, create an empty profile
                if (newUser.Role == "Freelancer")
                {
                    var profile = new FreelancerProfile
                    {
                        UserId = newUser.UserId,
                        Skills = "",
                        Bio = "",
                        ExperienceLevel = "Beginner",
                        CreatedAt = DateTime.Now
                    };
                    context.FreelancerProfiles.Add(profile);
                    context.SaveChanges();
                }

                return true;
            }
        }
    }
}
