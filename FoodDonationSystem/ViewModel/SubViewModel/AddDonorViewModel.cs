using FoodDonationSystem.Model;
using FoodDonationSystem.Repositories;
using System.Windows;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel.SubViewModel
{
    public class AddDonorViewModel: BaseViewModel
    {
        // Binding between view and viewmodel
        //Fields
        private readonly DonorRepository donorRepository;
        private string _first_name;
        private string _last_name;
        private string _contact;
        private string _address;

        //Commands
        public ICommand DonorAddClickedCommand { get; set; }

        public string First_name
        {
            get => _first_name;
            set
            {
                _first_name = value;
                OnPropertyChanged(nameof(First_name));
            }
        }
        public string Last_name
        {
            get => _last_name;
            set
            {
                _last_name = value;
                OnPropertyChanged(nameof(Last_name));
            }
        }
        public string Contact
        {
            get => _contact;
            set
            {
                _contact = value;
                OnPropertyChanged(nameof(Contact));
            }
        }
        public string Address
        {
            get => _address;
            set
            {
                _address = value;
                OnPropertyChanged(nameof(Address));
            }
        }

        public AddDonorViewModel()
        {
            donorRepository = new DonorRepository();
            DonorAddClickedCommand = new CommandViewModel(ExecuteDonorAddClickedCommand, CanExecuteDonorAddClickedCommand);
        }

        private bool CanExecuteDonorAddClickedCommand(object obj)
        {
            bool isValidData;

            if (string.IsNullOrWhiteSpace(First_name) ||
                string.IsNullOrWhiteSpace(Last_name) ||
                string.IsNullOrWhiteSpace(Contact) ||
                string.IsNullOrWhiteSpace(Address))
            {
                isValidData = false;
            }
            else
            {
                isValidData = true;
            }

            return isValidData;
        }

        private void ExecuteDonorAddClickedCommand(object obj)
        {
            DonorModel new_donor = new DonorModel
            {
                First_name = First_name,
                Last_name = Last_name,
                Contact = Contact,
                Address = Address
            };
            var donor = donorRepository.Add(new_donor);

            if (donor)
            {
                MessageBox.Show("Donor Added Successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                First_name = "";
                Last_name = "";
                Contact = "";
                Address = "";
            }
            else
            {
                MessageBox.Show("Oops Something went wrong with Database", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
