using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class BrowseGigsViewModel : BaseViewModel
    {
        private readonly GigService _gigService;
        private List<Gig> _allGigs;
        private ObservableCollection<Gig> _gigs;
        private ObservableCollection<Category> _categories;

        // Filter properties
        private string _searchText;
        private Category _selectedCategory;
        private decimal? _minPrice;
        private decimal? _maxPrice;
        private int? _maxDeliveryDays;

        public ObservableCollection<Gig> Gigs
        {
            get => _gigs;
            set { _gigs = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set { _categories = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); ApplyFilter(); }
        }

        public Category SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); ApplyFilter(); }
        }

        public decimal? MinPrice
        {
            get => _minPrice;
            set { _minPrice = value; OnPropertyChanged(); ApplyFilter(); }
        }

        public decimal? MaxPrice
        {
            get => _maxPrice;
            set { _maxPrice = value; OnPropertyChanged(); ApplyFilter(); }
        }

        public int? MaxDeliveryDays
        {
            get => _maxDeliveryDays;
            set { _maxDeliveryDays = value; OnPropertyChanged(); ApplyFilter(); }
        }

        public ICommand ClearFiltersCommand { get; }
        public ICommand ViewGigDetailsCommand { get; }

        public BrowseGigsViewModel()
        {
            _gigService = new GigService();
            ClearFiltersCommand = new RelayCommand(ClearFilters);
            ViewGigDetailsCommand = new RelayCommand(ViewGigDetails);
            LoadData();
        }

        private void ViewGigDetails(object parameter)
        {
            if (parameter is Gig selectedGig)
            {
                NavigationService.Navigate?.Invoke(new Views.Client.GigDetailsView(selectedGig));
            }
        }

        private void LoadData()
        {
            try
            {
                _allGigs = _gigService.GetAllActiveGigs();
                Gigs = new ObservableCollection<Gig>(_allGigs);
                
                var allCategories = _gigService.GetCategories();
                // Add an "All" category for filtering
                allCategories.Insert(0, new Category { CategoryId = 0, CategoryName = "All Categories" });
                Categories = new ObservableCollection<Category>(allCategories);
            }
            catch
            {
                // DB not ready
                _allGigs = new List<Gig>();
                Gigs = new ObservableCollection<Gig>();
                Categories = new ObservableCollection<Category>();
            }
        }

        private void ApplyFilter()
        {
            IEnumerable<Gig> filteredGigs = _allGigs;

            // Search Text Filter
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filteredGigs = filteredGigs.Where(g => 
                    g.Title.ToLower().Contains(SearchText.ToLower()) || 
                    g.Freelancer.FullName.ToLower().Contains(SearchText.ToLower()));
            }

            // Category Filter
            if (SelectedCategory != null && SelectedCategory.CategoryId != 0)
            {
                filteredGigs = filteredGigs.Where(g => g.CategoryId == SelectedCategory.CategoryId);
            }

            // Price Filter
            if (MinPrice.HasValue)
            {
                filteredGigs = filteredGigs.Where(g => g.Price >= MinPrice.Value);
            }
            if (MaxPrice.HasValue)
            {
                filteredGigs = filteredGigs.Where(g => g.Price <= MaxPrice.Value);
            }

            // Delivery Days Filter
            if (MaxDeliveryDays.HasValue)
            {
                filteredGigs = filteredGigs.Where(g => g.DeliveryDays <= MaxDeliveryDays.Value);
            }

            Gigs = new ObservableCollection<Gig>(filteredGigs.ToList());
        }

        private void ClearFilters(object parameter)
        {
            SearchText = string.Empty;
            SelectedCategory = Categories.FirstOrDefault(c => c.CategoryId == 0);
            MinPrice = null;
            MaxPrice = null;
            MaxDeliveryDays = null;
            ApplyFilter();
        }
    }
}
