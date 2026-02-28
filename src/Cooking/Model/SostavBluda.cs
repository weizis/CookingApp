using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cooking.Model
{
    public class SostavBluda
    {
        public int DishId { get; set; }
        public int ProductId { get; set; }
        public int Weight { get; set; }

        public string ProductName {  get; set; }
       public SostavBluda(int dishId, int productId, int weight, string productName)
        {
            DishId = dishId;
            ProductId = productId;
            Weight = weight;
            ProductName = productName;
        }
    }
}
