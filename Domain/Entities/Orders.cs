using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Orders : BaseEntity
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public Table Table { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public bool StatusOrder { get; set; }
        public bool StatusPayment { get; set; }
        public ICollection<OrderDetails> OrderDetails { get; set; }
    }
}
