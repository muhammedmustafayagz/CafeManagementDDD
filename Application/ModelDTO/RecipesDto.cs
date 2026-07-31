using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ModelDTO
{
    public class RecipesDto
    {
        public int ProductId { get; set; }
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; } // kulanılan miktar 
    }
    public class RecipesUpdateDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; } // kulanılan miktar 
    }
    public class RecipeListDto
    {
        public int Id { get; set; }

        public string ProductName { get; set; }

        public string IngredientName { get; set; }

        public decimal Quantity { get; set; }
    }
}
