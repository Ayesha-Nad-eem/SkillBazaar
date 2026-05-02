using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Data;
using EAD_FreelanceMarketplace.Helpers;
using EAD_FreelanceMarketplace.Models;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class FreelancerOrdersViewModel : BaseViewModel
    {
        private ObservableCollection<Order> _orders;

        public ObservableCollection<Order> Orders
        {
            get => _orders;
            set { _orders = value; OnPropertyChanged(); }
        }

        public ICommand UpdateStatusCommand { get; }

        public FreelancerOrdersViewModel()
        {
            UpdateStatusCommand = new RelayCommand(UpdateStatus);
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
                        .Include(o => o.Client)
                        .Where(o => o.FreelancerId == SessionManager.CurrentUser.UserId)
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

        private void UpdateStatus(object parameter)
        {
            if (parameter is Order order)
            {
                // Simple state machine for Order Status
                string newStatus = order.OrderStatus;

                switch (order.OrderStatus)
                {
                    case "Pending":
                        newStatus = "Accepted";
                        break;
                    case "Accepted":
                        newStatus = "In Progress";
                        break;
                    case "In Progress":
                        newStatus = "Delivered";
                        break;
                    case "Delivered":
                        newStatus = "Completed";
                        break;
                }

                if (newStatus != order.OrderStatus)
                {
                    try
                    {
                        using (var context = new AppDbContext())
                        {
                            var dbOrder = context.Orders.Find(order.OrderId);
                            if (dbOrder != null)
                            {
                                dbOrder.OrderStatus = newStatus;
                                context.SaveChanges();
                                
                                // Update local observable collection
                                order.OrderStatus = newStatus;
                                OnPropertyChanged(nameof(Orders)); 
                            }
                        }
                        
                        // Force UI refresh by replacing the item (WPF DataGrid workaround for property changes)
                        var index = Orders.IndexOf(order);
                        if (index >= 0)
                        {
                            Orders.RemoveAt(index);
                            Orders.Insert(index, order);
                        }

                        MessageBox.Show($"Order status updated to '{newStatus}'.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating status: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else if (order.OrderStatus == "Completed" || order.OrderStatus == "Cancelled")
                {
                    MessageBox.Show($"This order is already {order.OrderStatus} and cannot be updated.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}
