using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Data;
using EAD_FreelanceMarketplace.Models;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class ManageGigsAdminViewModel : BaseViewModel
    {
        private ObservableCollection<Gig> _gigs;
        private string _searchText;

        public ObservableCollection<Gig> Gigs
        {
            get => _gigs;
            set { _gigs = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); LoadGigs(); }
        }

        public ICommand DeleteGigCommand { get; }

        public ManageGigsAdminViewModel()
        {
            DeleteGigCommand = new RelayCommand(DeleteGig);
            LoadGigs();
        }

        private void LoadGigs()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var query = context.Gigs
                        .Include(g => g.Freelancer)
                        .Include(g => g.Category)
                        .Where(g => g.Status != "Deleted");

                    if (!string.IsNullOrWhiteSpace(SearchText))
                    {
                        query = query.Where(g => g.Title.Contains(SearchText) || g.Freelancer.FullName.Contains(SearchText) || g.Category.CategoryName.Contains(SearchText));
                    }

                    Gigs = new ObservableCollection<Gig>(query.ToList());
                }
            }
            catch
            {
                Gigs = new ObservableCollection<Gig>();
            }
        }

        private void DeleteGig(object parameter)
        {
            if (parameter is Gig gig)
            {
                var result = MessageBox.Show($"Are you sure you want to delete gig '{gig.Title}'?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new AppDbContext())
                        {
                            var dbGig = context.Gigs.Find(gig.GigId);
                            if (dbGig != null)
                            {
                                dbGig.Status = "Deleted";
                                context.SaveChanges();
                                
                                Gigs.Remove(gig);
                            }
                        }
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("Error deleting gig: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
