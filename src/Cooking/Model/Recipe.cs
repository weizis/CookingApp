using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cooking.Model
{
    public class Recipe
    {
        public int DishId {  get; set; }
        public string RecipeText {  get; set; }
        public Recipe(int dishId, string recipeText)
        {
            DishId = dishId;
            RecipeText = recipeText;
        }
    }
}
