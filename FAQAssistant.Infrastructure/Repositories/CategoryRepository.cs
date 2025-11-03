using FAQAssistant.Core.DTOs;
using FAQAssistant.Core.Interfaces;
using FAQAssistant.Core.Models;
using FAQAssistant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FAQAssistant.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly FAQDbContext _context;

        public CategoryRepository(FAQDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            var categoryDtos = new List<CategoryDto>();

            foreach (var category in categories)
            {
                var faqCount = await _context.FAQs.CountAsync(f => f.CategoryId == category.CategoryId && f.IsActive);

                categoryDtos.Add(new CategoryDto
                {
                    CategoryId = category.CategoryId,
                    Name = category.Name,
                    Description = category.Description,
                    CreatedAt = category.CreatedAt,
                    UpdatedAt = category.UpdatedAt,
                    FaqCount = faqCount
                });
            }

            return categoryDtos;
        }

        public async Task<CategoryDto?> GetByIdAsync(int categoryId)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == categoryId && c.IsActive);

            if (category == null)
                return null;

            var faqCount = await _context.FAQs.CountAsync(f => f.CategoryId == categoryId && f.IsActive);

            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                FaqCount = faqCount
            };
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto createDto)
        {
            var category = new Category
            {
                Name = createDto.Name,
                Description = createDto.Description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                FaqCount = 0
            };
        }

        public async Task<CategoryDto?> UpdateAsync(int categoryId, UpdateCategoryDto updateDto)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == categoryId && c.IsActive);

            if (category == null)
                return null;

            category.Name = updateDto.Name;
            category.Description = updateDto.Description;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var faqCount = await _context.FAQs.CountAsync(f => f.CategoryId == categoryId && f.IsActive);

            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                FaqCount = faqCount
            };
        }

        public async Task<bool> DeleteAsync(int categoryId)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

            if (category == null)
                return false;

            // Check if there are FAQs associated with this category
            var hasFAQs = await _context.FAQs.AnyAsync(f => f.CategoryId == categoryId && f.IsActive);
            if (hasFAQs)
            {
                throw new InvalidOperationException("Cannot delete category with associated FAQs");
            }

            // Soft delete
            category.IsActive = false;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
