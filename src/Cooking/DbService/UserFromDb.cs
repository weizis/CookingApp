using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Cooking.Domain;
using Cooking.Model;
using Cooking.Views;
using Npgsql;

namespace Cooking.DbService
{
    public class UserFromDb
    {
        public ObservableCollection<User> LoadUsers()
        {
            ObservableCollection<User> users = new ObservableCollection<User>();
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlQuery = @"SELECT * FROM users ORDER BY username";
                NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection);
                NpgsqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new User((int)reader[0], reader[1].ToString(), reader[2].ToString(), (int)reader[3],
                                    reader[4].ToString(), reader[5].ToString(), reader[6].ToString(), Convert.ToDateTime(reader[7]), reader[8].ToString(), reader[9].ToString(), reader[10].ToString(), reader[11].ToString(), reader[12].ToString(), reader[13].ToString(), reader[14] == DBNull.Value ? (DateTime?)null : (DateTime?)reader[14]));
                }
                reader.Close();
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return users;
        }
       
        public User GetUser(string username, string password)
        {
            User user = null;
            try
            { 
                using (NpgsqlConnection connect = new NpgsqlConnection(DbConnect.connectionStr))
                {
                    connect.Open();
                    string sqlExp = "SELECT * FROM users WHERE username=@username";
                    NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connect);
                    cmd.Parameters.AddWithValue("username", username);
                    NpgsqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        reader.Read();
                        if (password != "")
                        {
                            if (Verification.VerifySHA512Hash(password, (string)reader["Password"]))
                            {
                                user = new User((int)reader[0], reader[1].ToString(), (string)reader["Password"], (int)reader[3],
                                    reader[4].ToString(), reader[5].ToString(), reader[6].ToString(), Convert.ToDateTime(reader[7]), reader[8].ToString(), reader[9].ToString(), reader[10].ToString(), reader[11].ToString(), reader[12].ToString(), reader[13].ToString(), reader[14] == DBNull.Value ? (DateTime?)null : (DateTime?)reader[14]);
                            }
                            else
                            {
                                MessageBox.Show("Неверный пароль");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Нет такого пользователя");
                    }
                    return user;
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
                return user;
            }
        }

        public bool CheckPassword(string password, string passRepeat)
        {
            if (password.Length < 6)
            {
                MessageBox.Show("Длина пароля не может быть меньше 6 символов");
                return false;
            }
            else
            {
                bool f, f1, f2;
                f = f1 = f2 = false;
                for (int i = 0; i < password.Length; i++)
                {
                    if (Char.IsDigit(password[i])) f1 = true;
                    if (Char.IsUpper(password[i])) f2 = true;
                    if (f1 && f2) break;
                }
                if (!(f1 && f2))
                {
                    MessageBox.Show("Пароль должен содержать хотя бы одну цифру и одну заглавную букву!");
                    return f1 && f2;
                }
                else
                {
                    string symbol = "!@#$%^";
                    for (int i = 0; i < password.Length; i++)
                    {
                        for (int j = 0; j < symbol.Length; j++)
                        {
                            if (password[i] == symbol[j]) { f = true; break; }
                        }
                    }
                    if (!f) MessageBox.Show("Пароль должен содержать один из символов !@#$%^");
                    if ((password == passRepeat) && f) return true;
                    else
                    {
                        MessageBox.Show("Неверно подтвержден пароль");
                        return false;
                    }
                }
            }
        }
        public bool CheckUser(string username)
        {
            try
            {
                using (NpgsqlConnection connect = new NpgsqlConnection(DbConnect.connectionStr))
                {
                    connect.Open();
                    string sqlExp = "SELECT username from users where username=@username";
                    NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connect);
                    cmd.Parameters.AddWithValue("username", username);
                    NpgsqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        MessageBox.Show("Такой логин уже есть");
                        return false;
                    }
                    else
                    {
                        reader.Close();
                        return true;
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        public void UserAdd(string username, string password, string firstName, string lastName,
                    string patronymic, DateTime dateOfBirthday, string phone, string address, string email)
        {
            try
            {
                using (NpgsqlConnection connect = new NpgsqlConnection(DbConnect.connectionStr))
                {
                    connect.Open();
                    string sqlExp = @"INSERT INTO users (username, password, role_id, first_name, last_name, patronymic, date_of_birthday, phone, address, email)
                VALUES (@username, @password, @role_id, @first_name, @last_name, @patronymic, @date_of_birthday, @phone, @address, @email)";
                    NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connect);
                    cmd.Parameters.AddWithValue("username", username);
                    cmd.Parameters.AddWithValue("password", Verification.GetSHA512Hash(password)); 
                    cmd.Parameters.AddWithValue("role_id", 3); 
                    cmd.Parameters.AddWithValue("first_name", firstName);
                    cmd.Parameters.AddWithValue("last_name", lastName);
                    cmd.Parameters.AddWithValue("patronymic", patronymic); 
                    cmd.Parameters.AddWithValue("date_of_birthday", dateOfBirthday);
                    cmd.Parameters.AddWithValue("phone", phone ); 
                    cmd.Parameters.AddWithValue("address", address );
                    cmd.Parameters.AddWithValue("email", email);
                    int i = cmd.ExecuteNonQuery();
                    if (i == 1)
                    {
                        MessageBox.Show("Пользователь добавлен");
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void UserUpdateProfil(User user, bool isPasswordChanged)
        {
            try
            {
                using (NpgsqlConnection connect =
                       new NpgsqlConnection(DbConnect.connectionStr))
                {
                    connect.Open();

                    string sqlExp = "CALL update_user_profile(" +
                                    "@p_id_user, " +
                                    "@p_first_name, " +
                                    "@p_last_name, " +
                                    "@p_patronymic, " +
                                    "@p_date_of_birthday, " +
                                   
                                    "@p_address, " +
                                     "@p_phone, " +
                                    "@p_email, " +
                                    "@p_passport_series, " +
                                    "@p_passport_number, " +
                                    "@p_passport_issued_by, " +
                                    "@p_passport_issue_date, " +
                                    "@p_password)";

                    NpgsqlCommand cmd = new NpgsqlCommand(sqlExp, connect);

                    cmd.Parameters.AddWithValue("p_id_user", user.UserId);
                    cmd.Parameters.AddWithValue("p_first_name", user.FirstName);
                    cmd.Parameters.AddWithValue("p_last_name", user.LastName);
                    cmd.Parameters.AddWithValue("p_patronymic", (object?)user.Patronymic ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("p_date_of_birthday", user.DateOfBirthday);

                    cmd.Parameters.AddWithValue("p_phone", (object?)user.Phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("p_address", (object?)user.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("p_email", (object?)user.Email ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("p_passport_series", (object?)user.PassportSeries ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("p_passport_number", (object?)user.PassportNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("p_passport_issued_by", (object?)user.PassportIssuedBy ?? DBNull.Value);
                    var issueDateParam = new NpgsqlParameter(
                        "p_passport_issue_date",
                        NpgsqlTypes.NpgsqlDbType.Timestamp
                    );

                    issueDateParam.Value = user.PassportIssueDate.HasValue
                        ? user.PassportIssueDate.Value
                        : DBNull.Value;

                    cmd.Parameters.Add(issueDateParam);


                    cmd.Parameters.AddWithValue(
                        "p_password",
                        isPasswordChanged
                            ? Verification.GetSHA512Hash(user.Password)
                            : DBNull.Value
                    );

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Профиль успешно обновлён");
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public ObservableCollection<Role> GetRoles()
        {
            ObservableCollection<Role> roles = new ObservableCollection<Role>();
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr))
                {
                    connection.Open();
                    string sqlExp = @"SELECT * FROM roles ORDER BY role_id";
                    NpgsqlCommand command = new NpgsqlCommand(sqlExp, connection);
                    NpgsqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        roles.Add(new Role((int)reader[0], reader[1].ToString()));
                    }
                    reader.Close();
                }
            }
            catch (NpgsqlException ex) {
                MessageBox.Show(ex.Message);
            }
            return roles;
        }
        public void ChangeUserRole(int userId, int newRoleId)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr))
                {
                    connection.Open();
                    string sqlQuery = @"UPDATE users SET role_id = @role_id WHERE id_user = @user_id";
                    NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection);
                    command.Parameters.AddWithValue("role_id", newRoleId);
                    command.Parameters.AddWithValue("user_id",userId);

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected == 1)
                    {
                        MessageBox.Show("Роль пользователя успешно изменена");
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Ошибка при смене роли: {ex.Message}");
            }
        }
        public void DeleteUser(int userId)
        {
            NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr);
            try
            {
                connection.Open();
                string sqlExp = "DELETE from public.users where id_user=@id_user; ";
                NpgsqlCommand command = new NpgsqlCommand(sqlExp, connection);
                command.Parameters.AddWithValue("id_user", userId);
                int i = command.ExecuteNonQuery();
                if(i==1) { MessageBox.Show("Пользователь удален"); }
            }
            catch(NpgsqlException ex) 
            {
                MessageBox.Show(ex.Message);

            }
            connection.Close();
        }
        public void ResetPassword(int userId, string newPassword)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(DbConnect.connectionStr))
                {
                    connection.Open();
                    string sqlExp = @"UPDATE users SET password = @password WHERE id_user = @id_user";
                    NpgsqlCommand command = new NpgsqlCommand(sqlExp, connection);
                    command.Parameters.AddWithValue("password", Verification.GetSHA512Hash(newPassword));
                    command.Parameters.AddWithValue("id_user", userId);
                    int i = command.ExecuteNonQuery();
                    if (i == 1)
                    {
                        MessageBox.Show("Пароль обновлен!");
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
       
    }
}
