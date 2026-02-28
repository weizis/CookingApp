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
using System.Windows.Shapes;
using Cooking.DbService;
using Cooking.Model;
using Cooking.Domain;

namespace Cooking.Views.Pages
{
    public partial class ViewProductPage : Page
    {
        ObservableCollection<Product> products = new ObservableCollection<Product>();
        ProductFromDb productFromDb = new ProductFromDb();
        public ViewProductPage()
        {
            InitializeComponent();

        }
        public void ProductView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }
        public void LoadProducts()
        {
            products = productFromDb.LoadProducts();
            dgProducts.ItemsSource = products;
        }

        private void btnAddPR_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddProductPage());
        }

        private void btnDeletePR_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Product selectedProduct)
            {
                if (productFromDb.IsProductUsed(selectedProduct.ProductId))
                {
                    MessageBox.Show("Продукт нельзя удалить, он уже используется");
                    return;
                }
                productFromDb.DeleteProduct(selectedProduct.ProductId);
                LoadProducts();
            }
            else
            {
                MessageBox.Show("Продукт не выбран");
            }
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            var products = dgProducts.ItemsSource as ObservableCollection<Product>;


            if (products == null || products.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта");
                return;
            }

            ExcelExport.ExportProducts(products.ToList());
        }
    }
}
