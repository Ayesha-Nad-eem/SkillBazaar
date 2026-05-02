using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using EAD_FreelanceMarketplace.Data;
using EAD_FreelanceMarketplace.Models;

namespace EAD_FreelanceMarketplace.Services
{
    public class GigService
    {
        public void AddGig(Gig gig)
        {
            using (var context = new AppDbContext())
            {
                context.Gigs.Add(gig);
                context.SaveChanges();
            }
        }

        public void UpdateGig(Gig gig)
        {
            using (var context = new AppDbContext())
            {
                context.Gigs.Update(gig);
                context.SaveChanges();
            }
        }

        public void DeleteGig(int gigId)
        {
            using (var context = new AppDbContext())
            {
                var gig = context.Gigs.Find(gigId);
                if (gig != null)
                {
                    gig.Status = "Deleted";
                    context.SaveChanges();
                }
            }
        }

        public List<Gig> GetGigsByFreelancer(int freelancerId)
        {
            using (var context = new AppDbContext())
            {
                return context.Gigs
                    .Include(g => g.Category)
                    .Where(g => g.FreelancerId == freelancerId && g.Status != "Deleted")
                    .ToList();
            }
        }

        public List<Gig> GetAllActiveGigs()
        {
            using (var context = new AppDbContext())
            {
                return context.Gigs
                    .Include(g => g.Category)
                    .Include(g => g.Freelancer)
                    .Where(g => g.Status == "Active")
                    .ToList();
            }
        }

        public List<Category> GetCategories()
        {
            using (var context = new AppDbContext())
            {
                return context.Categories.ToList();
            }
        }
    }
}