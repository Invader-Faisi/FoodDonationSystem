using FoodDonationSystem.Model;
using FoodDonationSystem.Model.SubModels;
using FoodDonationSystem.Repositories;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel
{
    public class StoresViewModel : BaseViewModel
    {
        // Fields
        private readonly StoreRepository storeRepository;
        private ObservableCollection<StoresListModel> _storesList;
        private StoresListModel _selectedStore;
        private StoresModel storesModel;

        private string _store_id;
        private string _name;

        private string _no_of_food_packs;
        private string _type_of_food;

        //Commands
        public ICommand StoreDeleteClickedCommand { get; set; }
        public ICommand StoreUpdateClickedCommand { get; set; }
        public ICommand StoreRefreshClickedCommand { get; set; }
        public ICommand StoreItemClickedCommand { get; set; }
        public ICommand StoreageAddClickedCommand { get; set; }

        public ObservableCollection<StoresListModel> StoresList
        {
            get { return _storesList; }
            set { _storesList = value; OnPropertyChanged(nameof(StoresList)); }
        }

        public StoresListModel SelectedStore
        {
            get => _selectedStore; 
            set
            {
                _selectedStore = value; OnPropertyChanged(nameof(SelectedStore));
            }
        }
        public StoresModel StoresModel
        {
            get => storesModel; 
            set
            {
                storesModel = value; OnPropertyChanged(nameof(StoresModel));
            }
        }
        public string Store_Id
        {
            get => _store_id; 
            set
            {
                _store_id = value; OnPropertyChanged(nameof(Store_Id));
            }
        }
        public string Name
        {
            get => _name; 
            set
            {
                _name = value; OnPropertyChanged(nameof(Name));
            }
        }
        public string No_of_food_packs
        {
            get => _no_of_food_packs; 
            set
            {
                _no_of_food_packs = value; OnPropertyChanged(nameof(No_of_food_packs));
            }
        }
        public string Type_of_food
        {
            get => _type_of_food; 
            set
            {
                _type_of_food = value; OnPropertyChanged(nameof(Type_of_food));
            }
        }

        public StoresViewModel()
        {
            storeRepository = new StoreRepository();
            _storesList = storeRepository.GetAllByName();

            StoreItemClickedCommand = new CommandViewModel(ExecuteStoreClickedCommand, CanExecuteStoreClickedCommand);
            StoreRefreshClickedCommand = new CommandViewModel(ExecuteStoreRefreshClickedCommand);
            StoreDeleteClickedCommand = new CommandViewModel(ExecuteStoreDeleteClickedCommand, CanExecuteStoreDeleteClickedCommand);
            StoreUpdateClickedCommand = new CommandViewModel(ExecuteStoreUpdateClickedCommand, CanExecuteStoreUpdateClickedCommand);
            StoreageAddClickedCommand = new CommandViewModel(ExecuteStoreageAddClickedCommand, CanExecuteStoreageAddClickedCommand);

        }

        private bool CanExecuteStoreClickedCommand(object obj)
        {
            return _selectedStore != null;
        }

        private void ExecuteStoreClickedCommand(object obj)
        {
            StoresModel = storeRepository.GetById(_selectedStore.Store_Id);
        }

        private void ExecuteStoreRefreshClickedCommand(object obj)
        {
            StoresModel = null;
            StoresList = new ObservableCollection<StoresListModel>(storeRepository.GetAllByName());
        }

        private bool CanExecuteStoreDeleteClickedCommand(object obj)
        {
            return StoresModel != null;
        }

        private void ExecuteStoreDeleteClickedCommand(object obj)
        {
            bool deleted = storeRepository.Remove(StoresModel.Store_Id);

            if (deleted)
            {
                MessageBox.Show("Donor deleted Successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                StoresModel = null;
                StoresList = new ObservableCollection<StoresListModel>(storeRepository.GetAllByName());
            }
            else
            {
                MessageBox.Show("Oops somthing went wrong with database", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanExecuteStoreUpdateClickedCommand(object obj)
        {
            return StoresModel != null;
        }

        private void ExecuteStoreUpdateClickedCommand(object obj)
        {
            bool updated = storeRepository.Edit(StoresModel);
            if (updated)
            {
                MessageBox.Show("Donor updated Successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                StoresModel = null;
                StoresList = new ObservableCollection<StoresListModel>(storeRepository.GetAllByName());
            }
            else
            {
                MessageBox.Show("Oops somthing went wrong with database", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanExecuteStoreageAddClickedCommand(object obj)
        {
            bool isValidData;

            if (string.IsNullOrWhiteSpace(No_of_food_packs) || string.IsNullOrWhiteSpace(Type_of_food))
            {
                isValidData = false;
            }
            else
            {
                isValidData= true;
            }

            return isValidData;
        }

        private void ExecuteStoreageAddClickedCommand(object obj)
        {
            if (!(Int32.TryParse(No_of_food_packs, out _)))
            {
                MessageBox.Show("No of Food packs should be an Integer", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                StoreageModel new_storeage = new StoreageModel
                {
                    Store_Id = StoresModel.Store_Id,
                    No_of_Food_Packs = int.Parse(No_of_food_packs),
                    Type_of_Food = Type_of_food
                };
                var storeage = storeRepository.AddStoreage(new_storeage);

                if (storeage)
                {
                    MessageBox.Show("Storeage Added Successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    No_of_food_packs = null;
                    Type_of_food = null;
                }
                else
                {
                    MessageBox.Show("Oops somthing went wrong with database", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            
        }
    }
}
