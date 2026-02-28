using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Cooking.DbService;
using Cooking.Model;
using Cooking.Views;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Cooking.Views.Pages
{
    public partial class AddProductPage : Page
    {
        ObservableCollection<Product> products = new ObservableCollection<Product> ();
        ProductFromDb productFromDb = new ProductFromDb ();
        public AddProductPage()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbProductName.Text))
            {
                MessageBox.Show("Введите название продукта");
                return;
            }
            if (!int.TryParse(tbProteins.Text, out int proteins)||proteins<0)
            {
                MessageBox.Show("Введите корректное целое и положительное значение для белков");
                return;
            }

            if (!int.TryParse(tbFats.Text, out int fats) || fats<0)
            {
                MessageBox.Show("Введите корректное целое и положительное значение для жиров");
                return;
            }

            if (!int.TryParse(tbCarbo.Text, out int carbohydrates) || carbohydrates<0)
            {
                MessageBox.Show("Введите корректное целое и положительное значение для углеводов");
                return;
            }
            productFromDb.ProductAdd(tbProductName.Text, tbProteins.Text, tbFats.Text, tbCarbo.Text);
            NavigationService?.GoBack();

        }
    }
}
