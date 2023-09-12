using FoodDonationSystem.Model;
using FoodDonationSystem.Repositories;
using System.Windows;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel.SubViewModel
{
    public class AddNeedyViewModel: BaseViewModel
    {
        // Binding between view and viewmodel
        //Fields
        private readonly NeedyRepository needyRepository;
        private string _first_name;
        private string _last_name;
        private string _address;
        private string _needyType;

        //Commands
        public ICommand NeedyAddClickedCommand { get; set; }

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
        public string Address
        {
            get => _address;
            set
            {
                _address = value;
                OnPropertyChanged(nameof(Address));
            }
        }

        public string Needy_Type
        {
            get
            {
                return _needyType;
            }
            set
            {
                _needyType = value;
                OnPropertyChanged(nameof(Needy_Type));
            }
        }

        public AddNeedyViewModel()
        {
            needyRepository = new NeedyRepository();
            NeedyAddClickedCommand = new CommandViewModel(ExecuteNeedyAddClickedCommand, CanExecuteNeedyAddClickedCommand);
        }

        private bool CanExecuteNeedyAddClickedCommand(object obj)
        {
            bool isValidData;

            if (string.IsNullOrWhiteSpace(First_name) ||
                string.IsNullOrWhiteSpace(Last_name) ||
                string.IsNullOrWhiteSpace(Needy_Type) ||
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

        private void ExecuteNeedyAddClickedCommand(object obj)
        {
            NeedyModel new_needy = new NeedyModel
            {
                First_name = First_name,
                Last_name = Last_name,
                Address = Address,
                Needy_type = Needy_Type
            };
            var needy = needyRepository.Add(new_needy);

            if (needy)
            {
                MessageBox.Show("Needy Added Successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                First_name = "";
                Last_name = "";
                Address = "";
                Needy_Type = "";
            }
            else
            {
                MessageBox.Show("Oops Something went wrong with Database", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
