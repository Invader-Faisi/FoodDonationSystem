using FoodDonationSystem.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FoodDonationSystem.Repositories
{
    public class AdminRepository : RepositoryBase, IAdminRepository
    {
        public void Add(AdminModel adminModel)
        {
            throw new NotImplementedException();
        }

        public bool AuthenticateAdmin(NetworkCredential credential)
        {
            bool validAdmin;
            using( var connection = GetConnection() )
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT * FROM [Admin] WHERE Username=@username and [Password]=@password";
                command.Parameters.Add("@username", SqlDbType.NVarChar).Value=credential.UserName;
                command.Parameters.Add("@password", SqlDbType.NVarChar).Value = credential.Password;    
                validAdmin = command.ExecuteScalar() == null ? false : true;

            }
            return validAdmin;
        }

        public void Edit(AdminModel adminModel)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<AdminModel> GetByAll()
        {
            throw new NotImplementedException();
        }

        public AdminModel GetByUsername(string username)
        {
            AdminModel admin = null;
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT * FROM [Admin] WHERE Username=@username";
                command.Parameters.Add("@username", SqlDbType.NVarChar).Value = username;
                using(var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        admin = new AdminModel()
                        {
                            Admin_Id = reader[0].ToString(),
                            First_name = reader[1].ToString(),
                            Last_name = reader[2].ToString(),
                            Username = reader[3].ToString(),
                            Address = reader[4].ToString(),
                            Password = string.Empty,
                        };
                    }
                }

            }
            return admin;
        }

        public AdminModel GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }
    }
}
