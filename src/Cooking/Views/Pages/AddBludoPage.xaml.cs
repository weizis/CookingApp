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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Cooking.DbService;
using Cooking.Model;
using Cooking.Domain;
using Cooking.Views;
using System.Collections.ObjectModel;
namespace Cooking.Views.Pages
{

    public partial class AddBludoPage : Page
    {
        Bludo newBludo = new Bludo();
        ImageWorker imageWorker = new ImageWorker();
        ProductFromDb productFromDb = new ProductFromDb();
        BludoFromDb bludoFromDb = new BludoFromDb();
        SostavFromDb sostavFromDb = new SostavFromDb();
        CategoryFromDb category = new CategoryFromDb();
        BasicFromDb basicFromDb = new BasicFromDb();
        ObservableCollection<SostavBluda> sostavBludas = new ObservableCollection<SostavBluda>();
        public AddBludoPage()
        {
            InitializeComponent();
            bludoPic.DataContext = newBludo;
            cmbCategory_Load();
            cmbBase_Load();
            cmbProduct_Load();
            dgSostav.ItemsSource = sostavBludas;
        }
       
        private void cmbCategory_Load()
        {
            cmbCategory.ItemsSource = category.LoadCategory();
            cmbCategory.DisplayMemberPath = "CategoryName";
            cmbCategory.SelectedValuePath = "CategoryId";
        }
        private void cmbProduct_Load()
        {
            cmbProduct.ItemsSource = productFromDb.LoadProducts();
            cmbProduct.DisplayMemberPath = "ProductName";
            cmbProduct.SelectedValuePath = "ProductId";
        }
        private void cmbBase_Load()
        {
            cmbBase.ItemsSource = basicFromDb.LoadBasics();
            cmbBase.DisplayMemberPath = "BasicName";
            cmbBase.SelectedValuePath = "BasicId";
        }
        
        private void btnPicPicture_Click(object sender, RoutedEventArgs e)
        {
            newBludo.ImageWithPath = imageWorker.getNewImage();
        }
        private bool DublicateRows(string selectProduct)
        {
            return sostavBludas.Any(item => item.ProductName == selectProduct);
        }

        private void btnAddSostav_Click(object sender, RoutedEventArgs e)
        {
            if (cmbProduct.SelectedItem == null)
            {
                MessageBox.Show("Выберите продукт!");
                return;
            }
            if (string.IsNullOrWhiteSpace(tbVes.Text) || !int.TryParse(tbVes.Text, out int weight) || weight <= 0)
            {
                MessageBox.Show("Введите корректный вес!");
                return;
            }
            if (DublicateRows(cmbProduct.Text))
            {
                MessageBox.Show("Ингредиент уже был добавлен!");
            }
            var selectedProduct = cmbProduct.SelectedItem as Product;
            if (!DublicateRows(cmbProduct.Text))
            {
                sostavBludas.Add(new SostavBluda(0,selectedProduct.ProductId, Convert.ToInt32(tbVes.Text), selectedProduct.ProductName));
            }
            dgSostav.ItemsSource = sostavBludas;
        }

        private void btnAddBludo_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbBludoName.Text))
            {
                MessageBox.Show("Введите название блюда!");
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }
            if (string.IsNullOrWhiteSpace(cmbBase.Text))
            {
                MessageBox.Show("Введите основу блюда!");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbWeight.Text) || !int.TryParse(tbWeight.Text, out int bludoWeight) || bludoWeight <= 0)
            {
                MessageBox.Show("Введите корректный вес блюда!");
                return;
            }
            if (sostavBludas.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один ингредиент!");
                return;
            }
            newBludo.BludoName = tbBludoName.Text;
            newBludo.BaseId = (int)cmbBase.SelectedValue;
            newBludo.Category = cmbCategory.Text;
            newBludo.Weight = bludoWeight;


            bludoFromDb.AddNewBludo(newBludo, sostavBludas.ToList(), (int)cmbCategory.SelectedValue ,ImageWorker.PicFileName);
        }
        private SostavBluda GetSelectedSostav()
        {
            return (SostavBluda)dgSostav.SelectedItem;
        }
        
        private void btnDeleteSostav_Click(object sender, RoutedEventArgs e)
        {
            if(dgSostav.SelectedItem != null)
            {
                SostavBluda removeSostav = GetSelectedSostav();
                sostavFromDb.DeleteSostav(removeSostav);
                sostavBludas.Remove(removeSostav);
                dgSostav.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Выберите продукт который хотите удалить!");
            }
        }
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
