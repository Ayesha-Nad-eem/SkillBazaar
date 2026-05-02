using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class AdminSalesReportViewModel : BaseViewModel
    {
        private readonly ReportService _reportService;
        private ReportService.AdminSalesDto _report;
        private System.Collections.ObjectModel.ObservableCollection<ReportService.MonthlyAnalyticsDto> _monthlyData;
        private System.Collections.ObjectModel.ObservableCollection<ReportService.DailyAnalyticsDto> _dailyData;

        public ReportService.AdminSalesDto Report
        {
            get => _report;
            set { _report = value; OnPropertyChanged(); }
        }

        public System.Collections.ObjectModel.ObservableCollection<ReportService.MonthlyAnalyticsDto> MonthlyData
        {
            get => _monthlyData;
            set { _monthlyData = value; OnPropertyChanged(); }
        }

        public System.Collections.ObjectModel.ObservableCollection<ReportService.DailyAnalyticsDto> DailyData
        {
            get => _dailyData;
            set { _dailyData = value; OnPropertyChanged(); }
        }

        public AdminSalesReportViewModel()
        {
            _reportService = new ReportService();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                Report = _reportService.GetAdminSalesReport();
                MonthlyData = new System.Collections.ObjectModel.ObservableCollection<ReportService.MonthlyAnalyticsDto>(_reportService.GetMonthlyAnalytics());
                DailyData = new System.Collections.ObjectModel.ObservableCollection<ReportService.DailyAnalyticsDto>(_reportService.GetDailyAnalytics());
            }
            catch
            {
                Report = new ReportService.AdminSalesDto();
            }
        }
    }
}
