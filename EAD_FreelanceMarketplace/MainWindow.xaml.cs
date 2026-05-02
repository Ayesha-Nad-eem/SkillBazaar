using System.Windows;
using EAD_FreelanceMarketplace.ViewModels;
using EAD_FreelanceMarketplace.Views;

namespace EAD_FreelanceMarketplace
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var vm = new MainViewModel();
            vm.LogoutAction = new System.Action(() => 
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            });
            this.DataContext = vm;
        }
    }
}