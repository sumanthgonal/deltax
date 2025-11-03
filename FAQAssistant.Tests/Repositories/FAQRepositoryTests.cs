using FAQAssistant.Core.DTOs;
using FAQAssistant.Core.Models;
using FAQAssistant.Infrastructure.Data;
using FAQAssistant.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace FAQAssistant.Tests.Repositories
{
    public class FAQRepositoryTests : IDisposable
    {
        private readonly FAQDbContext _context;
        private readonly FAQRepository _repository;

        public FAQRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<FAQDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new FAQDbContext(options);
            _repository = new FAQRepository(_context);

            SeedDatabase();
        }

        private void SeedDatabase()
        {
            var user = new User
            {
                UserId = 1,
                Username = "testuser",
                Email = "test@example.com",
                FullName = "Test User",
                PasswordHash = "hash",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var category = new Category
            {
                CategoryId = 1,
                Name = "Test Category",
                Description = "Test Description",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var tag1 = new Tag { TagId = 1, Name = "Tag1", CreatedAt = DateTime.UtcNow, IsActive = true };
            var tag2 = new Tag { TagId = 2, Name = "Tag2", CreatedAt = DateTime.UtcNow, IsActive = true };

            _context.Users.Add(user);
            _context.Categories.Add(category);
            _context.Tags.AddRange(tag1, tag2);
            _context.SaveChanges();
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateFAQ_WhenValidDataProvided()
        {
            // Arrange
            var createDto = new CreateFAQDto
            {
                Question = "What is the test question for FAQ creation?",
                Answer = "This is a test answer for FAQ creation that is at least 20 characters long.",
                CategoryId = 1,
                TagIds = new List<int> { 1, 2 }
            };

            // Act
            var result = await _repository.CreateAsync(createDto, 1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(createDto.Question, result.Question);
            Assert.Equal(createDto.Answer, result.Answer);
            Assert.Equal(createDto.CategoryId, result.CategoryId);
            Assert.Equal(2, result.Tags.Count);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnFAQ_WhenFAQExists()
        {
            // Arrange
            var createDto = new CreateFAQDto
            {
                Question = "What is the test question for retrieval?",
                Answer = "This is a test answer for retrieval that is at least 20 characters long.",
                CategoryId = 1,
                TagIds = new List<int> { 1 }
            };
            var created = await _repository.CreateAsync(createDto, 1);

            // Act
            var result = await _repository.GetByIdAsync(created.FaqId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(created.FaqId, result.FaqId);
            Assert.Equal(createDto.Question, result.Question);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenFAQDoesNotExist()
        {
            // Act
            var result = await _repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task SearchAsync_ShouldReturnFilteredResults_WhenSearchTermProvided()
        {
            // Arrange
            await _repository.CreateAsync(new CreateFAQDto
            {
                Question = "How do I reset my password?",
                Answer = "You can reset your password by clicking the forgot password link on the login page.",
                CategoryId = 1
            }, 1);

            await _repository.CreateAsync(new CreateFAQDto
            {
                Question = "How do I change my email address?",
                Answer = "You can change your email address in your account settings under profile information.",
                CategoryId = 1
            }, 1);

            var searchDto = new FAQSearchDto
            {
                SearchTerm = "password",
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await _repository.SearchAsync(searchDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.TotalCount);
            Assert.Contains("password", result.Items[0].Question.ToLower());
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateFAQ_WhenValidDataProvided()
        {
            // Arrange
            var createDto = new CreateFAQDto
            {
                Question = "Original question for update test?",
                Answer = "This is the original answer for the update test that is at least 20 characters long.",
                CategoryId = 1
            };
            var created = await _repository.CreateAsync(createDto, 1);

            var updateDto = new UpdateFAQDto
            {
                Question = "Updated question for update test?",
                Answer = "This is the updated answer for the update test that is at least 20 characters long.",
                CategoryId = 1,
                TagIds = new List<int> { 1 }
            };

            // Act
            var result = await _repository.UpdateAsync(created.FaqId, updateDto, 1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(updateDto.Question, result.Question);
            Assert.Equal(updateDto.Answer, result.Answer);
        }

        [Fact]
        public async Task DeleteAsync_ShouldSoftDeleteFAQ_WhenFAQExists()
        {
            // Arrange
            var createDto = new CreateFAQDto
            {
                Question = "Question to be deleted for test?",
                Answer = "This is an answer that will be deleted in the test, and it's at least 20 characters.",
                CategoryId = 1
            };
            var created = await _repository.CreateAsync(createDto, 1);

            // Act
            var result = await _repository.DeleteAsync(created.FaqId, 1);

            // Assert
            Assert.True(result);
            var deleted = await _repository.GetByIdAsync(created.FaqId);
            Assert.Null(deleted); // Should not be retrievable after soft delete
        }

        [Fact]
        public async Task IncrementViewCountAsync_ShouldIncreaseViewCount()
        {
            // Arrange
            var createDto = new CreateFAQDto
            {
                Question = "Question for view count test?",
                Answer = "This is an answer for the view count test that is at least 20 characters long.",
                CategoryId = 1
            };
            var created = await _repository.CreateAsync(createDto, 1);
            var initialViewCount = created.ViewCount;

            // Act
            await _repository.IncrementViewCountAsync(created.FaqId);
            var updated = await _repository.GetByIdAsync(created.FaqId);

            // Assert
            Assert.NotNull(updated);
            Assert.Equal(initialViewCount + 1, updated.ViewCount);
        }

        [Fact]
        public async Task RecordFeedbackAsync_ShouldIncreaseHelpfulCount_WhenIsHelpfulTrue()
        {
            // Arrange
            var createDto = new CreateFAQDto
            {
                Question = "Question for feedback test?",
                Answer = "This is an answer for the feedback test that is at least 20 characters long.",
                CategoryId = 1
            };
            var created = await _repository.CreateAsync(createDto, 1);

            // Act
            var result = await _repository.RecordFeedbackAsync(created.FaqId, true);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.HelpfulCount);
            Assert.Equal(0, result.NotHelpfulCount);
        }

        [Fact]
        public async Task GetStatisticsAsync_ShouldReturnCorrectCounts()
        {
            // Arrange
            await _repository.CreateAsync(new CreateFAQDto
            {
                Question = "First FAQ question for statistics test?",
                Answer = "This is the first answer for statistics test with at least 20 characters.",
                CategoryId = 1
            }, 1);

            await _repository.CreateAsync(new CreateFAQDto
            {
                Question = "Second FAQ question for statistics test?",
                Answer = "This is the second answer for statistics test with at least 20 characters.",
                CategoryId = 1
            }, 1);

            // Act
            var result = await _repository.GetStatisticsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.TotalFAQs);
            Assert.Equal(1, result.TotalCategories);
            Assert.Equal(2, result.TotalTags);
            Assert.Equal(1, result.TotalUsers);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
