using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Payments : BaseEntity // ödeme 
    {
        public int Id { get; set; }

        public int TableId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public Table Table { get; set; }
    }
}
