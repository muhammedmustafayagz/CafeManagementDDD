using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.InterfacesRepository
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<T> GetRepository<T>() where T : BaseEntity;  
        // Eğer  T Baseentityden türemişşe   ondan önce oluşturukmus repository varsa onu getir 
        void SaveChanges();
        //   veri tabanındaki değişiklikleri kaydet senkron 
        Task SaveChangesAsync();
        //   veritabanı değişikliklerini bekklemeden kaydet asenkron 
    }
}
