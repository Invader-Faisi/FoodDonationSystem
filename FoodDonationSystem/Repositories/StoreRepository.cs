using FoodDonationSystem.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDonationSystem.Repositories
{
    internal class StoreRepository : RepositoryBase, IRepository<StoresModel, int>
    {
        public bool Add(StoresModel model)
        {
            throw new NotImplementedException();
        }

        public bool Edit(StoresModel model)
        {
            throw new NotImplementedException();
        }

        public ObservableCollection<StoresModel> GetAll()
        {
            ObservableCollection<StoresModel> stores = new ObservableCollection<StoresModel>();
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT * FROM [Stores]";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        StoresModel store = new StoresModel
                        {
                            Store_Id = Convert.ToInt32(reader["Store_Id"]),
                            Store_name = reader["Store_name"].ToString(),
                            Store_location = reader["Store_location"].ToString(),
                            Capacity = Convert.ToInt32(reader["Capacity"])
                        };
                        stores.Add(store);
                    }
                }
            }
            return stores;
        }

        public StoresModel GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Remove(int id)
        {
            throw new NotImplementedException();
        }
    }
}
