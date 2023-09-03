using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel
{
    public class DonorViewModel:BaseViewModel
    {
        // Commands
        public ICommand DonorSearchCommand { get; }

        public DonorViewModel()
        {
            // Initialize commands
            DonorSearchCommand = new CommandViewModel(ExecuteDonorSearchCommand);
        }

        private void ExecuteDonorSearchCommand(object obj)
        {
            
        }
    }
}
