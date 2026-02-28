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
    
    public partial class AddRecipePage : Page
    {
        RecipeFromDb recipeFromDb = new RecipeFromDb();
        ObservableCollection<Bludo> bludos = new ObservableCollection<Bludo>();
        private Bludo currentBludo;
        private Recipe currentRecipe;
        public AddRecipePage(Bludo bludo)
        {
            InitializeComponent();
            currentBludo = bludo;

        }
        public AddRecipePage(Bludo bludo, Recipe recipe)
        {
            InitializeComponent();
            currentBludo = bludo;
            currentRecipe = recipe;
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            cmbBludo.ItemsSource = new List<Bludo> { currentBludo };
            cmbBludo.DisplayMemberPath = "BludoName";
            cmbBludo.SelectedIndex = 0;
            cmbBludo.IsEnabled = false;

            if (currentRecipe != null)
            {
               
                tbRecipe.Text = currentRecipe.RecipeText;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if(cmbBludo.SelectedItem == null)
            {
                MessageBox.Show("Выберите блюдо");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbRecipe.Text))
            {
                MessageBox.Show("Введите рецепт");
                return;
            }

            if (currentRecipe == null)
            {
                recipeFromDb.AddRecipe(
                    new Recipe(currentBludo.Id, tbRecipe.Text)
                );
            }
            else
            {
                recipeFromDb.EditRecipe(
                    new Recipe(currentBludo.Id, tbRecipe.Text)
                );
            }

            NavigationService.GoBack();
        }
    }
}
