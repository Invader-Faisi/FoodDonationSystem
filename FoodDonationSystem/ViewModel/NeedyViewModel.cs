using FoodDonationSystem.Model;
using FoodDonationSystem.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FoodDonationSystem.ViewModel
{
    public class NeedyViewModel : BaseViewModel
    {
        //fields
        private readonly NeedyRepository needyRepository;
        private ObservableCollection<NeedyModel> _needy;

        public ObservableCollection<NeedyModel> Needy
        {
            get { return _needy; }
            set { _needy = value; OnPropertyChanged(nameof(Needy)); }
        }

        public NeedyViewModel()
        {
            needyRepository = new NeedyRepository();
            _needy = needyRepository.GetAll();
        }
    }
}
