using FoodDonationSystem.Model;
using FoodDonationSystem.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel
{
    public class DonorViewModel : BaseViewModel
    {
        //Fields

        private readonly DonorRepository donorRepository;
        private IEnumerable<DonorModel> _donors;

        public IEnumerable<DonorModel> Donors 
        {
            get { return _donors; }    
            set { _donors = value; OnPropertyChanged(nameof(Donors)); }
        }

        // Commands
        public ICommand DonorSearchCommand { get; }


        public DonorViewModel()
        {
            donorRepository = new DonorRepository();
            _donors = donorRepository.GetAll();
            // Initialize commands
            DonorSearchCommand = new CommandViewModel(ExecuteDonorSearchCommand);
        }

        private void ExecuteDonorSearchCommand(object obj)
        {

        }
    }
}
