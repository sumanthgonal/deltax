using FAQAssistant.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FAQAssistant.Core.Interfaces
{
    public interface ITagRepository
    {
        Task<IEnumerable<TagDto>> GetAllAsync();
        Task<TagDto?> GetByIdAsync(int tagId);
        Task<TagDto> CreateAsync(CreateTagDto createDto);
        Task<TagDto?> UpdateAsync(int tagId, UpdateTagDto updateDto);
        Task<bool> DeleteAsync(int tagId);
    }
}
