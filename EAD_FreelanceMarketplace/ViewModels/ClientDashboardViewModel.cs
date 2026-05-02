using EAD_FreelanceMarketplace.Helpers;
using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class ClientDashboardViewModel : BaseViewModel
    {
        private readonly ReportService _reportService;
        private ReportService.ClientStatsDto _stats;

        public ReportService.ClientStatsDto Stats
        {
            get => _stats;
            set { _stats = value; OnPropertyChanged(); }
        }

        public string WelcomeMessage => $"Welcome back, {SessionManager.CurrentUser?.FullName}!";

        public ClientDashboardViewModel()
        {
            _reportService = new ReportService();
            LoadStats();
        }

        private void LoadStats()
        {
            if (SessionManager.CurrentUser != null)
            {
                Stats = _reportService.GetClientStats(SessionManager.CurrentUser.UserId);
            }
        }
    }
}
