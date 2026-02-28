using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cooking.Model;
using Npgsql;
using System.Windows;
using Cooking.Domain;

namespace Cooking.DbService
{
    internal class ProductFromDb
    {
        public ObservableCollection<Product> LoadProducts()
        {
            ObservableCollection<Product> products = new ObservableCollection<Product>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlExp = @"SELECT * FROM product ORDER BY product";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    products.Add(new Product(
                        (int)reader[0],
                        reader[1].ToString(),
                        reader[2].ToString(),
                        reader[3].ToString(),
                        reader[4].ToString()
                    ));
                }
                reader.Close();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            connection.Close();
            return products;
        }
        public void ProductAdd(string productName, string proteins, string fats, string carbohydrates)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr))
                {
                    connection.Open();
                    string sqlExp = @"INSERT INTO product (product, proteins, fats, carbohydrates)
                    VALUES ( @product, @proteins, @fats, @carbohydrates)";
                    NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connection);
                    cmd.Parameters.AddWithValue("product", productName);

                    cmd.Parameters.AddWithValue("proteins", Convert.ToInt32(proteins));
                    cmd.Parameters.AddWithValue("fats", Convert.ToInt32(fats));
                    cmd.Parameters.AddWithValue("carbohydrates", Convert.ToInt32(carbohydrates));
                    int i = cmd.ExecuteNonQuery();
                    if (i == 1)
                    {
                        MessageBox.Show("Продукт добавлен");
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void DeleteProduct(int productId)
        {
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                if (IsProductUsed(productId))
                {
                    MessageBox.Show("Продукт используется и не может быть удален");
                    return;
                }
                connection.Open();
                string sqlExp = "DELETE from public.product where id_product = @id_product; ";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connection);
                cmd.Parameters.AddWithValue("@id_product", productId);
                int i = cmd.ExecuteNonQuery();
                if (i == 1)
                {
                    MessageBox.Show("Продукт удален");
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            connection.Close();
        }

        public bool IsProductUsed(int productId)
        {
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlExp = "SELECT COUNT(*) FROM content_dish WHERE id_product = @productId ";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connection);
                cmd.Parameters.AddWithValue("@productId", productId);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            connection.Close();
            return true;
        }
    }
}
