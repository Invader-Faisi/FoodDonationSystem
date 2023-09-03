using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel
{
    public class NeedyViewModel : BaseViewModel
    {
        // Commands
        public ICommand NeedySearchCommand { get; }

        public NeedyViewModel()
        {
            // Initialize commands
            NeedySearchCommand = new CommandViewModel(ExecuteNeedySearchCommand);
        }

        private void ExecuteNeedySearchCommand(object obj)
        {

        }
    }
}
