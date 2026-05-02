using System.Windows;
using EAD_FreelanceMarketplace.Helpers;
using EAD_FreelanceMarketplace.Commands;
using System.Windows.Input;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private object _currentView;

        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public string CurrentUserName => SessionManager.CurrentUser?.FullName ?? "Guest";
        public string CurrentUserRole => SessionManager.CurrentUser?.Role ?? "Unknown";

        // Navigation Commands
        public ICommand ShowDashboardCommand { get; }
        public ICommand ShowCreateGigCommand { get; }
        public ICommand ShowManageGigsCommand { get; }
        public ICommand ShowFreelancerOrdersCommand { get; }
        public ICommand ShowEarningsReportCommand { get; }
        public ICommand ShowBrowseGigsCommand { get; }
        public ICommand ShowClientOrdersCommand { get; }
        public ICommand ShowManageUsersCommand { get; }
        public ICommand ShowManageGigsAdminCommand { get; }
        public ICommand ShowManageOrdersCommand { get; }
        public ICommand ShowAdminSalesReportCommand { get; }
        public ICommand LogoutCommand { get; }

        // Role-based visibility properties
        public Visibility IsClient => CurrentUserRole == "Client" ? Visibility.Visible : Visibility.Collapsed;
        public Visibility IsFreelancer => CurrentUserRole == "Freelancer" ? Visibility.Visible : Visibility.Collapsed;
        public Visibility IsAdmin => CurrentUserRole == "Admin" ? Visibility.Visible : Visibility.Collapsed;

        public System.Action LogoutAction { get; set; }

        public MainViewModel()
        {
            EAD_FreelanceMarketplace.Services.NavigationService.Navigate = (view) => CurrentView = view;

            ShowDashboardCommand = new RelayCommand(ShowDashboard);
            ShowCreateGigCommand = new RelayCommand(ShowCreateGig);
            ShowManageGigsCommand = new RelayCommand(ShowManageGigs);
            ShowFreelancerOrdersCommand = new RelayCommand(ShowFreelancerOrders);
            ShowEarningsReportCommand = new RelayCommand(ShowEarningsReport);
            ShowBrowseGigsCommand = new RelayCommand(ShowBrowseGigs);
            ShowClientOrdersCommand = new RelayCommand(ShowClientOrders);
            ShowManageUsersCommand = new RelayCommand(ShowManageUsers);
            ShowManageGigsAdminCommand = new RelayCommand(ShowManageGigsAdmin);
            ShowManageOrdersCommand = new RelayCommand(ShowManageOrders);
            ShowAdminSalesReportCommand = new RelayCommand(ShowAdminSalesReport);
            LogoutCommand = new RelayCommand(Logout);

            // Set initial view based on role
            ShowDashboard(null);
        }

        private void ShowCreateGig(object parameter)
        {
            CurrentView = new Views.Freelancer.CreateGigView();
        }

        private void ShowManageGigs(object parameter)
        {
            CurrentView = new Views.Freelancer.ManageGigsView();
        }

        private void ShowFreelancerOrders(object parameter)
        {
            CurrentView = new Views.Freelancer.FreelancerOrdersView();
        }

        private void ShowEarningsReport(object parameter)
        {
            CurrentView = new Views.Freelancer.EarningsReportView();
        }

        private void ShowBrowseGigs(object parameter)
        {
            CurrentView = new Views.Client.BrowseGigsView();
        }

        private void ShowClientOrders(object parameter)
        {
            CurrentView = new Views.Client.ClientOrdersView();
        }

        private void ShowManageUsers(object parameter)
        {
            CurrentView = new Views.Admin.ManageUsersView();
        }

        private void ShowManageGigsAdmin(object parameter)
        {
            CurrentView = new Views.Admin.ManageGigsAdminView();
        }

        private void ShowManageOrders(object parameter)
        {
            CurrentView = new Views.Admin.ManageOrdersView();
        }

        private void ShowAdminSalesReport(object parameter)
        {
            CurrentView = new Views.Admin.AdminSalesReportView();
        }

        private void ShowDashboard(object parameter)
        {
            if (CurrentUserRole == "Client")
            {
                CurrentView = new Views.Client.ClientDashboardView();
            }
            else if (CurrentUserRole == "Freelancer")
            {
                CurrentView = new Views.Freelancer.FreelancerDashboardView();
            }
            else if (CurrentUserRole == "Admin")
            {
                CurrentView = new Views.Admin.AdminDashboardView();
            }
        }

        private void Logout(object parameter)
        {
            SessionManager.Logout();
            LogoutAction?.Invoke();
        }
    }
}
