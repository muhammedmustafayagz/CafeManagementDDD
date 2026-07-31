using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ModelDTO
{
    public class ExpenseDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; } // tutar
        public DateTime Date { get; set; } // gider tarihi 
        public string Description { get; set; } // gider açıklaması 
    }
}
