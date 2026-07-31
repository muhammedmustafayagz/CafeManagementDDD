using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Expense : BaseEntity // gider
    {
        public int Id { get; set; }
        public decimal Amount { get; set; } // tutar
        public DateTime Date { get; set; } // gider tarihi 
        public string Description { get; set; } // gider açıklaması 
    }
}
