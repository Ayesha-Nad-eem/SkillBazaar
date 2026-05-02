using System.Linq;
using Microsoft.EntityFrameworkCore;
using EAD_FreelanceMarketplace.Data;

namespace EAD_FreelanceMarketplace.Services
{
    public class ReportService
    {
        public class FreelancerEarningsDto
        {
            public int TotalOrders { get; set; }
            public int CompletedOrders { get; set; }
            public int PendingOrders { get; set; }
            public int CancelledOrders { get; set; }
            public decimal TotalEarnings { get; set; }
            public decimal MonthlyEarnings { get; set; }
            public string BestSellingGig { get; set; }
        }

        public FreelancerEarningsDto GetFreelancerEarnings(int freelancerId)
        {
            using (var context = new AppDbContext())
            {
                var orders = context.Orders
                    .Include(o => o.Gig)
                    .Where(o => o.FreelancerId == freelancerId)
                    .ToList();

                var dto = new FreelancerEarningsDto
                {
                    TotalOrders = orders.Count,
                    CompletedOrders = orders.Count(o => o.OrderStatus == "Completed"),
                    PendingOrders = orders.Count(o => o.OrderStatus == "Pending"),
                    CancelledOrders = orders.Count(o => o.OrderStatus == "Cancelled"),
                    TotalEarnings = orders.Where(o => o.OrderStatus == "Completed").Sum(o => o.TotalAmount),
                    MonthlyEarnings = orders.Where(o => o.OrderStatus == "Completed" && o.OrderDate.Month == System.DateTime.Now.Month && o.OrderDate.Year == System.DateTime.Now.Year).Sum(o => o.TotalAmount)
                };

                var bestGig = orders.GroupBy(o => o.Gig.Title)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault();

                dto.BestSellingGig = bestGig != null ? bestGig.Key : "None";

                return dto;
            }
        }

        public class ClientStatsDto
        {
            public int TotalOrdersPlaced { get; set; }
            public int ActiveOrders { get; set; }
            public decimal TotalSpent { get; set; }
        }

        public ClientStatsDto GetClientStats(int clientId)
        {
            using (var context = new AppDbContext())
            {
                var orders = context.Orders.Where(o => o.ClientId == clientId).ToList();
                return new ClientStatsDto
                {
                    TotalOrdersPlaced = orders.Count,
                    ActiveOrders = orders.Count(o => o.OrderStatus == "Pending" || o.OrderStatus == "In Progress" || o.OrderStatus == "Delivered"),
                    TotalSpent = orders.Where(o => o.OrderStatus == "Completed").Sum(o => o.TotalAmount)
                };
            }
        }
        public class AdminSalesDto
        {
            public int TotalUsers { get; set; }
            public int TotalFreelancers { get; set; }
            public int TotalClients { get; set; }
            public int TotalGigs { get; set; }
            public int TotalOrders { get; set; }
            public decimal TotalRevenue { get; set; }
        }

        public AdminSalesDto GetAdminSalesReport()
        {
            using (var context = new AppDbContext())
            {
                return new AdminSalesDto
                {
                    TotalUsers = context.Users.Count(u => u.Role != "Admin"),
                    TotalFreelancers = context.Users.Count(u => u.Role == "Freelancer"),
                    TotalClients = context.Users.Count(u => u.Role == "Client"),
                    TotalGigs = context.Gigs.Count(g => g.Status != "Deleted"),
                    TotalOrders = context.Orders.Count(),
                    TotalRevenue = context.Orders.Where(o => o.OrderStatus == "Completed").Sum(o => o.TotalAmount)
                };
            }
        }

        public class MonthlyAnalyticsDto
        {
            public string MonthName { get; set; }
            public decimal Earnings { get; set; }
            public int Registrations { get; set; }
            public double EarningsHeight { get; set; }
            public double RegistrationsHeight { get; set; }
        }

        public System.Collections.Generic.List<MonthlyAnalyticsDto> GetMonthlyAnalytics()
        {
            var analytics = new System.Collections.Generic.List<MonthlyAnalyticsDto>();
            using (var context = new AppDbContext())
            {
                for (int i = 5; i >= 0; i--)
                {
                    var targetDate = System.DateTime.Now.AddMonths(-i);
                    var monthName = targetDate.ToString("MMM");

                    var monthlyEarnings = context.Orders
                        .Where(o => o.OrderStatus == "Completed" && o.OrderDate.Month == targetDate.Month && o.OrderDate.Year == targetDate.Year)
                        .Sum(o => o.TotalAmount);

                    var monthlyRegistrations = context.Users
                        .Where(u => u.CreatedAt.Month == targetDate.Month && u.CreatedAt.Year == targetDate.Year)
                        .Count();

                    analytics.Add(new MonthlyAnalyticsDto
                    {
                        MonthName = monthName,
                        Earnings = monthlyEarnings,
                        Registrations = monthlyRegistrations
                    });
                }
            }

            // Calculate heights for graph (Max height 150)
            decimal maxEarnings = analytics.Max(a => a.Earnings) > 0 ? analytics.Max(a => a.Earnings) : 1;
            int maxRegistrations = analytics.Max(a => a.Registrations) > 0 ? analytics.Max(a => a.Registrations) : 1;

            foreach (var item in analytics)
            {
                // Give a minimum height of 2 pixels if value is 0 so the bar is barely visible
                item.EarningsHeight = item.Earnings == 0 ? 2 : (double)(item.Earnings / maxEarnings) * 150;
                item.RegistrationsHeight = item.Registrations == 0 ? 2 : (double)item.Registrations / maxRegistrations * 150;
            }

            return analytics;
        }

        public class DailyAnalyticsDto
        {
            public string DayName { get; set; }
            public decimal Earnings { get; set; }
            public int Registrations { get; set; }
            public double EarningsHeight { get; set; }
            public double RegistrationsHeight { get; set; }
        }

        public System.Collections.Generic.List<DailyAnalyticsDto> GetDailyAnalytics()
        {
            var analytics = new System.Collections.Generic.List<DailyAnalyticsDto>();
            using (var context = new AppDbContext())
            {
                for (int i = 6; i >= 0; i--)
                {
                    var targetDate = System.DateTime.Now.Date.AddDays(-i);
                    var dayName = targetDate.ToString("ddd");

                    var dailyEarnings = context.Orders
                        .Where(o => o.OrderStatus == "Completed" && o.OrderDate.Date == targetDate)
                        .Sum(o => o.TotalAmount);

                    var dailyRegistrations = context.Users
                        .Where(u => u.CreatedAt.Date == targetDate)
                        .Count();

                    analytics.Add(new DailyAnalyticsDto
                    {
                        DayName = dayName,
                        Earnings = dailyEarnings,
                        Registrations = dailyRegistrations
                    });
                }
            }

            // Calculate heights for graph (Max height 150)
            decimal maxEarnings = analytics.Max(a => a.Earnings) > 0 ? analytics.Max(a => a.Earnings) : 1;
            int maxRegistrations = analytics.Max(a => a.Registrations) > 0 ? analytics.Max(a => a.Registrations) : 1;

            foreach (var item in analytics)
            {
                item.EarningsHeight = item.Earnings == 0 ? 2 : (double)(item.Earnings / maxEarnings) * 150;
                item.RegistrationsHeight = item.Registrations == 0 ? 2 : (double)item.Registrations / maxRegistrations * 150;
            }

            return analytics;
        }
    }
}
