using System;
using System.Collections.Generic;

namespace FAQAssistant.Core.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }

        // Navigation properties
        public virtual ICollection<FAQ> FAQs { get; set; } = new List<FAQ>();
    }
}
