using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public   class Stocks : BaseEntity // ürünlerin stoğu
    {
        public int Id { get; set; }
        public int ProductId { get; set; } // hangi ürün
        public Products Products { get; set; }
        public decimal Quantity { get; set; } // mikari
    }
}
