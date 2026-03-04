using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Interfaces.IServices
{
    public interface IBookService
    {
        Task<IList<BookResponse>> GetAllAsync();
        Task<BookResponse> GetByIdAsync(int id);
        Task AddAsync(BookCreate book);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, BookCreate book);
    }
}
