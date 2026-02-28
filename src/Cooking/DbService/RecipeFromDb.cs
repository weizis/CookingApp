using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using Cooking.Model;
using System.Windows;
using System.Collections.ObjectModel;

namespace Cooking.DbService
{
    public class RecipeFromDb
    {
        public List<Recipe> GetRecipes()
        {
            List<Recipe> recipes = new List<Recipe>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlExp = "SELECT * FROM recipe";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connection);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    recipes.Add(new Recipe((int)reader[0], reader[1].ToString()));
                }
                reader.Close();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return recipes;
        }
        public bool RecipeExists(int dishId)
        {
            using var connection = new NpgsqlConnection(DbConnect.connectionStr);
            connection.Open();

            string sql = "SELECT 1 FROM recipe WHERE id_dish = @id LIMIT 1";
            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", dishId);

            return cmd.ExecuteScalar() != null;
        }

        public Recipe GetRecipeByDishId(int dishId)
        {
            List<Recipe> recipes = new List<Recipe>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlExp = "SELECT id_dish, recipe FROM recipe WHERE id_dish = @id";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connection);
                cmd.Parameters.AddWithValue("@id", dishId);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    recipes.Add(new Recipe((int)reader[0], reader[1].ToString()));
                }
                reader.Close();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            
            connection.Close();
            return recipes.FirstOrDefault();


        }
        public ObservableCollection<Bludo> GetBludoWithoutRecipe()
        {
            ObservableCollection<Bludo> bludos = new ObservableCollection<Bludo>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlQuery = @"SELECT d.id_dish, d.dish, t.type_of, b.base, d.yield, d.dish_image FROM dish d 
                INNER JOIN type_of_dish t ON d.type_of = t.id_type_of 
                INNER JOIN base_of_dish b ON d.base = b.id_base
                LEFT JOIN recipe r ON r.id_dish = d.id_dish
                WHERE r.id_dish IS NULL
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
        public void AddRecipe(Recipe recipe)
        {
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlExp = "INSERT INTO recipe(id_dish, recipe) VALUES (@id_dish, @recipe)";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connection);
                cmd.Parameters.AddWithValue("@id_dish", recipe.DishId);
                cmd.Parameters.AddWithValue("@recipe", recipe.RecipeText);
                int i = cmd.ExecuteNonQuery();
                if (i == 1) { MessageBox.Show("Рецепт добавлен"); }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void EditRecipe(Recipe recipe)
        {

            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlExp = "UPDATE recipe SET recipe = @recipe WHERE id_dish = @id_dish";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connection);
                cmd.Parameters.AddWithValue("@id_dish", recipe.DishId);
                cmd.Parameters.AddWithValue("@recipe", recipe.RecipeText);
                int i = cmd.ExecuteNonQuery();
                if (i == 1) { MessageBox.Show("Рецепт обновлен"); }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void DeleteRecipe(Recipe recipe)
        {
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlExp = "DELETE FROM public.recipe WHERE id_dish = @id_dish";
                NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connection);
                cmd.Parameters.AddWithValue("@id_dish", recipe.DishId);
                int i = cmd.ExecuteNonQuery();
                if (i==1) { MessageBox.Show("Рецепт удален"); }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
