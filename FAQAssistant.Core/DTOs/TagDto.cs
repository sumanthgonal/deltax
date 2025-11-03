using System;
using System.ComponentModel.DataAnnotations;

namespace FAQAssistant.Core.DTOs
{
    public class TagDto
    {
        public int TagId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int UsageCount { get; set; }
    }

    public class CreateTagDto
    {
        [Required(ErrorMessage = "Tag name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Tag name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s\-]+$", ErrorMessage = "Tag name can only contain letters, numbers, spaces, and hyphens")]
        public string Name { get; set; } = string.Empty;
    }

    public class UpdateTagDto
    {
        [Required(ErrorMessage = "Tag name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Tag name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s\-]+$", ErrorMessage = "Tag name can only contain letters, numbers, spaces, and hyphens")]
        public string Name { get; set; } = string.Empty;
    }
}
