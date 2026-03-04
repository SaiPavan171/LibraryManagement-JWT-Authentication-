using AutoMapper;
using LibraryManagement.DataAccess.Entities;
using LibraryManagement.Interfaces.IManager;
using LibraryManagement.Interfaces.IRepositries;
using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Managers
{
    public class CategoryManager:ICategoryManager
    {
        protected readonly IGenericRepository<Category> _repo;
        protected readonly IMapper _mapper;
        public CategoryManager(IGenericRepository<Category> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<IList<CategoryResponse>> GetAllAsync()
        {
            var category = await _repo.GetAllAsync();
            return _mapper.Map<IList<CategoryResponse>>(category);
        }
        public async Task<CategoryResponse> GetByIdAsync(int id)
        {
            var category = await _repo.GetByIdAsync(id);
            return _mapper.Map<CategoryResponse>(category);
        }
        public async Task AddAsync(CategoryCreate category)
        {
            var category1 = _mapper.Map<Category>(category);
            await _repo.AddAsync(category1);
        }
        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);

        }
        public async Task UpdateAsync(int id, CategoryUpdate category)
        {
            var category1 =await  _repo.GetByIdAsync(id);
            if (category1 != null)
            {
                _mapper.Map(category, category1);
                await _repo.UpdateAsync(category1);
            }
            

        }
    }
}
