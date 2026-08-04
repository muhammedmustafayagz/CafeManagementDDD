using Domain.Entities;
using Domain.InterfacesRepository;
using Domain.ValueObject; 
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
        // BaseEntity sınıfından türemiş olan herhangi bir nesne ilem işlem yapılabilir 
    {
        private readonly RepositoryContext _context;
        public GenericRepository(RepositoryContext context)
        {
            _context = context;
        }
        // "context"  veritabanı işlemini gerçekleştirmek için veritabanı bağlantısını al ve sakla 
        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }
        //  Veritabanındaki ilgili tabloya yeni bir kayıt yani nesne ekle 
  

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        } 

        public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _context.Set<T>();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }
        // Id eşit olan ve silnmemiş olan kaydı bul  bulunmazsa kayıt bulunumadı hatası ver 

        public  IQueryable<T> Query()
        {
            return  _context.Set<T>().Where(x => !x.IsDeleted).AsQueryable();    
        }
        // silnmemiş kayıtlaı IQueryble olarak döndür

        public Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
            return Task.CompletedTask;
        }
        // entity nesnesini güncelle  işlemi tamamlandı olarak işartele 

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity is null)
            {
                return;
            }

            entity.IsDeleted = true;
            _context.Set<T>().Update(entity);
        }
        // id ile entityi bul   eğer bulunmazsa hatayı fırat  softdelete yeap 

        public async Task<List<T>> GetAllAsync()
        {
            return await _context.Set<T>()
                .Where(x => !x.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _context.Set<T>();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.Where(x => !x.IsDeleted).ToListAsync();
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>()
                .Where(x => !x.IsDeleted)
                .FirstOrDefaultAsync(predicate);
        }
        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>()
                .Where(x => !x.IsDeleted)
                .AnyAsync(predicate);
        }
        public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>()
                .Where(x => !x.IsDeleted)
                .Where(predicate)
                .ToListAsync();
        }
    }
}
