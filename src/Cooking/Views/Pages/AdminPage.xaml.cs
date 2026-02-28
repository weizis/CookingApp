using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Cooking.DbService;
using Cooking.Model;


namespace Cooking.Views.Pages
{
    
    public partial class AdminPage : Page
    {
        ObservableCollection<User> listUsers = new ObservableCollection<User>();
        UserFromDb userFromDb = new UserFromDb();
        private User selectedUser;

        public AdminPage()
        {
            InitializeComponent();
            AllUsers();
            LoadRoles();
        }
        private void AllUsers()
        {
           listUsers = userFromDb.LoadUsers();
            dgUsers.ItemsSource = listUsers;
        }
        private void LoadRoles()
        {
            ObservableCollection<Role> roles = userFromDb.GetRoles();
            cmbRoleAP.ItemsSource = roles;
            cmbRoleAP.DisplayMemberPath = "RoleName";
            cmbRoleAP.SelectedValuePath = "RoleId";
        }
        private void dgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedUser = dgUsers.SelectedItem as User;
            if (selectedUser != null)
            {
                {
                    tbLastNameAP.Text = selectedUser.LastName;
                    tbFirstNameAP.Text = selectedUser.FirstName;
                    tbPatronymicAP.Text = selectedUser.Patronymic;
                    dpBirthdayAP.SelectedDate = selectedUser.DateOfBirthday;
                    tbPhoneAP.Text = selectedUser.Phone;
                    tbAddressAP.Text = selectedUser.Address;
                    cmbRoleAP.SelectedValue = selectedUser.RoleId;
                   
                }
            }
           
        }

        private void btnAddAP_Click(object sender, RoutedEventArgs e)
        {
            RegWindow registrationWindow = new RegWindow();
            registrationWindow.ShowDialog();
            AllUsers();
        }

        private void btnChangeRole_Click(object sender, RoutedEventArgs e)
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для смены роли");
                return;
            }

            if (cmbRoleAP.SelectedItem == null)
            {
                MessageBox.Show("Выберите новую роль");
                return;
            }
            try
            {
                Role selectedRole = cmbRoleAP.SelectedItem as Role;
                int newRoleId = selectedRole.RoleId;
                userFromDb.ChangeUserRole(selectedUser.UserId, newRoleId);
                AllUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteAP_Click(object sender, RoutedEventArgs e)
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для удаления");
                return;
            }

            if (selectedUser.UserId == AuthWindow.currentUser.UserId)
            {
                MessageBox.Show("Нельзя удалить самого себя");
                return;
            }
            try
            {
                userFromDb.DeleteUser(selectedUser.UserId);
                AllUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении пользователя: {ex.Message}");
            }
        }

        private void btnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для сброса пароля");
                return;
            }
            
            ResetPasswordWindow resetWindow = new ResetPasswordWindow(selectedUser);
            resetWindow.ShowDialog();
        }

        



     
    }
}
