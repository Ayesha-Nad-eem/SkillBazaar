using EAD_FreelanceMarketplace.Helpers;
using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class AdminDashboardViewModel : BaseViewModel
    {
        private readonly ReportService _reportService;
        private ReportService.AdminSalesDto _stats;

        public ReportService.AdminSalesDto Stats
        {
            get => _stats;
            set { _stats = value; OnPropertyChanged(); }
        }

        public string WelcomeMessage => $"Welcome to the Admin Dashboard, {SessionManager.CurrentUser?.FullName}!";

        public AdminDashboardViewModel()
        {
            _reportService = new ReportService();
            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                Stats = _reportService.GetAdminSalesReport();
            }
            catch
            {
                Stats = new ReportService.AdminSalesDto();
            }
        }
    }
}
