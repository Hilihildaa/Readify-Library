using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Data.Repositories.Interfaces;
using Library.DTOs;
using Library.Models.Entities;
using Library.Services.Interfaces;

namespace Library.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.Select(MapToDto);
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            return category == null ? null : MapToDto(category);
        }

        public async Task<CategoryDto> AddAsync(CategoryDto dto)
        {
            var all = await _categoryRepository.GetAllAsync();
            if (all.Any(c => c.Name == dto.Name))
                throw new Exception("Category already exists.");

            var category = MapToEntity(dto);
            await _categoryRepository.AddAsync(category);
            return MapToDto(category);
        }

        public async Task<CategoryDto> UpdateAsync(CategoryDto dto)
        {
            var category = MapToEntity(dto);
            await _categoryRepository.UpdateAsync(category);
            return MapToDto(category);
        }

        public async Task DeleteAsync(int id)
        {
            await _categoryRepository.DeleteAsync(id);
        }

        private CategoryDto MapToDto(Category category)
        {
            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description
            };
        }

        private Category MapToEntity(CategoryDto dto)
        {
            return new Category
            {
                CategoryId = dto.CategoryId,
                Name = dto.Name,
                Description = dto.Description
            };
        }
    }
}
