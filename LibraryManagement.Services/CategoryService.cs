using LibraryManagement.Interfaces.IManager;
using LibraryManagement.Interfaces.IServices;
using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Services
{
    public class CategoryService:ICategoryService
    {
        protected readonly ICategoryManager _manager;
        public CategoryService(ICategoryManager manager)
        {
            _manager = manager;
        }
        public async Task<IList<CategoryResponse>> GetAllAsync()
        {
            return await _manager.GetAllAsync();
        }
        public async Task<CategoryResponse> GetByIdAsync(int id)
        {
            return await _manager.GetByIdAsync(id);
        }
        public async Task AddAsync(CategoryCreate category)
        {
            await _manager.AddAsync(category);
        }
        public async Task DeleteAsync(int id)
        {
            await _manager.DeleteAsync(id);

        }
        public async Task UpdateAsync(int id, CategoryUpdate category)
        {
            await _manager.UpdateAsync(id, category);
        }
    }
}
