using System.Windows.Input;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class GigDetailsViewModel : BaseViewModel
    {
        private Gig _gig;

        public Gig Gig
        {
            get => _gig;
            set { _gig = value; OnPropertyChanged(); }
        }

        public ICommand GoBackCommand { get; }
        public ICommand PlaceOrderCommand { get; }

        public GigDetailsViewModel(Gig gig)
        {
            Gig = gig;
            GoBackCommand = new RelayCommand(GoBack);
            PlaceOrderCommand = new RelayCommand(PlaceOrder);
        }

        private void GoBack(object parameter)
        {
            NavigationService.Navigate?.Invoke(new Views.Client.BrowseGigsView());
        }

        private void PlaceOrder(object parameter)
        {
            NavigationService.Navigate?.Invoke(new Views.Client.PlaceOrderView(Gig));
        }
    }
}
