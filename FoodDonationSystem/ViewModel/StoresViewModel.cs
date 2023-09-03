using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel
{
    public class StoresViewModel : BaseViewModel
    {
        // Commands
        public ICommand StoresSearchCommand { get; }

        public StoresViewModel()
        {
            // Initialize commands
            StoresSearchCommand = new CommandViewModel(ExecuteStoresSearchCommand);
        }

        private void ExecuteStoresSearchCommand(object obj)
        {

        }
    }
}
