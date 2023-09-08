using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FoodDonationSystem.Model
{
    public interface IRepository<TModel, TId>
    {
        bool Add(TModel model);
        bool Edit(TModel model);
        bool Remove(TId id);
        TModel GetById(TId id);
        ObservableCollection<TModel> GetAll();
    }
}
