using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class OrderDetails : BaseEntity
    {
        public int Id { get; set; }


        public int OrderId { get; set; }

        public Orders Orders { get; set; }



        public int ProductId { get; set; }

        public Products Products { get; set; }



        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
