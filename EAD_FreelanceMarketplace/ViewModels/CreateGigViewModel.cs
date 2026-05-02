using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Helpers;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class CreateGigViewModel : BaseViewModel
    {
        private readonly GigService _gigService;
        
        private string _title;
        private string _description;
        private decimal _price;
        private int _deliveryDays;
        private Category _selectedCategory;
        private ObservableCollection<Category> _categories;
        private string _errorMessage;
        private string _successMessage;

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public int DeliveryDays
        {
            get => _deliveryDays;
            set { _deliveryDays = value; OnPropertyChanged(); }
        }

        public Category SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set { _categories = value; OnPropertyChanged(); }
        }
        
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public string SuccessMessage
        {
            get => _successMessage;
            set { _successMessage = value; OnPropertyChanged(); }
        }

        public ICommand CreateGigCommand { get; }

        public CreateGigViewModel()
        {
            _gigService = new GigService();
            LoadCategories();
            CreateGigCommand = new RelayCommand(CreateGig, CanCreateGig);
        }

        private void LoadCategories()
        {
            try
            {
                Categories = new ObservableCollection<Category>(_gigService.GetCategories());
            }
            catch
            {
                // handle DB not ready yet gracefully
                Categories = new ObservableCollection<Category>();
            }
        }

        private bool CanCreateGig(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Title) && 
                   !string.IsNullOrWhiteSpace(Description) && 
                   Price > 0 && DeliveryDays > 0 && SelectedCategory != null;
        }

        private void CreateGig(object parameter)
        {
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            try
            {
                var gig = new Gig
                {
                    FreelancerId = SessionManager.CurrentUser.UserId,
                    CategoryId = SelectedCategory.CategoryId,
                    Title = Title,
                    Description = Description,
                    Price = Price,
                    DeliveryDays = DeliveryDays,
                    Status = "Active",
                    CreatedAt = DateTime.Now
                };

                _gigService.AddGig(gig);

                SuccessMessage = "Gig successfully created!";
                Title = "";
                Description = "";
                Price = 0;
                DeliveryDays = 0;
                SelectedCategory = null;
            }
            catch (Exception ex)
            {
                ErrorMessage = "Failed to create gig: " + ex.Message;
            }
        }
    }
}
