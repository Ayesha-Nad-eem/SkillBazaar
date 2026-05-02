using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Client
{
    public partial class ClientDashboardView : UserControl
    {
        public ClientDashboardView()
        {
            InitializeComponent();
            this.DataContext = new ClientDashboardViewModel();
        }
    }
}
