using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObject
{
    public class PaginationModel
    {
        public int PageNumber { get; set; } // kaç sayfa olması gerektiği
        public int PageSize { get; set; }  // sayfa başına kaç kayıt geliceği 

    }
}
