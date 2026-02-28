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
using System.Collections.ObjectModel;
using System.Reflection;
using System.Diagnostics.Metrics;

namespace Cooking.Views.Pages
{

    public partial class RecipeWindow : Page
    {
        ObservableCollection<Bludo> bludos;
        BludoFromDb bludoFromDb = new BludoFromDb();
        RecipeFromDb recipeFromDb = new RecipeFromDb();
        int index = 0;
        public RecipeWindow()
        {
            InitializeComponent();
        }
        private void LoadBludos()
        {
            bludos = bludoFromDb.LoadBludos();
        }
        private void ShowCurrentBludo()
        {
            if (bludos == null || bludos.Count == 0)
                return;

            Bludo bludo = bludos[index];

      
            tbBludo.Text = bludo.BludoName;

            var sostav = bludoFromDb.GetBludoSostav(bludo.Id);
            listBoxSostav.ItemsSource = sostav
                .Select(x => $"{x.ProductName} — {x.Weight} г")
                .ToList();

        
            Recipe recipe = recipeFromDb.GetRecipeByDishId(bludo.Id);

            if (recipe != null)
            {
                tbRecept.Text = recipe.RecipeText;

                btnAdd.IsEnabled = false;
                btnEdit.IsEnabled = true;
                btnDel.IsEnabled = true;
            }
            else
            {
                tbRecept.Text = "Рецепт отсутствует";

                btnAdd.IsEnabled = true;
                btnEdit.IsEnabled = false;
                btnDel.IsEnabled = false;
            }

            btnPrevious.IsEnabled = index > 0;
            btnNext.IsEnabled = index < bludos.Count - 1;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadBludos();
            ShowCurrentBludo();
        }
        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            if (index < bludos.Count - 1)
            {
                index++;
                ShowCurrentBludo();
            }
        }

        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (index > 0)
            {
                index--;
                ShowCurrentBludo();
            }
        }
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var bludo = bludos[index];
            var recipe = recipeFromDb.GetRecipeByDishId(bludo.Id);

            if (recipe == null)
            {
                MessageBox.Show("Редактировать нечего — рецепт отсутствует");
                return;
            }

 
            NavigationService.Navigate(
                new AddRecipePage(bludo, recipe)
            );
        }



        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var bludo = bludos[index];

            if (recipeFromDb.RecipeExists(bludo.Id))
            {
                MessageBox.Show("У этого блюда уже есть рецепт");
                return;
            }

            NavigationService.Navigate(
                new AddRecipePage(bludo)
            );
        }





        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            Bludo bludo = bludos[index];
            var recipe = recipeFromDb.GetRecipeByDishId(bludo.Id);

            if (recipe == null)
            {
                MessageBox.Show("Удалять нечего");
                return;
            }

            recipeFromDb.DeleteRecipe(recipe);
            ShowCurrentBludo();
        }
    }
}
