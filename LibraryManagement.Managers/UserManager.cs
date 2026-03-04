using AutoMapper;
using LibraryManagement.DataAccess.Entities;
using LibraryManagement.Interfaces.IManager;
using LibraryManagement.Interfaces.IRepositries;
using LibraryManagement.Interfaces.IServices;
using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Managers
{
    public class UserManager : IUserManager
    {
        protected readonly IGenericRepository<User> _user;
        protected readonly IGenericRepository<Book> _book;
        protected readonly IGenericRepository<BorrowRecord> _borrowRecord;
        protected readonly IMapper _mapper;
        protected readonly ITokenService _tokenService;
        public UserManager(IGenericRepository<User> user, IGenericRepository<Book> book, IGenericRepository<BorrowRecord> borrowRecord, IMapper mapper, ITokenService tokenService)
        {
            _user = user;
            _book = book;
            _borrowRecord = borrowRecord;
            _mapper = mapper;
            _tokenService = tokenService;
        }
        public async Task BorrowBookAsync(int userId, BorrowRequest dto)
        {
            var book = await _book.GetByIdAsync(dto.BookId);
            if (book == null)
            {
                throw new KeyNotFoundException("Book not Found!");
            }
            var newRecord = new BorrowRecord
            {
                UserId = userId,
                BookId = book.Id,
                BorrowDate = DateTime.Now,
                IsReturned = false
            };
            await _borrowRecord.AddAsync(newRecord);
            await _borrowRecord.SaveChangesAsync();
        }
        public async Task<IList<BorrowReturn>> GetBorrowedBooksAsync(int userId)
        {
            var records = await _borrowRecord.FindAsync(a => a.UserId == userId);
            return _mapper.Map<IList<BorrowReturn>>(records);
        }
        public async Task ReturnBookAsync(int userId, int bookId)
        {
            var records = await _borrowRecord.FindAsync(a => a.BookId == bookId && a.UserId == userId && !a.IsReturned);
            var record = records.FirstOrDefault();
            if (record == null)
            {
                throw new InvalidCastException("No Active Borrow Records Found!");
            }
            record.IsReturned = true;
            record.ReturnDate = DateTime.Now;
            await _borrowRecord.UpdateAsync(record);
            await _borrowRecord.SaveChangesAsync();
        }
        public async Task<AuthResponse> RegisterAsync(UserRegister dto)
        {
            var existingUsers = await _user.FindAsync(a => a.Username == dto.Username);
            var existingUser = existingUsers.FirstOrDefault();
            if (existingUser != null) { throw new InvalidOperationException("User Already  exists!"); }
            var user = _mapper.Map<User>(dto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            await _user.AddAsync(user);
            await _user.SaveChangesAsync();
            var token = _tokenService.GenerateToken(user.Username, user.Role);
            return new AuthResponse { Token = token, Username = user.Username, Role = user.Role };

        }
        public async Task<AuthResponse?> LoginAsync(UserLogin dto)
        {
            var users = await _user.FindAsync(a => a.Username == dto.Username);
            var user = users.FirstOrDefault();
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash)) return null;
            var token = _tokenService.GenerateToken(user.Username, user.Role);
            return new AuthResponse { Token = token, Username = user.Username, Role = user.Role };
        }

    }
}
