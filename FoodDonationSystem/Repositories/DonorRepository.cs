using FoodDonationSystem.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace FoodDonationSystem.Repositories
{
    public class DonorRepository : RepositoryBase, IRepository<DonorModel, int>
    {
        public bool Add(DonorModel model)
        {
            bool result = false;

            using(var connection = GetConnection())
            using(var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO [Donors] (First_name,Last_name,Contact,Address ) " +
                        "VALUES (@first_name,@last_name,@contact,@address)";
                    command.Parameters.AddWithValue("@first_name", model.First_name);
                    command.Parameters.AddWithValue("@last_name", model.Last_name);
                    command.Parameters.AddWithValue("@contact", model.Contact);
                    command.Parameters.AddWithValue("@address", model.Address);
                    int inserted = command.ExecuteNonQuery();

                    if (inserted > 0)
                    {
                        result = true;
                    }
                }
                catch(Exception ex)
                {
                    throw new Exception(ex.ToString());
                }
                

            }

            return result;
        }

        public bool Edit(DonorModel model)
        {
            throw new NotImplementedException();
        }


        public DonorModel GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Remove(int id)
        {
            throw new NotImplementedException();
        }

        public ObservableCollection<DonorModel> GetAll()
        {
            ObservableCollection<DonorModel> donors = new ObservableCollection<DonorModel>();            
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "SELECT * FROM [Donors]";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DonorModel donor = new DonorModel
                            {
                                Donor_Id = Convert.ToInt32(reader["Donor_Id"]),
                                First_name = reader["First_name"].ToString(),
                                Last_name = reader["Last_name"].ToString(),
                                Contact = reader["Contact"].ToString(),
                                Address = reader["Address"].ToString()
                            };
                            donors.Add(donor);
                        }
                    }
                }catch (Exception ex)
                {
                    throw new Exception(ex.ToString());
                }                    

            }
            return donors;
        }

    }
}
