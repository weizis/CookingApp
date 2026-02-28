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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Cooking.DbService;
using Cooking.Model;

namespace Cooking.Views.Pages
{
    public partial class ProductPage : Page
    {
        ObservableCollection<Bludo> listBludos = new ObservableCollection<Bludo>();
        BludoFromDb bludoFromDb = new BludoFromDb();
        ObservableCollection<SostavBluda> sostav = new ObservableCollection<SostavBluda>();
        public ProductPage()
        {
            InitializeComponent();
        }
        private void AllBludos()
        {
            listBludos = bludoFromDb.LoadBludos();
            listViewBludas.ItemsSource = listBludos;

        }
        private void ProductPage_Loaded(object sender, RoutedEventArgs e)
        {
            AllBludos();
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
