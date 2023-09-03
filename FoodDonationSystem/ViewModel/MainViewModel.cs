using FoodDonationSystem.Model;
using FoodDonationSystem.Repositories;
using System.Threading;
using System.Windows;

namespace FoodDonationSystem.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        // fields
        private AdminAccountModel _currentAdminAccount;
        private IAdminRepository adminRepository;

        public AdminAccountModel CurrentAdminAccount
        {
            get { return _currentAdminAccount; }
            set
            {
                _currentAdminAccount = value;
                OnPropertyChanged(nameof(CurrentAdminAccount));
            }
        }

        public MainViewModel()
        {
            adminRepository = new AdminRepository();
            CurrentAdminAccount = new AdminAccountModel();
            LoadCurrentAdminData();
        }

        private void LoadCurrentAdminData()
        {
            var admin = adminRepository.GetByUsername(Thread.CurrentPrincipal.Identity.Name);
            if (admin != null)
            {
                CurrentAdminAccount.Username = admin.Username;
                CurrentAdminAccount.DisplayName = $"Welcome Mr. {admin.First_name} {admin.Last_name} ;";
                CurrentAdminAccount.ProfilePicture = null;

               
            }
            else
            {
                CurrentAdminAccount.DisplayName = "Invalid User, Not Logged In"; ;
            }
        }
    }
}
