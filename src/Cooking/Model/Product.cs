using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cooking.Model
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Proteins {  get; set; }
        public string Fats { get; set; }
        public string Carbohydrates {  get; set; }
        public Product(int productId, string productName, string proteins, string fats, string carbohydrates)
        {
            ProductId = productId;
            ProductName = productName;
            Proteins = proteins;
            Fats = fats;
            Carbohydrates = carbohydrates;
        }
    }
}
