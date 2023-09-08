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
    public class StoresViewModel : BaseViewModel
    {
        // Fields
        private readonly StoreRepository storeRepository;
        private ObservableCollection<StoresModel> _stores;

        public ObservableCollection<StoresModel> Stores
        {
            get { return _stores; }
            set { _stores = value; OnPropertyChanged(nameof(Stores)); }
        }

        public StoresViewModel()
        {
            storeRepository = new StoreRepository();
            _stores = storeRepository.GetAll();
        }
    }
}
