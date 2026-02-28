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
    internal class BasicFromDb
    {
        public ObservableCollection<Basic> LoadBasics()
        {
            ObservableCollection<Basic> basics = new ObservableCollection<Basic>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlQuery = @"SELECT id_base, base FROM base_of_dish ORDER BY id_base";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    basics.Add(new Basic((int)reader[0], reader[1].ToString()));
                }
                reader.Close();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return basics;
        }

    }

}

