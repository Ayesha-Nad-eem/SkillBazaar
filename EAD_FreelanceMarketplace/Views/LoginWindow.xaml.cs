using System.Windows;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            var vm = new LoginViewModel();
            vm.CloseAction = new System.Action(() => this.Close());
            vm.OpenSignupAction = new System.Action(() => 
            {
                var signupWindow = new SignupWindow();
                signupWindow.Show();
            });
            vm.OpenMainAction = new System.Action(() => 
            {
                var mainWindow = new MainWindow();
                mainWindow.Show();
            });
            this.DataContext = vm;
        }
    }
}