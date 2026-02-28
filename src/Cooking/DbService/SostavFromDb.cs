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
    internal class SostavFromDb
    {
        public ObservableCollection<SostavBluda> GetSostavBludas(int dishId)
        {

            ObservableCollection<SostavBluda> composition = new ObservableCollection<SostavBluda>();
            NpgsqlConnection connect = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connect.Open();
                string sqlExp = @"SELECT c.id_dish, c.id_product, c.weight, p.product
                    FROM content_dish c
                    LEFT JOIN product p ON c.id_product = p.id_product
                    WHERE c.id_dish = @dishId ORDER BY p.product";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connect);
                cmd.Parameters.AddWithValue("@dishId", dishId);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    composition.Add(new SostavBluda((int)reader[0], (int)reader[1], (int)reader[2], reader[3].ToString()));
                }
                reader.Close();

            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            connect.Close();
            return composition;
        }
        public void DeleteSostav(SostavBluda sostav)
        {
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlQuery = "DELETE from public.content_dish where id_dish = @id_dish AND id_product = @id_product";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, connection);
                cmd.Parameters.AddWithValue("id_dish", sostav.DishId);
                cmd.Parameters.AddWithValue("id_product", sostav.ProductId);
                int i = cmd.ExecuteNonQuery();
                if (i == 1)
                {
                    MessageBox.Show("Продукт удален из состава");
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    
}
