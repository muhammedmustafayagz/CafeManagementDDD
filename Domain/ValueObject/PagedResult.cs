using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObject
{
    public class PagedResult<T>
    {
        public int TotalCount { get; set; } // Toplam kayıt sayısı
        public int PageNumber { get; set; } // aktif sayfa sayısı 
        public int PageSize { get; set; } // sayfa başına gelicek veri sayısı 
        public List<T> Items { get; set; } = new(); //  gelen kayıtları attığımız Items listesi 

    }
}
