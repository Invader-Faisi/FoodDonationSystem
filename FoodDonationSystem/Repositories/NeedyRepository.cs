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
    public class NeedyRepository : RepositoryBase, IRepository<NeedyModel, int>
    {
        public bool Add(NeedyModel model)
        {
            throw new NotImplementedException();
        }

        public bool Edit(NeedyModel model)
        {
            throw new NotImplementedException();
        }

        public ObservableCollection<NeedyModel> GetAll()
        {
            ObservableCollection<NeedyModel> needys = new ObservableCollection<NeedyModel>();
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "SELECT * FROM [Needy]";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            NeedyModel needy = new NeedyModel
                            {
                                Needy_Id = Convert.ToInt32(reader["Needy_Id"]),
                                First_name = reader["First_name"].ToString(),
                                Last_name = reader["Last_name"].ToString(),
                                Needy_type = reader["Needy_type"].ToString(),
                                Address = reader["Address"].ToString()
                            };
                            needys.Add(needy);
                        }
                    }
                }catch (Exception ex) 
                {
                    throw new Exception(ex.ToString());
                }               

            }
            return needys;
        }

        public NeedyModel GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Remove(int id)
        {
            throw new NotImplementedException();
        }
    }
}
