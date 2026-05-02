using EAD_FreelanceMarketplace.Helpers;
using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class EarningsReportViewModel : BaseViewModel
    {
        private readonly ReportService _reportService;
        private ReportService.FreelancerEarningsDto _earnings;

        public ReportService.FreelancerEarningsDto Earnings
        {
            get => _earnings;
            set { _earnings = value; OnPropertyChanged(); }
        }

        public EarningsReportViewModel()
        {
            _reportService = new ReportService();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                Earnings = _reportService.GetFreelancerEarnings(SessionManager.CurrentUser.UserId);
            }
            catch
            {
                Earnings = new ReportService.FreelancerEarningsDto();
            }
        }
    }
}
