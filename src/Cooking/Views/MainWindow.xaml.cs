using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Cooking.Views;
using Cooking.Model;
using Cooking.DbService;
using Cooking.Views.Pages;

namespace Cooking
{
    public partial class MainWindow : Window
    {
        public static Frame frameBludo = null;
        public Frame users;
        public static Frame frameProducts = null;
        BludoFromDb bludoFromDb = new BludoFromDb();
        public MainWindow()
        {
            InitializeComponent();
            tabProfil.Visibility = Visibility.Collapsed;
            users = usersFrame;
            frameBludo = bludoFrame;
            frameProducts = productFrame;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            frameBludo.Navigate(new Cooking.Views.Pages.BludoPage());
            recipeFrame.Navigate(new Cooking.Views.Pages.RecipeWindow());
            frameProducts.Navigate(new Cooking.Views.Pages.ViewProductPage());
            userName.Text = AuthWindow.currentUser.LastName + " " + AuthWindow.currentUser.FirstName + " " + AuthWindow.currentUser.Patronymic;
            if (AuthWindow.currentUser.RoleId == 1)
            {
                tabProfil.Visibility = Visibility.Visible;
                users.Navigate(new Cooking.Views.Pages.AdminPage());
            }
        }

        private void btnProfile_Click(object sender, RoutedEventArgs e)
        {
            EditWindow editWindow = new EditWindow();
            editWindow.ShowDialog();
            userName.Text = $"{AuthWindow.currentUser.LastName} {AuthWindow.currentUser.FirstName} {AuthWindow.currentUser.Patronymic}";
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            AuthWindow.currentUser = null;
            AuthWindow authWindow = new AuthWindow();
            authWindow.Show();
            this.Close();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

        }
        public static void RefreshBludoList()
        {
            if (frameBludo != null && frameBludo.Content is BludoPage bludoPage)
            {
                bludoPage.AllBludos();
            }
        }
        

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            productFrame.Navigate(new AddProductPage());
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            productFrame.Navigate(new ViewProductPage());
        }
    }
}