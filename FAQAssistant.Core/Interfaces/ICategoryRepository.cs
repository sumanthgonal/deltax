using FAQAssistant.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FAQAssistant.Core.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(int categoryId);
        Task<CategoryDto> CreateAsync(CreateCategoryDto createDto);
        Task<CategoryDto?> UpdateAsync(int categoryId, UpdateCategoryDto updateDto);
        Task<bool> DeleteAsync(int categoryId);
    }
}
