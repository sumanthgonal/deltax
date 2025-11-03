using FAQAssistant.Core.DTOs;
using FAQAssistant.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FAQAssistant.Core.Interfaces
{
    public interface IFAQRepository
    {
        Task<FAQDto?> GetByIdAsync(int faqId);
        Task<FAQSearchResultDto> SearchAsync(FAQSearchDto searchDto);
        Task<FAQDto> CreateAsync(CreateFAQDto createDto, int userId);
        Task<FAQDto> UpdateAsync(int faqId, UpdateFAQDto updateDto, int userId);
        Task<bool> DeleteAsync(int faqId, int userId);
        Task IncrementViewCountAsync(int faqId);
        Task<FAQ?> RecordFeedbackAsync(int faqId, bool isHelpful);
        Task<StatisticsDto> GetStatisticsAsync();
    }
}
