using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using EAD_FreelanceMarketplace.Data;
using EAD_FreelanceMarketplace.Models;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class ManageOrdersViewModel : BaseViewModel
    {
        private ObservableCollection<Order> _orders;
        private string _searchText;

        public ObservableCollection<Order> Orders
        {
            get => _orders;
            set { _orders = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); LoadOrders(); }
        }

        public ManageOrdersViewModel()
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var query = context.Orders
                        .Include(o => o.Gig)
                        .Include(o => o.Client)
                        .Include(o => o.Freelancer)
                        .AsQueryable();

                    if (!string.IsNullOrWhiteSpace(SearchText))
                    {
                        query = query.Where(o => o.Gig.Title.Contains(SearchText) || 
                                                 o.Client.FullName.Contains(SearchText) || 
                                                 o.Freelancer.FullName.Contains(SearchText));
                    }

                    Orders = new ObservableCollection<Order>(query.OrderByDescending(o => o.OrderDate).ToList());
                }
            }
            catch
            {
                Orders = new ObservableCollection<Order>();
            }
        }
    }
}
