using LibraryManagement.Interfaces.IManager;
using LibraryManagement.Interfaces.IServices;
using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Services
{
    public class BookService:IBookService
    {
        protected readonly IBookManager _manager;
        public BookService(IBookManager manager)
        {
            _manager = manager;
        }
        public async Task<IList<BookResponse>> GetAllAsync()
        {
          return await _manager.GetAllAsync();  
        }
        public async Task<BookResponse> GetByIdAsync(int id)
        {
           return await _manager.GetByIdAsync(id);
        }
        public async Task AddAsync(BookCreate book)
        {
            await _manager.AddAsync(book);
        }
        public async Task DeleteAsync(int id)
        {
           await _manager.DeleteAsync(id);  

        }
        public async Task UpdateAsync(int id, BookCreate book)
        {
            await _manager.UpdateAsync(id, book);
        }
    }
}
