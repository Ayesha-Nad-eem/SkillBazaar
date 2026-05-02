using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Data;
using EAD_FreelanceMarketplace.Models;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class ManageUsersViewModel : BaseViewModel
    {
        private ObservableCollection<User> _users;
        private string _searchText;

        public ObservableCollection<User> Users
        {
            get => _users;
            set { _users = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); LoadUsers(); }
        }

        public ICommand ToggleStatusCommand { get; }

        public ManageUsersViewModel()
        {
            ToggleStatusCommand = new RelayCommand(ToggleStatus);
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var query = context.Users.Where(u => u.Role != "Admin");

                    if (!string.IsNullOrWhiteSpace(SearchText))
                    {
                        query = query.Where(u => u.FullName.Contains(SearchText) || u.Email.Contains(SearchText));
                    }

                    Users = new ObservableCollection<User>(query.OrderBy(u => u.Role).ThenBy(u => u.FullName).ToList());
                }
            }
            catch
            {
                Users = new ObservableCollection<User>();
            }
        }

        private void ToggleStatus(object parameter)
        {
            if (parameter is User user)
            {
                try
                {
                    using (var context = new AppDbContext())
                    {
                        var dbUser = context.Users.Find(user.UserId);
                        if (dbUser != null)
                        {
                            dbUser.Status = dbUser.Status == "Active" ? "Blocked" : "Active";
                            context.SaveChanges();
                            user.Status = dbUser.Status;
                        }
                    }
                    
                    var index = Users.IndexOf(user);
                    if (index >= 0)
                    {
                        Users.RemoveAt(index);
                        Users.Insert(index, user);
                    }
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Error updating user status: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
