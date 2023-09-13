using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDonationSystem.Repositories
{
    public class GeneralRepository : RepositoryBase
    {
        public int GetDonors()
        {
            int donors;
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT COUNT(*) FROM [Donors]";
                donors = (int)command.ExecuteScalar();
                connection.Close();
            }
            return donors;
        }
        public int GetNeedies()
        {
            int needies;
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT COUNT(*) FROM [Needy]";
                needies = (int)command.ExecuteScalar();
                connection.Close();
            }
            return needies;
        }
        public int GetStores()
        {
            int stores;
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT COUNT(*) FROM [Stores]";
                stores = (int)command.ExecuteScalar();
                connection.Close();
            }
            return stores;
        }


        public int GetDonorsDonations()
        {
            int donors;
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT COUNT(DISTINCT Donor_Id) FROM [Donations]";
                donors = (int)command.ExecuteScalar();
                connection.Close();
            }
            return donors;
        }
        public int GetNeedyReceived()
        {
            int needies;
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT COUNT(DISTINCT Needy_Id) FROM [Receivers]";
                needies = (int)command.ExecuteScalar();
                connection.Close();
            }
            return needies;
        }
        public int GetStoreStoreage()
        {
            int stores;
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT COUNT(DISTINCT Store_Id) FROM [Storeage]";
                stores = (int)command.ExecuteScalar();
                connection.Close();
            }
            return stores;
        }


        public double GetRemainingCapacityofStoreage()
        {
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT SUM(Capacity) FROM [Stores]";
                object capacityResult = command.ExecuteScalar();
                if (capacityResult != DBNull.Value && double.TryParse(capacityResult.ToString(), out double capacity))
                {
                    command.CommandText = "SELECT SUM(No_of_Food_Packs) FROM [Storeage]";
                    object storeageResult = command.ExecuteScalar();

                    if (storeageResult != DBNull.Value && double.TryParse(storeageResult.ToString(), out double storeage))
                    {
                        connection.Close();

                        if (capacity != 0)
                        {
                            double result = (storeage / capacity) * 100;
                            return result;
                        }
                    }
                }
            }
            return 0;
        }
    }
}
