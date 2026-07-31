using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ProductCategories : BaseEntity // ürün kategorisi
    {
        public int Id { get; set; }
        public string Name { get; set; } // kategori adı
        public ICollection<Products> Products { get; set; } = new List<Products>();
    }
}
