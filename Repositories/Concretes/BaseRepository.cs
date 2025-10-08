using CoreCQRS_0.Models.ContextClasses;
using CoreCQRS_0.Repositories.Abstarct;
using Microsoft.EntityFrameworkCore;

namespace CoreCQRS_0.Repositories.Concretes
{
    public abstract class BaseRepository<T> : IRepository<T> where T : class
    {
        readonly MyContext _context;
        readonly DbSet<T> _dbSet;

        protected BaseRepository(MyContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task CreateAsync(T entity)
        {
           await _dbSet.AddAsync(entity);
              await SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task RemoveAsync(T entity)
        {
            _dbSet.Remove(entity);
            await SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
          _dbSet.Update(entity);
            await SaveChangesAsync();
        }
    }
}
