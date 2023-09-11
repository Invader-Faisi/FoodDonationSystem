using FoodDonationSystem.Model;
using FoodDonationSystem.Model.SubModels;
using FoodDonationSystem.Repositories;
using FoodDonationSystem.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel
{
    public class DonorViewModel : BaseViewModel
    {
        // Binding between view and viewmodel
        //Fields
        private readonly DonorRepository donorRepository;
        private ObservableCollection<DonorListModel> _donorsList;
        private DonorListModel _selectedDonor;
        private DonorModel _donorModel;

        private string _donor_id;
        private string _name;
        private string _message;
        private string _donationMessage;

        private string _no_of_food_packs;
        private string _type_of_food;

        //Commands
        public ICommand DonorDeleteClickedCommand { get; set; }
        public ICommand DonorUpdateClickedCommand { get; set; }
        public ICommand DonorRefreshClickedCommand { get; set; }
        public ICommand DonorItemClickedCommand { get; set; }
        public ICommand DonationAddClickedCommand { get;set; }


        public DonorModel DonorModel
        {
            get { return _donorModel; }
            set
            {
                _donorModel = value;
                OnPropertyChanged(nameof(DonorModel));
            }
        }

        public DonorListModel SelectedDonor
        {
            get { return _selectedDonor; }
            set
            {
                _selectedDonor = value;
                OnPropertyChanged(nameof(SelectedDonor));
            }
        }

        public ObservableCollection<DonorListModel> DonorsList
        {
            get { return _donorsList; }
            set { _donorsList = value; OnPropertyChanged(nameof(DonorsList)); }
        }

        public string Donor_Id
        {
            get => _donor_id;
            set
            {
                _donor_id = value;
                OnPropertyChanged(nameof(Donor_Id));
            }
        }
        public string Donor_name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Donor_name));
            }
        }

        public string Message
        {
            get
            {
                return _message;
            }
            set
            {
                _message = value;
                OnPropertyChanged(nameof(Message));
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
        public string Type_of_food
        {
            get => _type_of_food; 
            set
            {
                _type_of_food = value;
                OnPropertyChanged(nameof(Type_of_food));
            }
        }
        public string DonationMessage
        {
            get
            {
                return _donationMessage;
            }
            set
            {
                _donationMessage = value;
                OnPropertyChanged(nameof(DonationMessage));
            }
        }
        public DonorViewModel()
        {
            donorRepository = new DonorRepository();
            _donorsList = donorRepository.GetAllByName();

            DonorItemClickedCommand = new CommandViewModel(ExecuteDonorClickedCommand, CanExecuteDonorClickedCommand);
            DonorRefreshClickedCommand = new CommandViewModel(ExecuteDonorRefreshClickedCommand);
            DonorDeleteClickedCommand = new CommandViewModel(ExecuteDonorDeleteClickedCommand, CanExecuteDonorDeleteClickedCommand);
            DonorUpdateClickedCommand = new CommandViewModel(ExecuteDonorUpdateClickedCommand, CanExecuteDonorUpdateClickedCommand);
            DonationAddClickedCommand = new CommandViewModel(ExecuteDonationAddClickedCommand, CanExecuteDonationAddClickedCommand);
        }

        private bool CanExecuteDonationAddClickedCommand(object obj)
        {
            bool isValidData;

            if (string.IsNullOrWhiteSpace(No_of_food_packs) || string.IsNullOrWhiteSpace(Type_of_food))
            {
                isValidData = false;
            }
            else
            {
                if (int.TryParse(No_of_food_packs, out _))
                {
                    isValidData = true;
                }
                else
                {
                    DonationMessage = "* Number of Pack Should be an Integer";
                    isValidData = false;
                }
                
            }

            return isValidData;
        }

        private void ExecuteDonationAddClickedCommand(object obj)
        {
            DonorDonationModel new_donation = new DonorDonationModel
            {
                Donor_Id = DonorModel.Donor_Id,
                No_of_Food_Packs = int.Parse(No_of_food_packs),
                Type_of_Food = Type_of_food
            };
            var donation = donorRepository.AddDonorDonation(new_donation);

            if (donation)
            {
                DonationMessage = "Donation Added Successfully";
                No_of_food_packs = null;
                Type_of_food = null;
            }
            else
            {
                DonationMessage = "Ops Something went wrong!!!";
            }
        }

        private bool CanExecuteDonorUpdateClickedCommand(object obj)
        {
            return DonorModel != null;
        }

        private void ExecuteDonorUpdateClickedCommand(object obj)
        {
            bool updated = donorRepository.Edit(DonorModel);
            if (updated)
            {
                Message = "Donor record Updated Successfully";
                DonorModel = null;
                DonorsList = new ObservableCollection<DonorListModel>(donorRepository.GetAllByName());
            }
            else
            {
                Message = "Ops Something went wrong!!!";
            }

        }

        private bool CanExecuteDonorDeleteClickedCommand(object obj)
        {
            return DonorModel != null;
        }

        private void ExecuteDonorDeleteClickedCommand(object obj)
        {
            bool deleted = donorRepository.Remove(DonorModel.Donor_Id);

            if (deleted)
            {
                Message = "Donor record Deleted Successfully";
                DonorModel = null;
                DonorsList = new ObservableCollection<DonorListModel>(donorRepository.GetAllByName());
            }
            else
            {
                Message = "Ops Something went wrong!!!";
            }
        }

        private void ExecuteDonorRefreshClickedCommand(object obj)
        {
            DonorModel = null;
            Message = null;
            DonationMessage = null;
            DonorsList = new ObservableCollection<DonorListModel>(donorRepository.GetAllByName());
        }

        private bool CanExecuteDonorClickedCommand(object obj)
        {
            return _selectedDonor != null;
        }

        private void ExecuteDonorClickedCommand(object obj)
        {
            DonorModel = donorRepository.GetById(_selectedDonor.Donor_Id);
        }

    }
}
