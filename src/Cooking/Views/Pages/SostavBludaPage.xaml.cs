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
    
    public partial class SostavBludaPage : Page
    {
        private Bludo selectedBludo;
        private SostavFromDb sostavFromDb = new SostavFromDb();
        private ObservableCollection<SostavBluda> sostavList = new ObservableCollection<SostavBluda>();

        public SostavBludaPage()
        {
            InitializeComponent();
        }
        public SostavBludaPage(Bludo bludo) : this()
        {
            selectedBludo = bludo;
            tbBludoName.Text = selectedBludo.BludoName;
            LoadSostav();
        }
        private void LoadSostav()
        {
            sostavList = sostavFromDb.GetSostavBludas(selectedBludo.Id);
            dgSostav.ItemsSource = sostavList;
        }
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
