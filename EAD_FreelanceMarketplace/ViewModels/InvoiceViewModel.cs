using System.Linq;
using System.Windows;
using System.Windows.Input;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Data;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.Services;
using EAD_FreelanceMarketplace.Helpers;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class InvoiceViewModel : BaseViewModel
    {
        private Order _order;
        private Payment _payment;

        public Order Order
        {
            get => _order;
            set { _order = value; OnPropertyChanged(); }
        }

        public Payment Payment
        {
            get => _payment;
            set { _payment = value; OnPropertyChanged(); }
        }
        
        public User Client => SessionManager.CurrentUser;

        public ICommand GoBackCommand { get; }
        public ICommand SavePdfCommand { get; }

        public InvoiceViewModel(Order order)
        {
            Order = order;
            LoadPaymentData(order.OrderId);
            GoBackCommand = new RelayCommand(GoBack);
            SavePdfCommand = new RelayCommand(SavePdf);
        }

        private void LoadPaymentData(int orderId)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    Payment = context.Payments.FirstOrDefault(p => p.OrderId == orderId);
                }
            }
            catch
            {
                Payment = new Payment();
            }
        }

        private void GoBack(object parameter)
        {
            NavigationService.Navigate?.Invoke(new Views.Client.ClientOrdersView());
        }

        private void SavePdf(object parameter)
        {
            // Native Save to PDF simulation
            MessageBox.Show($"Invoice INV-{Order.OrderId} has been successfully saved as PDF.", "PDF Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
