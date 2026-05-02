using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Freelancer
{
    public partial class FreelancerOrdersView : UserControl
    {
        public FreelancerOrdersView()
        {
            InitializeComponent();
            this.DataContext = new FreelancerOrdersViewModel();
        }
    }
}
