using LibraryManagement.DataAccess.Context;
using LibraryManagement.Interfaces.IRepositries;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LibraryManagement.DataAccess.Repositries
{
    public class BaseRepositry<T> :IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        public BaseRepositry(AppDbContext context)
        {

            _context = context;
        }
        public async Task<IList<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }
        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
        public async Task<IList<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().Where(predicate).ToListAsync();
        }
        public async Task AddAsync(T Entity)
        {
             await _context.Set<T>().AddAsync(Entity);
           
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _context.Set<T>().Remove(entity);
               
            }
            else
            {
                throw new KeyNotFoundException($"entity with {id} not found");
            }
        }
        public async Task UpdateAsync( T Entity)
        {
             _context.Set<T>().Update(Entity);
           
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }



    }
}
