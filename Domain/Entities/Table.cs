using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Table : BaseEntity
    {
        public int Id { get; set; }
        public int TableNo { get; set; }
        public bool IsOccupied { get; set; }
        public ICollection<Orders> Orders { get; set; }
    }
}
