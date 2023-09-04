using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FoodDonationSystem.Model
{
    internal interface IRepository<TModel, TId>
    {
        void Add(TModel model);
        void Edit(TModel model);
        void Remove(TId id);
        TModel GetById(TId id);
        IEnumerable<TModel> GetAll();
    }
}
