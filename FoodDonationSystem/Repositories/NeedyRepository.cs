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
    public class NeedyRepository : RepositoryBase, IRepository<NeedyModel, int>
    {
        public bool Add(NeedyModel model)
        {
            bool result = false;

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO [Needy] (First_name,Last_name,Address,Needy_type ) " +
                        "VALUES (@first_name,@last_name,@address,@needy_type)";
                    command.Parameters.AddWithValue("@first_name", model.First_name);
                    command.Parameters.AddWithValue("@last_name", model.Last_name);
                    command.Parameters.AddWithValue("@address", model.Address);
                    command.Parameters.AddWithValue("@needy_type", model.Needy_type);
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

        public bool Edit(NeedyModel model)
        {
            bool result = false;

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "UPDATE [Needy] SET First_name=@first_name, Last_name=@last_name, Address=@address, Needy_type=@needy_type WHERE Needy_Id=@id";
                    command.Parameters.AddWithValue("@first_name", model.First_name);
                    command.Parameters.AddWithValue("@last_name", model.Last_name);
                    command.Parameters.AddWithValue("@address", model.Address);
                    command.Parameters.AddWithValue("@needy_type", model.Needy_type);
                    command.Parameters.AddWithValue("@id", model.Needy_Id);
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
            NeedyModel needy = new NeedyModel();

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "SELECT * FROM [Needy] WHERE Needy_Id=@id";
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            needy.Needy_Id = Convert.ToInt32(reader["Needy_Id"]);
                            needy.First_name = reader["First_name"].ToString();
                            needy.Last_name = reader["Last_name"].ToString();
                            needy.Needy_type = reader["Needy_Type"].ToString();
                            needy.Address = reader["Address"].ToString();
                        }
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }

            }
            return needy;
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
                    command.CommandText = "DELETE FROM [Needy] WHERE Needy_Id = @id";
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

        public ObservableCollection<NeedyListModel> GetAllByName()
        {
            ObservableCollection<NeedyListModel> needyList = new ObservableCollection<NeedyListModel>();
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
                            NeedyListModel needy = new NeedyListModel
                            {
                                Needy_Id = Convert.ToInt32(reader["Needy_Id"]),
                                Needy_name = reader["First_name"].ToString() + " " + reader["Last_name"].ToString()
                            };
                            needyList.Add(needy);
                        }
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }

            }
            return needyList;
        }

        public bool AddFoodReceiver(FoodReceiverModel model)
        {
            bool result = false;

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO [Receivers] (Needy_Id,Date_of_Food,No_of_Food) VALUES (@needy_id,@date_of_food,@no_of_food)";
                    command.Parameters.AddWithValue("@needy_id", model.Needy_Id);
                    command.Parameters.AddWithValue("@date_of_food", model.Date_of_Food);
                    command.Parameters.AddWithValue("@no_of_food", model.No_of_Food);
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
