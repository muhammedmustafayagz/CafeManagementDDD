using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ModelDTO
{
    public class PaymentCreateDto
    {
        public int TableId { get; set; }


    }
    public class PaymentListDto
    {
        public int Id { get; set; }

        public int TableId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }
    }
}
