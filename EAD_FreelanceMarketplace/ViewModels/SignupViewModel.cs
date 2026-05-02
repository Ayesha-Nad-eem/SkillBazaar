using System;
using System.Collections.Generic;
using System.Windows.Input;
using EAD_FreelanceMarketplace.Commands;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.Services;

namespace EAD_FreelanceMarketplace.ViewModels
{
    public class SignupViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        
        private string _fullName;
        private string _email;
        private string _password;
        private string _phone;
        private string _selectedRole;
        private string _errorMessage;

        public string FullName
        {
            get => _fullName;
            set { _fullName = value; OnPropertyChanged(); }
        }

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

        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(); }
        }

        public List<string> Roles { get; } = new List<string> { "Client", "Freelancer" };

        public string SelectedRole
        {
            get => _selectedRole;
            set { _selectedRole = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand SignupCommand { get; }
        public ICommand GoToLoginCommand { get; }

        public Action CloseAction { get; set; }
        public Action OpenLoginAction { get; set; }

        public SignupViewModel()
        {
            _authService = new AuthService();
            SelectedRole = Roles[0]; // Default to Client
            SignupCommand = new RelayCommand(Signup, CanSignup);
            GoToLoginCommand = new RelayCommand(GoToLogin);
        }

        private bool CanSignup(object parameter)
        {
            return !string.IsNullOrWhiteSpace(FullName) && 
                   !string.IsNullOrWhiteSpace(Email) && 
                   !string.IsNullOrWhiteSpace(Password);
        }

        private void Signup(object parameter)
        {
            ErrorMessage = string.Empty;

            // Validation: Phone must be exactly 11 digits
            if (!System.Text.RegularExpressions.Regex.IsMatch(Phone ?? "", @"^\d{11}$"))
            {
                ErrorMessage = "Phone number must be exactly 11 digits.";
                return;
            }

            // Validation: Password must be min 8 chars, containing letters and numbers
            if (!System.Text.RegularExpressions.Regex.IsMatch(Password ?? "", @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d@$!%*?&]{8,}$"))
            {
                ErrorMessage = "Password must be at least 8 characters long and contain both letters and numbers.";
                return;
            }
            
            var user = new User
            {
                FullName = FullName,
                Email = Email,
                Phone = Phone,
                Role = SelectedRole
            };

            var success = _authService.Signup(user, Password);

            if (success)
            {
                // Navigate back to login on success
                OpenLoginAction?.Invoke();
                CloseAction?.Invoke();
            }
            else
            {
                ErrorMessage = "Email is already registered.";
            }
        }

        private void GoToLogin(object parameter)
        {
            OpenLoginAction?.Invoke();
            CloseAction?.Invoke();
        }
    }
}
