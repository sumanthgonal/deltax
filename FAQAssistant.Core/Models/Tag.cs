using System;
using System.Collections.Generic;

namespace FAQAssistant.Core.Models
{
    public class Tag
    {
        public int TagId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        // Navigation properties
        public virtual ICollection<FAQ> FAQs { get; set; } = new List<FAQ>();
    }
}
