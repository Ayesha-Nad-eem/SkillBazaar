using System.Windows.Controls;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Client
{
    public partial class GigDetailsView : UserControl
    {
        public GigDetailsView(Gig gig)
        {
            InitializeComponent();
            this.DataContext = new GigDetailsViewModel(gig);
        }
    }
}
