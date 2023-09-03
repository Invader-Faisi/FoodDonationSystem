using FontAwesome.Sharp;
using FoodDonationSystem.Model;
using FoodDonationSystem.Repositories;
using System;
using System.Threading;
using System.Windows;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        // fields
        private AdminAccountModel _currentAdminAccount;
        private IAdminRepository adminRepository;

        private BaseViewModel _currentChildView;
        private string _caption;
        private IconChar _icon;



        public AdminAccountModel CurrentAdminAccount
        {
            get { return _currentAdminAccount; }
            set
            {
                _currentAdminAccount = value;
                OnPropertyChanged(nameof(CurrentAdminAccount));
            }
        }

        public BaseViewModel CurrentChildView
        {
            get { return _currentChildView; }
            set
            {
                _currentChildView = value;
                OnPropertyChanged(nameof(CurrentChildView));
            }
        }
        public string Caption
        {
            get { return _caption; }
            set
            {
                _caption = value;
                OnPropertyChanged(nameof(Caption));
            }
        }
        public IconChar Icon
        {
            get { return _icon; }
            set
            {
                _icon = value;
                OnPropertyChanged(nameof(Icon));
            }
        }

        // Commands
        public ICommand ShowDashboardViewCommand { get; }
        public ICommand ShowNeedyViewCommand { get; }   
        public ICommand ShowDonorViewCommand { get; }
        public ICommand ShowStoresViewCommand { get; }

        public MainViewModel()
        {
            adminRepository = new AdminRepository();
            CurrentAdminAccount = new AdminAccountModel();

            // Initialize commands
            ShowDashboardViewCommand = new CommandViewModel(ExecuteShowDashboardViewCommand);
            ShowNeedyViewCommand = new CommandViewModel(ExecuteShowNeedyViewCommand);
            ShowDonorViewCommand = new CommandViewModel(ExecuteShowDonorViewCommand);
            ShowStoresViewCommand = new CommandViewModel(ExecuteShowStoresViewCommand);

            // Default View
            ExecuteShowDashboardViewCommand(null);

            //Loading Admin names etc.
            LoadCurrentAdminData();
        }

        private void ExecuteShowStoresViewCommand(object obj)
        {
            CurrentChildView = new StoresViewModel();
            Caption = "Stores";
            Icon = IconChar.Store;
        }

        private void ExecuteShowDonorViewCommand(object obj)
        {
            CurrentChildView = new DonorViewModel();
            Caption = "Needy";
            Icon = IconChar.Donate;
        }

        private void ExecuteShowNeedyViewCommand(object obj)
        {
            CurrentChildView = new NeedyViewModel();
            Caption = "Donors";
            Icon = IconChar.PeopleLine;
        }

        private void ExecuteShowDashboardViewCommand(object obj)
        {
            CurrentChildView = new DashboardViewModel();
            Caption = "Dashboard";
            Icon = IconChar.PieChart;
        }

        private void LoadCurrentAdminData()
        {
            var admin = adminRepository.GetByUsername(Thread.CurrentPrincipal.Identity.Name);
            if (admin != null)
            {
                CurrentAdminAccount.Username = admin.Username;
                CurrentAdminAccount.DisplayName = $"Welcome Mr. {admin.First_name} {admin.Last_name}";
                CurrentAdminAccount.ProfilePicture = null;

               
            }
            else
            {
                CurrentAdminAccount.DisplayName = "Invalid User, Not Logged In"; ;
            }
        }
    }
}
