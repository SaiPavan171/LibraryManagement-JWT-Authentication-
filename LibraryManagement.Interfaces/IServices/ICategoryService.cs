using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Interfaces.IServices
{
    public interface ICategoryService
    {
        Task<IList<CategoryResponse>> GetAllAsync();
        Task<CategoryResponse> GetByIdAsync(int id);
        Task AddAsync(CategoryCreate category);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id,CategoryUpdate category);
    }
}
