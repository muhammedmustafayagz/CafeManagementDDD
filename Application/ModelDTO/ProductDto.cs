using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ModelDTO
{
    public class ProductDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool StockStatus { get; set; } // ürün stoğu olan bir ürünmü  
        public bool IsActive { get; set; } // ürün aktif mi değilmi stokta varmı
        public int ProductCategoriesId { get; set; }

    }

    public class ProductListDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }
        public bool StockStatus { get; set; }
        public string CategoryName { get; set; }

    }

}
