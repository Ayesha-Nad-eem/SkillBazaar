using EAD_FreelanceMarketplace.Helpers;
using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class FreelancerDashboardViewModel : BaseViewModel
    {
        private readonly ReportService _reportService;
        private ReportService.FreelancerEarningsDto _stats;

        public ReportService.FreelancerEarningsDto Stats
        {
            get => _stats;
            set { _stats = value; OnPropertyChanged(); }
        }

        public string WelcomeMessage => $"Welcome back, {SessionManager.CurrentUser?.FullName}!";

        public FreelancerDashboardViewModel()
        {
            _reportService = new ReportService();
            LoadStats();
        }

        private void LoadStats()
        {
            if (SessionManager.CurrentUser != null)
            {
                Stats = _reportService.GetFreelancerEarnings(SessionManager.CurrentUser.UserId);
            }
        }
    }
}
