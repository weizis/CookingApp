using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using Cooking.DbService;
using Cooking.Model;

namespace Cooking.Views
{
   
    public partial class ResetPasswordWindow : Window
    {
        UserFromDb userFromDb = new UserFromDb();
        private User user;
        public ResetPasswordWindow(User selectedUser)
        {
            InitializeComponent();
            user = selectedUser;
            txtUserName.Text = $"{selectedUser.LastName} {selectedUser.FirstName} {selectedUser.Patronymic}";
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string newPassword = tbNewPassword.Password;
            string resetPassword = tbResetPassword.Password;
            if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(resetPassword))
            {
                MessageBox.Show("Заполните все поля пароля");
                return;
            }
            if (!userFromDb.CheckPassword(newPassword, resetPassword))
            {
                return;
            }
            
            if (MessageBox.Show("Вы уверены что хотите изменить пароль?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                userFromDb.ResetPassword(user.UserId, newPassword);
              
                this.Close();
            }
        }

        private void btnCnacel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
