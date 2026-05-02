using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Client
{
    public partial class ClientOrdersView : UserControl
    {
        public ClientOrdersView()
        {
            InitializeComponent();
            this.DataContext = new ClientOrdersViewModel();
        }
    }
}
