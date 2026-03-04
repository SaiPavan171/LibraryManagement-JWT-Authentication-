using AutoMapper;
using LibraryManagement.DataAccess.Entities;
using LibraryManagement.Interfaces.IManager;
using LibraryManagement.Interfaces.IRepositries;
using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Managers
{
    public class BookManager:IBookManager
    {
        protected readonly IGenericRepository<Book> _repo;
        protected readonly IMapper _mapper;
        public BookManager(IGenericRepository<Book> repo,IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<IList<BookResponse>> GetAllAsync()
        {
            var books = await _repo.GetAllAsync();
            return _mapper.Map<IList<BookResponse>>(books);
        }
        public async Task<BookResponse> GetByIdAsync(int id)
        {
            var books = await _repo.GetByIdAsync(id);
            return _mapper.Map<BookResponse>(books);
        }
        public async Task AddAsync(BookCreate book)
        {
            var book1 =_mapper.Map<Book>(book);
            await _repo.AddAsync(book1);
        }
        public async Task DeleteAsync(int id)
        {
           await _repo.DeleteAsync(id);

        }
        public async Task UpdateAsync(int id, BookCreate book)
        {
            var book1 = await _repo.GetByIdAsync(id);
            if (book1 != null)
            {
                _mapper.Map(book, book1);
                await _repo.UpdateAsync(book1);
            }
        }

    }
}
