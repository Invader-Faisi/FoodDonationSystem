using FoodDonationSystem.Model;
using FoodDonationSystem.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;

namespace FoodDonationSystem.ViewModel.SubViewModel
{
    public class AddStoreViewModel: BaseViewModel
    {
        // Binding between view and viewmodel
        //Fields
        private readonly StoreRepository storeRepository;
        private string _store_name;
        private string _store_location;
        private string _capacity;

        //Commands
        public ICommand StoreAddClickedCommand { get; set; }

        public string Store_name
        {
            get => _store_name;
            set
            {
                _store_name = value;
                OnPropertyChanged(nameof(Store_name));
            }
        }
        public string Store_location
        {
            get => _store_location;
            set
            {
                _store_location = value;
                OnPropertyChanged(nameof(Store_location));
            }
        }
        public string Capacity
        {
            get => _capacity;
            set
            {
                _capacity = value;
                OnPropertyChanged(nameof(Capacity));
            }
        }

        public AddStoreViewModel()
        {
            storeRepository = new StoreRepository();
            StoreAddClickedCommand = new CommandViewModel(ExecuteStoreAddClickedCommand, CanExecuteStoreAddClickedCommand);
        }

        private bool CanExecuteStoreAddClickedCommand(object obj)
        {
            bool isValidData;

            if (string.IsNullOrWhiteSpace(Store_name) ||
                string.IsNullOrWhiteSpace(Store_location) || string.IsNullOrWhiteSpace(Capacity))
            {
                isValidData = false;
            }
            else
            {
                isValidData= true;
            }

            return isValidData;
        }

        private void ExecuteStoreAddClickedCommand(object obj)
        {
            if(!(Int32.TryParse(Capacity, out _)))
            {
                MessageBox.Show("Capacity should be an Integer", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                StoresModel new_store = new StoresModel
                {
                    Store_name = Store_name,
                    Store_location = Store_location,
                    Capacity = int.Parse(Capacity)
                };
                var store = storeRepository.Add(new_store);

                if (store)
                {
                    MessageBox.Show("Store Added Successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    Store_name = "";
                    Store_location = "";
                    Capacity = "";
                }
                else
                {
                    MessageBox.Show("Oops Something went wrong with Database", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            
        }
    }
}
