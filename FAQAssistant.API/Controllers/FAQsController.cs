using FAQAssistant.Core.DTOs;
using FAQAssistant.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace FAQAssistant.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class FAQsController : ControllerBase
    {
        private readonly IFAQRepository _faqRepository;
        private readonly IAIService _aiService;

        public FAQsController(IFAQRepository faqRepository, IAIService aiService)
        {
            _faqRepository = faqRepository;
            _aiService = aiService;
        }

        /// <summary>
        /// Get FAQ by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<FAQDto>), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ApiResponse<FAQDto>>> GetFAQ(int id)
        {
            try
            {
                var faq = await _faqRepository.GetByIdAsync(id);

                if (faq == null)
                {
                    return NotFound(ApiResponse<FAQDto>.ErrorResponse($"FAQ with ID {id} not found"));
                }

                // Increment view count
                await _faqRepository.IncrementViewCountAsync(id);

                return Ok(ApiResponse<FAQDto>.SuccessResponse(faq, "FAQ retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<FAQDto>.ErrorResponse("An error occurred while retrieving the FAQ", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Search FAQs with filters and pagination
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<FAQSearchResultDto>), 200)]
        public async Task<ActionResult<ApiResponse<FAQSearchResultDto>>> SearchFAQs(
            [FromQuery] string? searchTerm,
            [FromQuery] int? categoryId,
            [FromQuery] int? tagId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var searchDto = new FAQSearchDto
                {
                    SearchTerm = searchTerm,
                    CategoryId = categoryId,
                    TagId = tagId,
                    PageNumber = pageNumber,
                    PageSize = Math.Min(pageSize, 50) // Limit max page size
                };

                var result = await _faqRepository.SearchAsync(searchDto);

                return Ok(ApiResponse<FAQSearchResultDto>.SuccessResponse(result, "FAQs retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<FAQSearchResultDto>.ErrorResponse("An error occurred while searching FAQs", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Create a new FAQ
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<FAQDto>), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ApiResponse<FAQDto>>> CreateFAQ([FromBody] CreateFAQDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponse<FAQDto>.ErrorResponse("Validation failed", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
                }

                // For demo purposes, using a hardcoded user ID. In production, get from authentication context
                var userId = 1;

                var faq = await _faqRepository.CreateAsync(createDto, userId);

                return CreatedAtAction(nameof(GetFAQ), new { id = faq.FaqId }, ApiResponse<FAQDto>.SuccessResponse(faq, "FAQ created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<FAQDto>.ErrorResponse("An error occurred while creating the FAQ", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Update an existing FAQ
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<FAQDto>), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ApiResponse<FAQDto>>> UpdateFAQ(int id, [FromBody] UpdateFAQDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponse<FAQDto>.ErrorResponse("Validation failed", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
                }

                // For demo purposes, using a hardcoded user ID. In production, get from authentication context
                var userId = 1;

                var faq = await _faqRepository.UpdateAsync(id, updateDto, userId);

                return Ok(ApiResponse<FAQDto>.SuccessResponse(faq, "FAQ updated successfully"));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<FAQDto>.ErrorResponse($"FAQ with ID {id} not found"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<FAQDto>.ErrorResponse("An error occurred while updating the FAQ", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Delete FAQ (soft delete)
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteFAQ(int id)
        {
            try
            {
                // For demo purposes, using a hardcoded user ID. In production, get from authentication context
                var userId = 1;

                var success = await _faqRepository.DeleteAsync(id, userId);

                if (!success)
                {
                    return NotFound(ApiResponse<object>.ErrorResponse($"FAQ with ID {id} not found"));
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred while deleting the FAQ", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Record feedback for FAQ (helpful/not helpful)
        /// </summary>
        [HttpPost("{id}/feedback")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ApiResponse<object>>> RecordFeedback(int id, [FromBody] FAQFeedbackDto feedbackDto)
        {
            try
            {
                var faq = await _faqRepository.RecordFeedbackAsync(id, feedbackDto.IsHelpful);

                if (faq == null)
                {
                    return NotFound(ApiResponse<object>.ErrorResponse($"FAQ with ID {id} not found"));
                }

                return Ok(ApiResponse<object>.SuccessResponse(
                    new
                    {
                        faqId = id,
                        helpfulCount = faq.HelpfulCount,
                        notHelpfulCount = faq.NotHelpfulCount
                    },
                    "Feedback recorded successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred while recording feedback", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Get AI-suggested answer for a question
        /// </summary>
        [HttpPost("suggest-answer")]
        [ProducesResponseType(typeof(ApiResponse<SuggestAnswerResponseDto>), 200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ApiResponse<SuggestAnswerResponseDto>>> SuggestAnswer([FromBody] SuggestAnswerRequestDto request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Question))
                {
                    return BadRequest(ApiResponse<SuggestAnswerResponseDto>.ErrorResponse("Question cannot be empty"));
                }

                var suggestion = await _aiService.SuggestAnswerAsync(request);

                return Ok(ApiResponse<SuggestAnswerResponseDto>.SuccessResponse(suggestion, "Answer suggestion generated successfully"));
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, ApiResponse<SuggestAnswerResponseDto>.ErrorResponse("AI service is currently unavailable", new[] { ex.Message }.ToList()));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<SuggestAnswerResponseDto>.ErrorResponse("An error occurred while generating answer suggestion", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Get FAQ statistics
        /// </summary>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(ApiResponse<StatisticsDto>), 200)]
        public async Task<ActionResult<ApiResponse<StatisticsDto>>> GetStatistics()
        {
            try
            {
                var statistics = await _faqRepository.GetStatisticsAsync();

                return Ok(ApiResponse<StatisticsDto>.SuccessResponse(statistics, "Statistics retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<StatisticsDto>.ErrorResponse("An error occurred while retrieving statistics", new[] { ex.Message }.ToList()));
            }
        }
    }
}
