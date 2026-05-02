using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Admin
{
    public partial class ManageGigsAdminView : UserControl
    {
        public ManageGigsAdminView()
        {
            InitializeComponent();
            this.DataContext = new ManageGigsAdminViewModel();
        }
    }
}
