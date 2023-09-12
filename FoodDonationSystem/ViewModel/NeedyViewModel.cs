using FoodDonationSystem.Model;
using FoodDonationSystem.Model.SubModels;
using FoodDonationSystem.Repositories;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel
{
    public class NeedyViewModel : BaseViewModel
    {
        //fields
        private readonly NeedyRepository needyRepository;
        private ObservableCollection<NeedyListModel> _needyList;
        private NeedyListModel _selectedNeedy;
        private NeedyModel _needyModel;

        private string _needy_id;
        private string _name;

        private DateTime _date_of_food = DateTime.Now;
        private string _no_of_food_packs;


        //Commands
        public ICommand NeedyDeleteClickedCommand { get; set; }
        public ICommand NeedyUpdateClickedCommand { get; set; }
        public ICommand NeedyRefreshClickedCommand { get; set; }
        public ICommand NeedyItemClickedCommand { get; set; }
        public ICommand FoodIssuedAddClickedCommand { get; set; }


        public NeedyModel NeedyModel
        {
            get { return _needyModel; }
            set
            {
                _needyModel = value;
                OnPropertyChanged(nameof(NeedyModel));
            }
        }

        public NeedyListModel SelectedNeedy
        {
            get { return _selectedNeedy; }
            set
            {
                _selectedNeedy = value;
                OnPropertyChanged(nameof(SelectedNeedy));
            }
        }

        public ObservableCollection<NeedyListModel> NeedyList
        {
            get { return _needyList; }
            set { _needyList = value; OnPropertyChanged(nameof(NeedyList)); }
        }

        public string Needy_Id
        {
            get => _needy_id;
            set
            {
                _needy_id = value;
                OnPropertyChanged(nameof(Needy_Id));
            }
        }
        public string Needy_name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Needy_name));
            }
        }

        public string No_of_food_packs
        {
            get => _no_of_food_packs;
            set
            {
                _no_of_food_packs = value;
                OnPropertyChanged(nameof(_no_of_food_packs));
            }
        }
        public DateTime Date_of_food
        {
            get => _date_of_food;
            set
            {
                _date_of_food = value;
                OnPropertyChanged(nameof(Date_of_food));
               
                
            }
        }
        


        public NeedyViewModel()
        {
            needyRepository = new NeedyRepository();
            _needyList = needyRepository.GetAllByName();

            // initializing the commands
            NeedyItemClickedCommand = new CommandViewModel(ExecuteNeedyItemClickedCommand, CanExecuteNeedyItemClickedCommand);
            NeedyDeleteClickedCommand = new CommandViewModel(ExecuteNeedyDeleteClickedCommand, CanExecuteNeedyDeleteClickedCommand);
            NeedyUpdateClickedCommand = new CommandViewModel(ExecuteNeedyUpdateClickedCommand, CanExecuteNeedyUpdateClickedCommand);
            NeedyRefreshClickedCommand = new CommandViewModel(ExecuteNeedyRefreshClickedCommand);
            FoodIssuedAddClickedCommand = new CommandViewModel(ExecuteFoodIssuedAddClickedCommand, CanExecuteFoodIssuedAddClickedCommand);
        }

        private bool CanExecuteFoodIssuedAddClickedCommand(object obj)
        {
            bool isValidData;

            if (string.IsNullOrWhiteSpace(No_of_food_packs)) 
            {
                isValidData = false;
            }
            else if(Date_of_food == new DateTime())
            {
                isValidData = false;
            } 

            else
            {
                isValidData = true;
            }

            return isValidData;
        }

        private void ExecuteFoodIssuedAddClickedCommand(object obj)
        {
            if (!(Int32.TryParse(No_of_food_packs, out _)))
            {
                MessageBox.Show("No of Food packs should be an Integer", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                FoodReceiverModel new_receiver = new FoodReceiverModel
                {
                    Needy_Id = NeedyModel.Needy_Id,
                    No_of_Food = int.Parse(No_of_food_packs),
                    Date_of_Food = Date_of_food
                };
                var receiver = needyRepository.AddFoodReceiver(new_receiver);

                if (receiver)
                {
                    MessageBox.Show("Food Issued Successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    No_of_food_packs = null;
                    Date_of_food = DateTime.Now;
                }
                else
                {
                    MessageBox.Show("Oops Something went wrong with Database", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            
        }

        private void ExecuteNeedyRefreshClickedCommand(object obj)
        {
            NeedyModel = null;
            NeedyList = new ObservableCollection<NeedyListModel>(needyRepository.GetAllByName());
        }

        private bool CanExecuteNeedyUpdateClickedCommand(object obj)
        {
            return NeedyModel != null;
        }

        private void ExecuteNeedyUpdateClickedCommand(object obj)
        {
            bool updated = needyRepository.Edit(NeedyModel);
            if (updated)
            {
                MessageBox.Show("Needy Details Updated Successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                NeedyModel = null;
                NeedyList = new ObservableCollection<NeedyListModel>(needyRepository.GetAllByName());
            }
            else
            {
                MessageBox.Show("Oops Something went wrong with Database", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanExecuteNeedyDeleteClickedCommand(object obj)
        {
            return NeedyModel != null;
        }

        private void ExecuteNeedyDeleteClickedCommand(object obj)
        {
            bool deleted = needyRepository.Remove(NeedyModel.Needy_Id);
            if (deleted)
            {
                MessageBox.Show("Needy Details Deleted Successfully","Success",MessageBoxButton.OK, MessageBoxImage.Information);                
                NeedyModel = null;
                NeedyList = new ObservableCollection<NeedyListModel>(needyRepository.GetAllByName());
            }
            else
            {
                MessageBox.Show("Oops Something went wrong with Database", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanExecuteNeedyItemClickedCommand(object obj)
        {
            return _selectedNeedy != null;
        }

        private void ExecuteNeedyItemClickedCommand(object obj)
        {
            NeedyModel = needyRepository.GetById(_selectedNeedy.Needy_Id);
        }
    }
}
