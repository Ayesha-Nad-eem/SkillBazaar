using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Data;
using EAD_FreelanceMarketplace.Helpers;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class ClientOrdersViewModel : BaseViewModel
    {
        private ObservableCollection<Order> _orders;
        
        public ObservableCollection<Order> Orders
        {
            get => _orders;
            set { _orders = value; OnPropertyChanged(); }
        }

        public ICommand ViewInvoiceCommand { get; }

        public ClientOrdersViewModel()
        {
            ViewInvoiceCommand = new RelayCommand(ViewInvoice);
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var ordersList = context.Orders
                        .Include(o => o.Gig)
                            .ThenInclude(g => g.Freelancer)
                        .Include(o => o.Gig.Category)
                        .Where(o => o.ClientId == SessionManager.CurrentUser.UserId)
                        .OrderByDescending(o => o.OrderDate)
                        .ToList();
                        
                    Orders = new ObservableCollection<Order>(ordersList);
                }
            }
            catch
            {
                Orders = new ObservableCollection<Order>();
            }
        }

        private void ViewInvoice(object parameter)
        {
            if (parameter is Order order)
            {
                NavigationService.Navigate?.Invoke(new Views.Client.InvoiceView(order));
            }
        }
    }
}
