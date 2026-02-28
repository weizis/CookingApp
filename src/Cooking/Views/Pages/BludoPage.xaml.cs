using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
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
using Cooking.Views.Pages;
using System.Collections.ObjectModel;

namespace Cooking.Views.Pages
{
    public partial class BludoPage : Page
    {
        ObservableCollection<Bludo> listBludos = new ObservableCollection<Bludo>();
        ObservableCollection<Category> categories = new ObservableCollection<Category>();
        BludoFromDb bludoFromDb = new BludoFromDb();
        CategoryFromDb categoryFromDb = new CategoryFromDb();
        ObservableCollection<SostavBluda> sostav = new ObservableCollection<SostavBluda>();
        private int selectedIndex = -1;
        private int totalCount;
        public BludoPage()
        {
            InitializeComponent();
        }
        public void AllBludos()
        {
            listBludos = bludoFromDb.LoadBludos();
            listViewBludas.ItemsSource = listBludos;
            totalCount = listBludos.Count;
            UpdateCount(listBludos.Count);

        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            AllBludos();
            сmbFilterBludo_Load();
            UpdateCount(listBludos.Count);
        }
        

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddBludoPage addBludoPage = new AddBludoPage();
            NavigationService.Navigate(addBludoPage);
            AllBludos();
        }
        private void listViewBludas_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Bludo selectedBludo = listViewBludas.SelectedItem as Bludo;
            if (selectedBludo != null)
            {
                MainWindow.frameBludo.Navigate(new Pages.SostavBludaPage(selectedBludo));
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (listViewBludas.SelectedItem is Bludo selectedBludo)
            {
                bludoFromDb.DeleteBludo(selectedBludo.Id);
                listBludos.Remove(selectedBludo);
                listViewBludas.ItemsSource = null;
                listViewBludas.ItemsSource = listBludos;
                totalCount--;
                UpdateCount(listBludos.Count);
            }
        }
        private void сmbFilterBludo_Load()
        {
            categories = categoryFromDb.LoadCategory();
            categories.Insert(0, new Category(0, "Все"));
            cmbFilterBludo.ItemsSource = categories;
            cmbFilterBludo.DisplayMemberPath = "CategoryName";
            cmbFilterBludo.SelectedValuePath = "CategoryId";
            cmbFilterBludo.SelectedIndex = 0;
        }
        private void cmbFilterBludo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFilterBludo.SelectedItem == null) return;
            Category selectedCategory = (Category)cmbFilterBludo.SelectedItem;
            if (selectedCategory.CategoryName == "Все")
            {
                AllBludos();
            }
            else
            {
                listBludos = bludoFromDb.FilterBludosByCategory(selectedCategory.CategoryName);
                listViewBludas.ItemsSource = listBludos;
                UpdateCount(listBludos.Count);
            }
        }
        private List<Bludo> SearchBludos(string txbSearch)
        {
            List<Bludo> bludoSearch = new List<Bludo>();
            foreach (Bludo item in listBludos)
            {
                if (item.BludoName.ToLower().Contains(txbSearch) || item.Basic.ToLower().Contains(txbSearch))
                {
                    bludoSearch.Add(item);
                }
            }
            return bludoSearch;
        }

        private void txbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = txbSearch.Text.Trim().ToLower();
            Category selectedCategory = cmbFilterBludo.SelectedItem as Category;

            if (!string.IsNullOrEmpty(searchText))
            {

                List<Bludo> searchResults = SearchBludos(searchText);
                listViewBludas.ItemsSource = new ObservableCollection<Bludo>(searchResults);
                UpdateCount(searchResults.Count);
            }
            else
            {

                if (selectedCategory != null)
                {
                    if (selectedCategory.CategoryName == "Все")
                    {
                        AllBludos();
                    }
                    else
                    {
                        listBludos = bludoFromDb.FilterBludosByCategory(selectedCategory.CategoryName);
                        listViewBludas.ItemsSource = listBludos;
                       
                    }
                }
            }
        }
        private void UpdateCount(int shownCount)
        {
            int totalFromDb = bludoFromDb.GetBludoCount();
            txtCount.Text = $"{shownCount} из {totalFromDb}";
        }

        private void listViewBludas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (listViewBludas.SelectedItem is Bludo selectedBludo)
            {
                tbSelectedBludoName.Text = selectedBludo.BludoName;
                sostav = bludoFromDb.GetBludoSostav(selectedBludo.Id);
                lbIngredients.ItemsSource = sostav;
            }
            else
            {
                tbSelectedBludoName.Text = "Блюдо не выбрано";
                lbIngredients.ItemsSource = null;
            }
        }
    }
}
