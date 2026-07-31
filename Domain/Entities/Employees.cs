using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Employee : BaseEntity  // çalışan
    {
        public string FirstName { get; set; }  // isim
        public string LastName { get; set; } // soyisim 
        public string Email { get; set; } // iletişim bilgileri
        public string Phone { get; set; }
        public string Position { get; set; } // çalışma pozisyonu
        public decimal Salary { get; set; }  // maaş
        public DateTime HireDate { get; set; }  // işe başlama tarihi
    }
}
