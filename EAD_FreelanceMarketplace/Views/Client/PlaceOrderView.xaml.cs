using System.Windows.Controls;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Client
{
    public partial class PlaceOrderView : UserControl
    {
        public PlaceOrderView(Gig gig)
        {
            InitializeComponent();
            this.DataContext = new PlaceOrderViewModel(gig);
        }
    }
}
