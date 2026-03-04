using LibraryManagement.Interfaces.IManager;
using LibraryManagement.Interfaces.IServices;
using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Services
{
    public class UserService:IUserService
    {
        protected readonly IUserManager _manager;
        public UserService(IUserManager manager)
        {
            _manager = manager;
        }
        public async Task<AuthResponse> RegisterAsync(UserRegister dto)
        {
            return await _manager.RegisterAsync(dto); 
        }
        public async Task<AuthResponse?> LoginAsync(UserLogin dto)
        {
            return await _manager.LoginAsync(dto);
        }
        public async Task BorrowBookAsync(int userId, BorrowRequest dto)
        {
            await _manager.BorrowBookAsync(userId, dto);
        }
        public async Task ReturnBookAsync(int userId, int bookId)
        {
            await _manager.ReturnBookAsync(userId, bookId); 
        }
        public async Task<IList<BorrowReturn>> GetBorrowedBooksAsync(int userId)
        {
            return await _manager.GetBorrowedBooksAsync(userId);
        }
    }
}
