using System;
using System.Windows;
using System.Windows.Input;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.Services;
using EAD_FreelanceMarketplace.Helpers;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class PlaceOrderViewModel : BaseViewModel
    {
        private Gig _gig;
        private string _requirements;
        private readonly OrderService _orderService;

        public Gig Gig
        {
            get => _gig;
            set { _gig = value; OnPropertyChanged(); }
        }

        public string Requirements
        {
            get => _requirements;
            set { _requirements = value; OnPropertyChanged(); }
        }

        public ICommand GoBackCommand { get; }
        public ICommand PayNowCommand { get; }

        public PlaceOrderViewModel(Gig gig)
        {
            Gig = gig;
            _orderService = new OrderService();
            GoBackCommand = new RelayCommand(GoBack);
            PayNowCommand = new RelayCommand(PayNow, CanPayNow);
        }

        private void GoBack(object parameter)
        {
            NavigationService.Navigate?.Invoke(new Views.Client.GigDetailsView(Gig));
        }

        private bool CanPayNow(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Requirements);
        }

        private void PayNow(object parameter)
        {
            try
            {
                var order = new Order
                {
                    ClientId = SessionManager.CurrentUser.UserId,
                    FreelancerId = Gig.FreelancerId,
                    GigId = Gig.GigId,
                    Requirements = Requirements,
                    OrderDate = DateTime.Now,
                    DeliveryDate = DateTime.Now.AddDays(Gig.DeliveryDays),
                    TotalAmount = Gig.Price,
                    PaymentMethod = "Dummy Payment",
                    PaymentStatus = "Paid",
                    OrderStatus = "Pending"
                };

                var payment = new Payment
                {
                    PaymentMethod = "Dummy Payment",
                    PaymentStatus = "Paid",
                    PaidAmount = Gig.Price,
                    PaymentDate = DateTime.Now
                };

                _orderService.PlaceOrder(order, payment);

                order.Gig = Gig; // Populate for the invoice view

                MessageBox.Show("Payment Successful! Your order has been placed.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // Navigate to InvoiceView
                NavigationService.Navigate?.Invoke(new Views.Client.InvoiceView(order));
            }
            catch (Exception ex)
            {
                // In case DB is not set up
                MessageBox.Show("Error placing order (DB might not be initialized): " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
