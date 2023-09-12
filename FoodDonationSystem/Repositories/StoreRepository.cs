using FoodDonationSystem.Model;
using FoodDonationSystem.Model.SubModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDonationSystem.Repositories
{
    internal class StoreRepository : RepositoryBase, IRepository<StoresModel, int>
    {
        public bool Add(StoresModel model)
        {
            bool result = false;

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO [Stores] (Store_name,Store_location,Capacity) " +
                        "VALUES (@store_name,@store_location,@capacity)";
                    command.Parameters.AddWithValue("@store_name", model.Store_name);
                    command.Parameters.AddWithValue("@store_location", model.Store_location);
                    command.Parameters.AddWithValue("@capacity", model.Capacity);
                    int inserted = command.ExecuteNonQuery();

                    if (inserted > 0)
                    {
                        result = true;
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }
            }

            return result;
        }

        public bool Edit(StoresModel model)
        {
            bool result = false;

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "UPDATE [Stores] SET Store_name=@store_name, Store_location=@store_location, Capacity=@capacity WHERE Store_Id=@id";
                    command.Parameters.AddWithValue("@store_name", model.Store_name);
                    command.Parameters.AddWithValue("@Store_location", model.Store_location);
                    command.Parameters.AddWithValue("@Capacity", model.Capacity);
                    command.Parameters.AddWithValue("@id", model.Store_Id);
                    int updated = command.ExecuteNonQuery();

                    if (updated > 0)
                    {
                        result = true;
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }
            }
            return result;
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
            StoresModel store = new StoresModel();

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "SELECT * FROM [Stores] WHERE Store_Id=@id";
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            store.Store_Id = Convert.ToInt32(reader["Store_Id"]);
                            store.Store_name = reader["Store_name"].ToString();
                            store.Store_location = reader["Store_location"].ToString();
                            store.Capacity = Convert.ToInt32(reader["Capacity"]);
                        }
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }

            }
            return store;
        }

        public bool Remove(int id)
        {
            bool deleted = false;
            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "DELETE FROM [Stores] WHERE Store_Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        deleted = true;
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }

            }
            return deleted;
        }
        public ObservableCollection<StoresListModel> GetAllByName()
        {
            ObservableCollection<StoresListModel> stores = new ObservableCollection<StoresListModel>();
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
                        StoresListModel store = new StoresListModel
                        {
                            Store_Id = Convert.ToInt32(reader["Store_Id"]),
                            Store_name = reader["Store_name"].ToString() + " (" + reader["Store_location"].ToString()+")"
                        };
                        stores.Add(store);
                    }
                }
            }
            return stores;
        }
        public bool AddStoreage(StoreageModel model)
        {
            bool result = false;

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO [Storeage] (Store_Id,No_of_Food_Packs,Type_of_Food) VALUES (@store_id,@no_of_food_packs,@type_of_food)";
                    command.Parameters.AddWithValue("@no_of_food_packs", model.No_of_Food_Packs);
                    command.Parameters.AddWithValue("@type_of_food", model.Type_of_Food);
                    command.Parameters.AddWithValue("@store_id", model.Store_Id);
                    int inserted = command.ExecuteNonQuery();

                    if (inserted > 0)
                    {
                        result = true;
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }
            }

            return result;
        }
    }
}
