using LibraryManagement.Models.DTOs;
using System.Linq.Expressions;

namespace LibraryManagement.Interfaces.IManager
{
    public interface IBookManager
    {
        Task<IList<BookResponse>> GetAllAsync();
        Task<BookResponse> GetByIdAsync(int id);
        Task AddAsync(BookCreate book);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, BookCreate book);
    }
}
