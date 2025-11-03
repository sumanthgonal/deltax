using System;
using System.Collections.Generic;

namespace FAQAssistant.Core.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }

        // Navigation properties
        public virtual ICollection<FAQ> CreatedFAQs { get; set; } = new List<FAQ>();
        public virtual ICollection<FAQ> UpdatedFAQs { get; set; } = new List<FAQ>();
    }
}
