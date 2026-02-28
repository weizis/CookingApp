using System.Windows;
using Cooking.Services;

namespace Cooking.Views
{
    public partial class CaptchaFrom : Window
    {
        private readonly CaptchaService captchaService = new CaptchaService();

        public CaptchaFrom()
        {
            InitializeComponent();
            captchaService.Generate(CaptchaCanvas);
        }

        private void CheckCaptcha_Click(object sender, RoutedEventArgs e)
        {
            if (captchaService.Validate(CaptchaInput.Text))
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Неверная CAPTCHA");
                CaptchaInput.Clear();
                captchaService.Generate(CaptchaCanvas);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            CaptchaInput.Clear();
            captchaService.Generate(CaptchaCanvas);
        }
    }
}
