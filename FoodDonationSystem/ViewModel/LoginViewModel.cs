using FoodDonationSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using FoodDonationSystem.Repositories;
using System.Net;
using System.Threading;
using System.Security.Principal;

namespace FoodDonationSystem.ViewModel
{
    public class LoginViewModel : BaseViewModel
    {
        // Biding between view and view model

        //fields
        private string _username;
        private SecureString _password;
        private string _errorMessage;
        private bool _isViewVisible = true;

        private readonly AdminRepository adminRepository;

        //properties
        public string Username
        {
            get 
            { 
                return _username; 
            }
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }
        public SecureString Password
        {
            get 
            {
                return _password; 
            }
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }
        public string ErrorMessage
        {
            get
            {
                return _errorMessage;
            }
            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }
        public bool IsViewVisible
        {
            get
            {
                return _isViewVisible;
            }
            set
            {
                _isViewVisible = value;
                OnPropertyChanged(nameof(IsViewVisible));
            }
        }

        // Commands
        public ICommand LoginCommand { get;}
        public ICommand RecoverPasswordCommand { get;}
        public ICommand ShowPasswordCommad { get; }
        public ICommand RememberPasswordCommand { get; }

        // Constructor
        public LoginViewModel()
        {
            adminRepository = new AdminRepository();
            LoginCommand = new CommandViewModel(ExecuteLoginCommand, CanExecuteLoginCommand);
            RecoverPasswordCommand = new CommandViewModel(p => ExecuteRecoverPasswordCommand("",""));
        }

        
        private bool CanExecuteLoginCommand(object obj)
        {
            bool validData;
            if (string.IsNullOrWhiteSpace(Username) || Username.Length < 3 || Password == null || Password.Length < 5)
            {
                validData = false;
            }
            else
            {
                validData = true;
            }
            return validData;
        }

        private void ExecuteLoginCommand(object obj)
        {
            var isValidUser = adminRepository.AuthenticateAdmin(new NetworkCredential(Username, Password));
            if (isValidUser) 
            {
                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(Username), null);
                IsViewVisible = false;
            }
            else
            {
                ErrorMessage = "* Invalid Username or Password";
            }
        }

        private void ExecuteRecoverPasswordCommand(string name, string email)
        {
            throw new NotImplementedException();
        }
    }
}
