using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Recipes : BaseEntity // ürün reçetesi
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Products Products { get; set; }
        public decimal Quantity { get; set; } // kulanılan miktar 
    }
}
