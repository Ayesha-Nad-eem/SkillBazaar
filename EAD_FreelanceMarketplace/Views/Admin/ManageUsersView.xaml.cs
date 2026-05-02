using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Admin
{
    public partial class ManageUsersView : UserControl
    {
        public ManageUsersView()
        {
            InitializeComponent();
            this.DataContext = new ManageUsersViewModel();
        }
    }
}
