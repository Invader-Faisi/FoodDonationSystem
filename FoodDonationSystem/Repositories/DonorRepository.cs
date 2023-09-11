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
using FoodDonationSystem.Model.SubModels;
using System.Diagnostics;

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
                    connection.Close();
                }
                catch(Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }
            }           

            return result;
        }

        public bool Edit(DonorModel model)
        {
            bool result = false;

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "UPDATE [Donors] SET First_name=@first_name, Last_name=@last_name, Contact=@contact, Address=@address WHERE Donor_Id=@id";
                    command.Parameters.AddWithValue("@first_name", model.First_name);
                    command.Parameters.AddWithValue("@last_name", model.Last_name);
                    command.Parameters.AddWithValue("@contact", model.Contact);
                    command.Parameters.AddWithValue("@address", model.Address);
                    command.Parameters.AddWithValue("@id", model.Donor_Id);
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


        public DonorModel GetById(int id)
        {
            DonorModel donor = new DonorModel();

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "SELECT * FROM [Donors] WHERE Donor_Id=@id";
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            donor.Donor_Id = Convert.ToInt32(reader["Donor_Id"]);
                            donor.First_name = reader["First_name"].ToString();
                            donor.Last_name = reader["Last_name"].ToString();
                            donor.Contact = reader["Contact"].ToString();
                            donor.Address = reader["Address"].ToString();                            
                        }
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }

            }
            return donor;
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
                    command.CommandText = "DELETE FROM [Donors] WHERE Donor_Id = @id";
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
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }                    

            }
            return donors;
        }

        public ObservableCollection<DonorListModel> GetAllByName()
        {
            ObservableCollection<DonorListModel> donors = new ObservableCollection<DonorListModel>();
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
                            DonorListModel donor = new DonorListModel
                            {
                                Donor_Id = Convert.ToInt32(reader["Donor_Id"]),
                                Donor_name = reader["First_name"].ToString() + " " + reader["Last_name"].ToString()
                            };
                            donors.Add(donor);
                        }
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }

            }
            return donors;
        }

        public bool AddDonorDonation(DonorDonationModel model)
        {
            bool result = false;

            using (var connection = GetConnection())
            using (var command = new SqlCommand())
            {
                try
                {
                    connection.Open();
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO [Donations] (No_of_Food_Packs,Type_of_Food,Donor_Id) VALUES (@no_of_food_packs,@type_of_food,@donor_id)";
                    command.Parameters.AddWithValue("@no_of_food_packs", model.No_of_Food_Packs);
                    command.Parameters.AddWithValue("@type_of_food", model.Type_of_Food);
                    command.Parameters.AddWithValue("@donor_id", model.Donor_Id);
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
