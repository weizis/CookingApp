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
using Cooking.Domain;
using Cooking.Model;

namespace Cooking.Views
{
    public partial class AuthWindow : Window
    {
        UserFromDb userFromDb = new UserFromDb();
        public static User currentUser { get; set; } = null;

        public AuthWindow()
        {
            InitializeComponent();

        }


        private void btnAuth_Click(object sender, RoutedEventArgs e)
        {
            if (agreeCheckBox.IsChecked != true)
            {
                MessageBox.Show(
                    "Для входа в программу необходимо согласиться с правилами использования",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(username.Text) ||
                string.IsNullOrWhiteSpace(password.Password))
            {
                MessageBox.Show("Введите данные");
                return;
            }

            currentUser = userFromDb.GetUser(username.Text, password.Password);

            
            if (currentUser != null)
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
                return; 
            }
            btnAuth.IsEnabled = false;

            CaptchaFrom captcha = new CaptchaFrom();
            bool? result = captcha.ShowDialog();

            btnAuth.IsEnabled = true;

            if (result != true)
            {
                MessageBox.Show("CAPTCHA не пройдена");
            }
        }
        private void btnRegistration_Click(object sender, RoutedEventArgs e)
        {
            RegWindow regWindow = new RegWindow();
            regWindow.Show();
        }
    }
}
