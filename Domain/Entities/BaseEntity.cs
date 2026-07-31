using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime? CreateddDate { get; set; } // oluşturma tarihi
        public string? CreatedBy { get; set; } // kim tarafından oluşturuldu 
        public DateTime? LastModifiedDate { get; set; } // son değiştirilme  tarihi 
        public string? LastModifiedBy { get; set; }  // son değiştiren 
        public DateTime? DeleteDate { get; set; } // silinme tarihi 
        public string? DeletedBy { get; set; } // silen kişi
        public bool IsActive { get; set; } // aktif mi
        public bool IsDeleted { get; set; } // pasif mi
    }
}
