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

namespace Cooking.Views
{

    public partial class EditWindow : Window
    {
        public EditWindow()
        {
            InitializeComponent();
        }
        private void EditWindow_Loaded(object sender, RoutedEventArgs e)
        {
            dpBirthday.DisplayDateEnd = DateTime.Today;
            dpIssuedDate.DisplayDateEnd = DateTime.Today;

            tbFirstName.Text = AuthWindow.currentUser.FirstName;
            tbPatronymic.Text = AuthWindow.currentUser.Patronymic;
            tbLastName.Text = AuthWindow.currentUser.LastName;
            dpBirthday.SelectedDate = AuthWindow.currentUser.DateOfBirthday;
            dpIssuedDate.SelectedDate = AuthWindow.currentUser.PassportIssueDate;

            tbPhone.Text = AuthWindow.currentUser.Phone;
            tbAddress.Text = AuthWindow.currentUser.Address;
            tbEmail.Text = AuthWindow.currentUser.Email;
            tbSerial.Text = AuthWindow.currentUser.PassportSeries;
            tbNumber.Text = AuthWindow.currentUser.PassportNumber;
            tbIssuedBy.Text = AuthWindow.currentUser.PassportIssuedBy;
           

            

        }
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true; 

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            PasswordPanel.Visibility = Visibility.Visible;
            btnChangePassword.Visibility = Visibility.Collapsed;
            oldPassword.Password = "";
            password.Password = "";
            confirmPassword.Password = "";
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            bool passportDataEntered =
             !string.IsNullOrWhiteSpace(tbSerial.Text) ||
             !string.IsNullOrWhiteSpace(tbNumber.Text) ||
             !string.IsNullOrWhiteSpace(tbIssuedBy.Text) ||
             dpIssuedDate.SelectedDate != null;

            UserFromDb userFromDb = new UserFromDb();
            if (tbFirstName.Text == "" || tbLastName.Text=="")
            {
                MessageBox.Show("Имя и Фамилия обязательны для заполнения!");
                return;
            }
            if (dpBirthday.SelectedDate == null)
            {
                MessageBox.Show("Дата рождения обязательна");
                return;
            }
          

            if (!IsValidEmail(tbEmail.Text))
            {
                MessageBox.Show("Некорректный адрес электронной почты");
                return;
            }

            AuthWindow.currentUser.FirstName = tbFirstName.Text;
            AuthWindow.currentUser.LastName = tbLastName.Text;
            AuthWindow.currentUser.DateOfBirthday = dpBirthday.SelectedDate.Value;
            AuthWindow.currentUser.Patronymic = tbPatronymic.Text;
            AuthWindow.currentUser.Phone = tbPhone.Text;
            AuthWindow.currentUser.Address = tbAddress.Text;
            AuthWindow.currentUser.Email = tbEmail.Text;


           
            if (passportDataEntered && cbPersonalDataConsent.IsChecked != true)
            {
                MessageBox.Show(
                    "Для сохранения паспортных данных необходимо согласие на обработку персональных данных"
                );
                return;
            }
            if (cbPersonalDataConsent.IsChecked == true)
            {
                AuthWindow.currentUser.PassportSeries = tbSerial.Text;
                AuthWindow.currentUser.PassportNumber = tbNumber.Text;
                AuthWindow.currentUser.PassportIssuedBy = tbIssuedBy.Text;
                AuthWindow.currentUser.PassportIssueDate = dpIssuedDate.SelectedDate;
            }
            else
            {
                AuthWindow.currentUser.PassportSeries = null;
                AuthWindow.currentUser.PassportNumber = null;
                AuthWindow.currentUser.PassportIssuedBy = null;
                AuthWindow.currentUser.PassportIssueDate = null;
            }


            bool isPasswordChanged = PasswordPanel.Visibility == Visibility.Visible;

            if (isPasswordChanged)
            {
                if (oldPassword.Password=="" ||password.Password=="" || confirmPassword.Password =="")
                {
                    MessageBox.Show("Поля пароля не могут быть пустыми!");
                    return;
                }
                if (!Verification.VerifySHA512Hash(oldPassword.Password, AuthWindow.currentUser.Password))
                {
                    MessageBox.Show("Старый пароль неверен!");
                    return;
                }

                if (!userFromDb.CheckPassword(password.Password, confirmPassword.Password))
                {
                    return;
                }

                AuthWindow.currentUser.Password = password.Password;

            }

            userFromDb.UserUpdateProfil(AuthWindow.currentUser, isPasswordChanged);

            this.Close();
        }


        private void btnConsent_Click(object sender, RoutedEventArgs e)
        {
            WordExport.CreateConsent(AuthWindow.currentUser);
        }
    }
}
