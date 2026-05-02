using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Client
{
    public partial class BrowseGigsView : UserControl
    {
        public BrowseGigsView()
        {
            InitializeComponent();
            this.DataContext = new BrowseGigsViewModel();
        }
    }
}
