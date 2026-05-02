using System;
using System.Windows.Input;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Services;
using EAD_FreelanceMarketplace.Helpers;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private string _email;
        private string _password; // In a real app, use SecureString or bypass binding for security. Keeping it string for simplicity here.
        private string _errorMessage;

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public ICommand GoToSignupCommand { get; }

        public Action CloseAction { get; set; }
        public Action OpenSignupAction { get; set; }
        public Action OpenMainAction { get; set; }

        public LoginViewModel()
        {
            _authService = new AuthService();
            LoginCommand = new RelayCommand(Login, CanLogin);
            GoToSignupCommand = new RelayCommand(GoToSignup);
        }

        private bool CanLogin(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);
        }

        private void Login(object parameter)
        {
            try
            {
                ErrorMessage = string.Empty;
                var user = _authService.Login(Email, Password);

                if (user != null)
                {
                    SessionManager.CurrentUser = user;
                    OpenMainAction?.Invoke();
                    CloseAction?.Invoke();
                }
                else
                {
                    ErrorMessage = "Invalid email or password.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void GoToSignup(object parameter)
        {
            OpenSignupAction?.Invoke();
            CloseAction?.Invoke();
        }
    }
}
