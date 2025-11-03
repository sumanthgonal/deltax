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
    public class FAQRepository : IFAQRepository
    {
        private readonly FAQDbContext _context;

        public FAQRepository(FAQDbContext context)
        {
            _context = context;
        }

        public async Task<FAQDto?> GetByIdAsync(int faqId)
        {
            var faq = await _context.FAQs
                .Include(f => f.Category)
                .Include(f => f.CreatedBy)
                .Include(f => f.UpdatedBy)
                .Include(f => f.Tags)
                .FirstOrDefaultAsync(f => f.FaqId == faqId && f.IsActive);

            if (faq == null)
                return null;

            return MapToDto(faq);
        }

        public async Task<FAQSearchResultDto> SearchAsync(FAQSearchDto searchDto)
        {
            var query = _context.FAQs
                .Include(f => f.Category)
                .Include(f => f.CreatedBy)
                .Include(f => f.UpdatedBy)
                .Include(f => f.Tags)
                .Where(f => f.IsActive && f.IsPublished);

            // Apply search term filter
            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.ToLower();
                query = query.Where(f =>
                    f.Question.ToLower().Contains(searchTerm) ||
                    f.Answer.ToLower().Contains(searchTerm));
            }

            // Apply category filter
            if (searchDto.CategoryId.HasValue)
            {
                query = query.Where(f => f.CategoryId == searchDto.CategoryId.Value);
            }

            // Apply tag filter
            if (searchDto.TagId.HasValue)
            {
                query = query.Where(f => f.Tags.Any(t => t.TagId == searchDto.TagId.Value));
            }

            // Get total count
            var totalCount = await query.CountAsync();

            // Apply pagination
            var items = await query
                .OrderByDescending(f => f.UpdatedAt)
                .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)searchDto.PageSize);

            return new FAQSearchResultDto
            {
                Items = items.Select(MapToDto).ToList(),
                TotalCount = totalCount,
                TotalPages = totalPages,
                CurrentPage = searchDto.PageNumber,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<FAQDto> CreateAsync(CreateFAQDto createDto, int userId)
        {
            var faq = new FAQ
            {
                Question = createDto.Question,
                Answer = createDto.Answer,
                CategoryId = createDto.CategoryId,
                CreatedByUserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsPublished = true,
                IsActive = true
            };

            // Add tags if provided
            if (createDto.TagIds != null && createDto.TagIds.Any())
            {
                var tags = await _context.Tags
                    .Where(t => createDto.TagIds.Contains(t.TagId))
                    .ToListAsync();
                faq.Tags = tags;
            }

            _context.FAQs.Add(faq);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(faq.FaqId))!;
        }

        public async Task<FAQDto> UpdateAsync(int faqId, UpdateFAQDto updateDto, int userId)
        {
            var faq = await _context.FAQs
                .Include(f => f.Tags)
                .FirstOrDefaultAsync(f => f.FaqId == faqId && f.IsActive);

            if (faq == null)
                throw new KeyNotFoundException($"FAQ with ID {faqId} not found");

            faq.Question = updateDto.Question;
            faq.Answer = updateDto.Answer;
            faq.CategoryId = updateDto.CategoryId;
            faq.UpdatedByUserId = userId;
            faq.UpdatedAt = DateTime.UtcNow;

            // Update tags
            faq.Tags.Clear();
            if (updateDto.TagIds != null && updateDto.TagIds.Any())
            {
                var tags = await _context.Tags
                    .Where(t => updateDto.TagIds.Contains(t.TagId))
                    .ToListAsync();
                faq.Tags = tags;
            }

            await _context.SaveChangesAsync();

            return (await GetByIdAsync(faqId))!;
        }

        public async Task<bool> DeleteAsync(int faqId, int userId)
        {
            var faq = await _context.FAQs.FirstOrDefaultAsync(f => f.FaqId == faqId);

            if (faq == null)
                return false;

            // Soft delete
            faq.IsActive = false;
            faq.UpdatedByUserId = userId;
            faq.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task IncrementViewCountAsync(int faqId)
        {
            var faq = await _context.FAQs.FirstOrDefaultAsync(f => f.FaqId == faqId);
            if (faq != null)
            {
                faq.ViewCount++;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<FAQ?> RecordFeedbackAsync(int faqId, bool isHelpful)
        {
            var faq = await _context.FAQs.FirstOrDefaultAsync(f => f.FaqId == faqId);
            if (faq == null)
                return null;

            if (isHelpful)
                faq.HelpfulCount++;
            else
                faq.NotHelpfulCount++;

            await _context.SaveChangesAsync();
            return faq;
        }

        public async Task<StatisticsDto> GetStatisticsAsync()
        {
            var totalFAQs = await _context.FAQs.CountAsync(f => f.IsActive);
            var totalCategories = await _context.Categories.CountAsync(c => c.IsActive);
            var totalTags = await _context.Tags.CountAsync(t => t.IsActive);
            var totalUsers = await _context.Users.CountAsync(u => u.IsActive);
            var totalViews = await _context.FAQs.Where(f => f.IsActive).SumAsync(f => f.ViewCount);
            var totalHelpfulVotes = await _context.FAQs.Where(f => f.IsActive).SumAsync(f => f.HelpfulCount);
            var totalNotHelpfulVotes = await _context.FAQs.Where(f => f.IsActive).SumAsync(f => f.NotHelpfulCount);

            return new StatisticsDto
            {
                TotalFAQs = totalFAQs,
                TotalCategories = totalCategories,
                TotalTags = totalTags,
                TotalUsers = totalUsers,
                TotalViews = totalViews,
                TotalHelpfulVotes = totalHelpfulVotes,
                TotalNotHelpfulVotes = totalNotHelpfulVotes
            };
        }

        private FAQDto MapToDto(FAQ faq)
        {
            return new FAQDto
            {
                FaqId = faq.FaqId,
                Question = faq.Question,
                Answer = faq.Answer,
                CategoryId = faq.CategoryId,
                CategoryName = faq.Category?.Name ?? string.Empty,
                CreatedByUserId = faq.CreatedByUserId,
                CreatedByUsername = faq.CreatedBy?.Username ?? string.Empty,
                CreatedByFullName = faq.CreatedBy?.FullName ?? string.Empty,
                UpdatedByUserId = faq.UpdatedByUserId,
                UpdatedByUsername = faq.UpdatedBy?.Username,
                UpdatedByFullName = faq.UpdatedBy?.FullName,
                CreatedAt = faq.CreatedAt,
                UpdatedAt = faq.UpdatedAt,
                ViewCount = faq.ViewCount,
                HelpfulCount = faq.HelpfulCount,
                NotHelpfulCount = faq.NotHelpfulCount,
                IsPublished = faq.IsPublished,
                Tags = faq.Tags?.Select(t => new TagDto
                {
                    TagId = t.TagId,
                    Name = t.Name,
                    CreatedAt = t.CreatedAt,
                    UsageCount = 0 // This would require additional query
                }).ToList() ?? new List<TagDto>()
            };
        }
    }
}
