using System.Collections.ObjectModel;
using System.Windows.Input;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Helpers;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class ManageGigsViewModel : BaseViewModel
    {
        private readonly GigService _gigService;
        private ObservableCollection<Gig> _gigs;
        private Gig _selectedGig;
        private string _feedbackMessage;

        public ObservableCollection<Gig> Gigs
        {
            get => _gigs;
            set { _gigs = value; OnPropertyChanged(); }
        }

        public Gig SelectedGig
        {
            get => _selectedGig;
            set { _selectedGig = value; OnPropertyChanged(); }
        }

        public string FeedbackMessage
        {
            get => _feedbackMessage;
            set { _feedbackMessage = value; OnPropertyChanged(); }
        }

        public ICommand LoadGigsCommand { get; }
        public ICommand DeleteGigCommand { get; }
        public ICommand UpdateGigCommand { get; }

        public ManageGigsViewModel()
        {
            _gigService = new GigService();
            LoadGigsCommand = new RelayCommand(LoadGigs);
            DeleteGigCommand = new RelayCommand(DeleteGig, CanDeleteGig);
            UpdateGigCommand = new RelayCommand(UpdateGig, CanUpdateGig);
            
            LoadGigs(null);
        }

        private void LoadGigs(object parameter)
        {
            FeedbackMessage = string.Empty;
            try
            {
                var userGigs = _gigService.GetGigsByFreelancer(SessionManager.CurrentUser.UserId);
                Gigs = new ObservableCollection<Gig>(userGigs);
            }
            catch
            {
                // DB not ready
                Gigs = new ObservableCollection<Gig>();
                FeedbackMessage = "Could not load gigs. The database might not be available.";
            }
        }

        private bool CanUpdateGig(object parameter)
        {
            return SelectedGig != null;
        }

        private void UpdateGig(object parameter)
        {
            if (SelectedGig != null)
            {
                try
                {
                    using (var context = new EAD_FreelanceMarketplace.Data.AppDbContext())
                    {
                        var dbGig = context.Gigs.Find(SelectedGig.GigId);
                        if (dbGig != null)
                        {
                            dbGig.Title = SelectedGig.Title;
                            dbGig.Price = SelectedGig.Price;
                            dbGig.DeliveryDays = SelectedGig.DeliveryDays;
                            
                            context.SaveChanges();
                            FeedbackMessage = "Gig updated successfully.";
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    FeedbackMessage = "Error updating gig: " + ex.Message;
                }
            }
        }

        private bool CanDeleteGig(object parameter)
        {
            return SelectedGig != null;
        }

        private void DeleteGig(object parameter)
        {
            if (SelectedGig != null)
            {
                try
                {
                    _gigService.DeleteGig(SelectedGig.GigId);
                    FeedbackMessage = $"Gig '{SelectedGig.Title}' has been deleted.";
                    LoadGigs(null); // Refresh the list
                }
                catch (System.Exception ex)
                {
                    FeedbackMessage = "Error deleting gig: " + ex.Message;
                }
            }
        }
    }
}
