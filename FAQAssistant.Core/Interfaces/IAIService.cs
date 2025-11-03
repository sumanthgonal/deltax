using FAQAssistant.Core.DTOs;
using System.Threading.Tasks;

namespace FAQAssistant.Core.Interfaces
{
    public interface IAIService
    {
        Task<SuggestAnswerResponseDto> SuggestAnswerAsync(SuggestAnswerRequestDto request);
    }
}
