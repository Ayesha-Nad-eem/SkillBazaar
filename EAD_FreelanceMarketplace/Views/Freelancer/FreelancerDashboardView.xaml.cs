using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Freelancer
{
    public partial class FreelancerDashboardView : UserControl
    {
        public FreelancerDashboardView()
        {
            InitializeComponent();
            this.DataContext = new FreelancerDashboardViewModel();
        }
    }
}
