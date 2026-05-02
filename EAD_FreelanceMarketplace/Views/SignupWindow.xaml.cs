using System.Windows;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views
{
    public partial class SignupWindow : Window
    {
        public SignupWindow()
        {
            InitializeComponent();
            var vm = new SignupViewModel();
            vm.CloseAction = new System.Action(() => this.Close());
            vm.OpenLoginAction = new System.Action(() => 
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
            });
            this.DataContext = vm;
        }
    }
}