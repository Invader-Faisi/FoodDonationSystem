using FoodDonationSystem.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FoodDonationSystem.Repositories
{
    public class DonorRepository : RepositoryBase, IRepository<DonorModel, int>
    {
        public void Add(DonorModel model)
        {
            throw new NotImplementedException();
        }

        public void Edit(DonorModel model)
        {
            throw new NotImplementedException();
        }


        public DonorModel GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<DonorModel> GetAll()
        {
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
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
                        yield return donor;
                    }
                }

            }
        }

    }
}
