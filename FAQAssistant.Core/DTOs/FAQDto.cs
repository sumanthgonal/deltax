using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FAQAssistant.Core.DTOs
{
    public class FAQDto
    {
        public int FaqId { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int CreatedByUserId { get; set; }
        public string CreatedByUsername { get; set; } = string.Empty;
        public string CreatedByFullName { get; set; } = string.Empty;
        public int? UpdatedByUserId { get; set; }
        public string? UpdatedByUsername { get; set; }
        public string? UpdatedByFullName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int ViewCount { get; set; }
        public int HelpfulCount { get; set; }
        public int NotHelpfulCount { get; set; }
        public bool IsPublished { get; set; }
        public List<TagDto> Tags { get; set; } = new List<TagDto>();
    }

    public class CreateFAQDto
    {
        [Required(ErrorMessage = "Question is required")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Question must be between 10 and 500 characters")]
        public string Question { get; set; } = string.Empty;

        [Required(ErrorMessage = "Answer is required")]
        [MinLength(20, ErrorMessage = "Answer must be at least 20 characters")]
        public string Answer { get; set; } = string.Empty;

        [Required(ErrorMessage = "CategoryId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be greater than 0")]
        public int CategoryId { get; set; }

        public List<int> TagIds { get; set; } = new List<int>();
    }

    public class UpdateFAQDto
    {
        [Required(ErrorMessage = "Question is required")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Question must be between 10 and 500 characters")]
        public string Question { get; set; } = string.Empty;

        [Required(ErrorMessage = "Answer is required")]
        [MinLength(20, ErrorMessage = "Answer must be at least 20 characters")]
        public string Answer { get; set; } = string.Empty;

        [Required(ErrorMessage = "CategoryId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be greater than 0")]
        public int CategoryId { get; set; }

        public List<int> TagIds { get; set; } = new List<int>();
    }

    public class FAQSearchDto
    {
        [StringLength(500, ErrorMessage = "Search term cannot exceed 500 characters")]
        public string? SearchTerm { get; set; }

        public int? CategoryId { get; set; }

        public int? TagId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0")]
        public int PageNumber { get; set; } = 1;

        [Range(1, 50, ErrorMessage = "Page size must be between 1 and 50")]
        public int PageSize { get; set; } = 10;
    }

    public class FAQSearchResultDto
    {
        public List<FAQDto> Items { get; set; } = new List<FAQDto>();
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }

    public class SuggestAnswerRequestDto
    {
        [Required(ErrorMessage = "Question is required")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Question must be between 10 and 500 characters")]
        public string Question { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Context cannot exceed 1000 characters")]
        public string? Context { get; set; }
    }

    public class SuggestAnswerResponseDto
    {
        public string SuggestedAnswer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int TokensUsed { get; set; }
        public bool FromCache { get; set; }
    }

    public class FAQFeedbackDto
    {
        [Required]
        public bool IsHelpful { get; set; }
    }
}
