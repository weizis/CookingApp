using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Cooking.Model;
using Npgsql;

namespace Cooking.DbService
{
    internal class CategoryFromDb
    {
        public ObservableCollection<Category> LoadCategory()
        {
            ObservableCollection<Category> categories = new ObservableCollection<Category>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlQuery = @"SELECT id_type_of, type_of FROM type_of_dish ORDER BY id_type_of";
                NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    categories.Add(new Category((int)reader[0], reader[1].ToString()));
                }
                reader.Close();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return categories;

        }
       
    }
}
