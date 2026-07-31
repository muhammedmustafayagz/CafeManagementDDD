using Domain.Entities;
using Domain.InterfacesRepository;
using Infrastructure.Context;
using Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private bool disposed = false; // bu nesne kapatıldımı hala açıkmı  
        private readonly RepositoryContext _context; // veri tabanı bağlantısı 
        private readonly Dictionary<Type, object> _repositories = new();
        public UnitOfWork(RepositoryContext context)
        {
            _context = context;
        }
        // veri tabanı bağlantısına uyguladığımız değişiklikleri kaydetiğimiz yer 
        public void Dispose()
        {
            Dispose(true); 
            GC.SuppressFinalize(this);
        }

        public IGenericRepository<T> GetRepository<T>() where T : BaseEntity
        {
            var type = typeof(T);

            if (_repositories.TryGetValue(type, out var repository))
            {
                return (IGenericRepository<T>)repository;
            }

            var genericRepository = new GenericRepository<T>(_context);
            _repositories[type] = genericRepository;
            return genericRepository;

        } 
        //  isteddiğimiz tablonun repositoryini aldığımız method

        public void SaveChanges()
        {
            _context.SaveChanges();
        }  
        // yaptığın bütün işlemleri veri tabanına yazdığımız method

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
        // yaptığın bütün işlemleri veri tabanına yazdığımız method asenkron olaral

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                    _repositories.Clear();
                }
                disposed = true;
            }
            
        }
        // daha önce dispose edilip edilmediği kontrol edilip dispose işlemi yapılıyor 

    }
}

