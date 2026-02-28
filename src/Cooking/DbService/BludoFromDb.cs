using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Cooking.Model;
using System.Collections.ObjectModel;
using Npgsql;

namespace Cooking.DbService
{
    public class BludoFromDb
    {
        public ObservableCollection<Bludo> LoadBludos()
        {
            ObservableCollection<Bludo> bludos = new ObservableCollection<Bludo>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlQuery = @"SELECT d.id_dish, d.dish, t.type_of, b.base, d.yield, d.dish_image FROM dish d 
                INNER JOIN type_of_dish t ON d.type_of = t.id_type_of 
                INNER JOIN base_of_dish b ON d.base = b.id_base
                ORDER BY d.dish";
                NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    bludos.Add(new Bludo((int)reader[0], reader[1].ToString(), reader[2].ToString(), reader[3].ToString(),
                        ((int)reader[4]), reader[5].ToString()));
                }
                reader.Close();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return bludos;
        }

        public ObservableCollection<Bludo> GetBludos(string typeName)
        {
            ObservableCollection<Bludo> bludos = new ObservableCollection<Bludo>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlQuery = "SELECT d.id_dish, d.dish, t.type_of, b.base, d.yield, d.dish_image FROM dish d INNER JOIN type_of_dish t ON d.type_of = t.id_type_of INNER JOIN base_of_dish b ON d.base = b.id_base WHERE t.type_of = @typeName";
                NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection);
                command.Parameters.AddWithValue("@typeName", typeName);
                NpgsqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    bludos.Add(new Bludo((int)reader[0], reader[1].ToString(), reader[2].ToString(), reader[3].ToString(),
                        ((int)reader[4]), reader[5].ToString()));
                }
                reader.Close();

            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            connection.Close();
            return bludos;
        }
        
        
        public ObservableCollection<SostavBluda> GetBludoSostav(int dishId)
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
        public void AddNewBludo(Bludo newBludo, List<SostavBluda> sostavBludas, int idCategory, string picture)
        {
            NpgsqlConnection connect = new NpgsqlConnection(DbConnect.connectionStr);
            connect.Open();
            NpgsqlTransaction transaction = connect.BeginTransaction();
            NpgsqlCommand cmd = connect.CreateCommand();
            cmd.Transaction = transaction;
            try
            {
                cmd.CommandText = "insert into public.dish ( dish, type_of, base, yield, dish_image) " +
                    "values (@dish, @category, @base, @weight, @picPath)";
                cmd.Parameters.AddWithValue("@dish", newBludo.BludoName);
                cmd.Parameters.AddWithValue("@category", idCategory);
                cmd.Parameters.AddWithValue("@base", newBludo.BaseId);
                cmd.Parameters.AddWithValue("@weight", newBludo.Weight);
                cmd.Parameters.AddWithValue("@picPath", picture);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "select MAX(id_dish) from public.dish";
                int idBluda = Convert.ToInt32(cmd.ExecuteScalar());
                //MessageBox.Show(idBluda.ToString());

                for (int i = 0; i < sostavBludas.Count; i++)
                {
                    cmd.CommandText = $"INSERT INTO public.content_dish(id_dish, id_product, weight) " +
                        $" values ({idBluda}, (select public.product.id_product from public.product where product='{sostavBludas[i].ProductName}')," +
                        $"{sostavBludas[i].Weight})";
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show($"Блюдо добавлено!");
                transaction.Commit();
                connect.Close();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
                transaction.Rollback();
            }

        }
        public void BludoAdd(string bludoName, string category, string basic, string weight, string image)
        {
            try
            {
                using (NpgsqlConnection connect = new NpgsqlConnection(DbConnect.connectionStr))
                {
                    connect.Open();
                    string sqlExp = @"INSERT INTO dish (dish, type_of, base, yield, dish_image)
                    VALUES (@dish, @type_of, @base, @yield, @dish_image)";
                    NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connect);
                    cmd.Parameters.AddWithValue("dish", bludoName);
                    cmd.Parameters.AddWithValue("type_of", category);
                    cmd.Parameters.AddWithValue("base", basic);
                    cmd.Parameters.AddWithValue("yield", weight);
                    cmd.Parameters.AddWithValue("dish_image", image);
                    int i = cmd.ExecuteNonQuery();
                    if (i == 1)
                    {
                        MessageBox.Show("Блюдо добавлено!");
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void DeleteBludo(int dishId)
        {
            try
            {
                using (NpgsqlConnection connect = new NpgsqlConnection(DbConnect.connectionStr))
                {
                    connect.Open();
                    string sqlExp = "CALL delete_dish(@p_id_dish)";
                    NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connect);
                    cmd.Parameters.AddWithValue("p_id_dish", dishId);
                    int i = cmd.ExecuteNonQuery();
                    if (i == 1)
                    {
                        MessageBox.Show("Блюдо удалено");
                    }


                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public ObservableCollection<Bludo> FilterBludosByCategory(string categoryName)
        {
            ObservableCollection<Bludo> bludos = new ObservableCollection<Bludo>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlExp = @"SELECT d.id_dish, d.dish, t.type_of, b.base, d.yield, d.dish_image 
                         FROM dish d 
                         INNER JOIN type_of_dish t ON d.type_of = t.id_type_of 
                         INNER JOIN base_of_dish b ON d.base = b.id_base
                         WHERE t.type_of = @categoryName";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connection);
                cmd.Parameters.AddWithValue("@categoryName", categoryName);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    bludos.Add(new Bludo((int)reader[0], reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), (int)reader[4], reader[5].ToString()));
                }
                reader.Close();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            connection.Close();
            return bludos;
        }
        public int GetBludoCount()
        {
            int count = 0;

            using (NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr))
            {
                try
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM dish";
                    NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);
                    count = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (NpgsqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            return count;
        }

    }
}
