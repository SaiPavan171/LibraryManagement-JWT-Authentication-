using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Interfaces.IManager
{
    public interface ICategoryManager
    {
        Task<IList<CategoryResponse>> GetAllAsync();
        Task<CategoryResponse> GetByIdAsync(int id);
        Task AddAsync(CategoryCreate category);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, CategoryUpdate category);
    }
}
