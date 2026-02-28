using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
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
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace Cooking.Views
{
    public partial class RegWindow : Window
    {
        UserFromDb userFromDb = new UserFromDb();
        public RegWindow()
        {
            InitializeComponent();
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                MailAddress addr = new MailAddress(email);
                return true;
            }
            catch
            {
                return false;
            }
        }
        private void btnRegistration_Click(object sender, RoutedEventArgs e)
        {
           
            if (tbFirstName.Text == "" || tbLastName.Text == "" || tbLogin.Text == "" || tbPassword.Password == "" || tbAcceptPswd.Password == "" || tbEmail.Text == "")
            {
                MessageBox.Show("Необходимо заполнить все поля!");
                return;
            }
            if (!IsValidEmail(tbEmail.Text))
            {
                MessageBox.Show("Введите корректный адрес электронной почты");
                tbEmail.Focus();
                return;
            }
            bool rez = userFromDb.CheckPassword(tbPassword.Password, tbAcceptPswd.Password);
            if (!rez) return;
            else
            if (userFromDb.CheckUser(tbLogin.Text))
            {
                userFromDb.UserAdd(tbLogin.Text, tbPassword.Password, tbFirstName.Text, tbLastName.Text, "", DateTime.Now, "", "", tbEmail.Text);
                SendEmail(tbEmail.Text, tbLogin.Text, tbPassword.Password);
                MessageBox.Show("Регистрация успешна!");
                this.Close();
            }
            else return;
        }
        private void SendEmail(string toEmail, string login, string password)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("deadinsideking421@gmail.com");
            mail.To.Add(toEmail);
            mail.Subject = "Регистрация в Cooking";
            mail.Body = $"Здравствуйте! Вы успешно зарегистрировались." + $"Логин: {login}" + $" Пароль: {password}";
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("deadinsideking421@gmail.com", "ocaqetblnretlbdl");
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string password = GeneratePassword();
            tbPassword.Password = password;
            tbAcceptPswd.Password = password;
        }
        public string GeneratePassword()
        {
            string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string lower = "abcdefghijklmnopqrstuvwxyz";
            string digits = "0123456789";
            string symbols = "!@#$%^";
            Random random = new Random();
            string password = "";

            password += upper[random.Next(upper.Length)];
            password += digits[random.Next(digits.Length)];
            password += symbols[random.Next(symbols.Length)];
            while (password.Length < 8)
            {
                string all = upper + lower + digits + symbols;
                password += all[random.Next(all.Length)];
            }

            return password;
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
