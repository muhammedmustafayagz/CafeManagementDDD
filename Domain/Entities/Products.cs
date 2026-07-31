using MathNet.Numerics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Products : BaseEntity // ürün
    {
        public int Id { get; set; }
        public string Name { get; set; } // ürün adı 
        public decimal Price { get; set; } // fiyatı
        public string Description { get; set; } // ürün açıklaması 
        public bool StockStatus { get; set; }
        public int ProductCategoriesId { get; set; } // foregin key
        public ProductCategories? ProductCategories { get; set; }
        public ICollection<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();

    }
}
