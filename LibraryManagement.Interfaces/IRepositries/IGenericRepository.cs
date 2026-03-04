using LibraryManagement.Models.DTOs;
using System.Linq.Expressions;

namespace LibraryManagement.Interfaces.IRepositries
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IList<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<IList<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T Entity);
        Task DeleteAsync(int id);
        Task UpdateAsync( T Entity);
        Task SaveChangesAsync();


    }
}
