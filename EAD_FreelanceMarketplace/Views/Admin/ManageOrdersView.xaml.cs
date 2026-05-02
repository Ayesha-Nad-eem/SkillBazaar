using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Admin
{
    public partial class ManageOrdersView : UserControl
    {
        public ManageOrdersView()
        {
            InitializeComponent();
            this.DataContext = new ManageOrdersViewModel();
        }
    }
}
