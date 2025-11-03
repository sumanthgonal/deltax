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
    public class TagRepository : ITagRepository
    {
        private readonly FAQDbContext _context;

        public TagRepository(FAQDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TagDto>> GetAllAsync()
        {
            var tags = await _context.Tags
                .Where(t => t.IsActive)
                .OrderBy(t => t.Name)
                .ToListAsync();

            var tagDtos = new List<TagDto>();

            foreach (var tag in tags)
            {
                var usageCount = await _context.FAQs
                    .Where(f => f.IsActive && f.Tags.Any(t => t.TagId == tag.TagId))
                    .CountAsync();

                tagDtos.Add(new TagDto
                {
                    TagId = tag.TagId,
                    Name = tag.Name,
                    CreatedAt = tag.CreatedAt,
                    UsageCount = usageCount
                });
            }

            return tagDtos;
        }

        public async Task<TagDto?> GetByIdAsync(int tagId)
        {
            var tag = await _context.Tags
                .FirstOrDefaultAsync(t => t.TagId == tagId && t.IsActive);

            if (tag == null)
                return null;

            var usageCount = await _context.FAQs
                .Where(f => f.IsActive && f.Tags.Any(t => t.TagId == tagId))
                .CountAsync();

            return new TagDto
            {
                TagId = tag.TagId,
                Name = tag.Name,
                CreatedAt = tag.CreatedAt,
                UsageCount = usageCount
            };
        }

        public async Task<TagDto> CreateAsync(CreateTagDto createDto)
        {
            var tag = new Tag
            {
                Name = createDto.Name,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            return new TagDto
            {
                TagId = tag.TagId,
                Name = tag.Name,
                CreatedAt = tag.CreatedAt,
                UsageCount = 0
            };
        }

        public async Task<TagDto?> UpdateAsync(int tagId, UpdateTagDto updateDto)
        {
            var tag = await _context.Tags
                .FirstOrDefaultAsync(t => t.TagId == tagId && t.IsActive);

            if (tag == null)
                return null;

            tag.Name = updateDto.Name;

            await _context.SaveChangesAsync();

            var usageCount = await _context.FAQs
                .Where(f => f.IsActive && f.Tags.Any(t => t.TagId == tagId))
                .CountAsync();

            return new TagDto
            {
                TagId = tag.TagId,
                Name = tag.Name,
                CreatedAt = tag.CreatedAt,
                UsageCount = usageCount
            };
        }

        public async Task<bool> DeleteAsync(int tagId)
        {
            var tag = await _context.Tags
                .FirstOrDefaultAsync(t => t.TagId == tagId);

            if (tag == null)
                return false;

            // Soft delete
            tag.IsActive = false;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
