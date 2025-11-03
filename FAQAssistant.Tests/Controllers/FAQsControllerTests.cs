using FAQAssistant.API.Controllers;
using FAQAssistant.Core.DTOs;
using FAQAssistant.Core.Interfaces;
using FAQAssistant.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace FAQAssistant.Tests.Controllers
{
    public class FAQsControllerTests
    {
        private readonly Mock<IFAQRepository> _mockFaqRepository;
        private readonly Mock<IAIService> _mockAiService;
        private readonly FAQsController _controller;

        public FAQsControllerTests()
        {
            _mockFaqRepository = new Mock<IFAQRepository>();
            _mockAiService = new Mock<IAIService>();
            _controller = new FAQsController(_mockFaqRepository.Object, _mockAiService.Object);
        }

        [Fact]
        public async Task GetFAQ_ReturnsOkResult_WhenFAQExists()
        {
            // Arrange
            var faqId = 1;
            var faqDto = new FAQDto
            {
                FaqId = faqId,
                Question = "Test question?",
                Answer = "Test answer",
                CategoryId = 1,
                CategoryName = "Test Category",
                CreatedByUserId = 1,
                CreatedByUsername = "testuser",
                CreatedByFullName = "Test User"
            };

            _mockFaqRepository.Setup(repo => repo.GetByIdAsync(faqId))
                .ReturnsAsync(faqDto);

            _mockFaqRepository.Setup(repo => repo.IncrementViewCountAsync(faqId))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.GetFAQ(faqId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<FAQDto>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal(faqId, response.Data!.FaqId);
            _mockFaqRepository.Verify(repo => repo.IncrementViewCountAsync(faqId), Times.Once);
        }

        [Fact]
        public async Task GetFAQ_ReturnsNotFound_WhenFAQDoesNotExist()
        {
            // Arrange
            var faqId = 999;
            _mockFaqRepository.Setup(repo => repo.GetByIdAsync(faqId))
                .ReturnsAsync((FAQDto?)null);

            // Act
            var result = await _controller.GetFAQ(faqId);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<FAQDto>>(notFoundResult.Value);
            Assert.False(response.Success);
        }

        [Fact]
        public async Task SearchFAQs_ReturnsOkResult_WithSearchResults()
        {
            // Arrange
            var searchResult = new FAQSearchResultDto
            {
                Items = new List<FAQDto>
                {
                    new FAQDto { FaqId = 1, Question = "Question 1?", Answer = "Answer 1" },
                    new FAQDto { FaqId = 2, Question = "Question 2?", Answer = "Answer 2" }
                },
                TotalCount = 2,
                TotalPages = 1,
                CurrentPage = 1,
                PageSize = 10
            };

            _mockFaqRepository.Setup(repo => repo.SearchAsync(It.IsAny<FAQSearchDto>()))
                .ReturnsAsync(searchResult);

            // Act
            var result = await _controller.SearchFAQs("test", null, null, 1, 10);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<FAQSearchResultDto>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal(2, response.Data!.Items.Count);
        }

        [Fact]
        public async Task CreateFAQ_ReturnsCreatedResult_WhenValidDataProvided()
        {
            // Arrange
            var createDto = new CreateFAQDto
            {
                Question = "New question?",
                Answer = "New answer that is at least 20 characters long",
                CategoryId = 1,
                TagIds = new List<int> { 1, 2 }
            };

            var createdFaq = new FAQDto
            {
                FaqId = 1,
                Question = createDto.Question,
                Answer = createDto.Answer,
                CategoryId = createDto.CategoryId
            };

            _mockFaqRepository.Setup(repo => repo.CreateAsync(It.IsAny<CreateFAQDto>(), It.IsAny<int>()))
                .ReturnsAsync(createdFaq);

            // Act
            var result = await _controller.CreateFAQ(createDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var response = Assert.IsType<ApiResponse<FAQDto>>(createdResult.Value);
            Assert.True(response.Success);
            Assert.Equal(createDto.Question, response.Data!.Question);
        }

        [Fact]
        public async Task UpdateFAQ_ReturnsOkResult_WhenValidDataProvided()
        {
            // Arrange
            var faqId = 1;
            var updateDto = new UpdateFAQDto
            {
                Question = "Updated question?",
                Answer = "Updated answer that is at least 20 characters long",
                CategoryId = 1
            };

            var updatedFaq = new FAQDto
            {
                FaqId = faqId,
                Question = updateDto.Question,
                Answer = updateDto.Answer,
                CategoryId = updateDto.CategoryId
            };

            _mockFaqRepository.Setup(repo => repo.UpdateAsync(faqId, It.IsAny<UpdateFAQDto>(), It.IsAny<int>()))
                .ReturnsAsync(updatedFaq);

            // Act
            var result = await _controller.UpdateFAQ(faqId, updateDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<FAQDto>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal(updateDto.Question, response.Data!.Question);
        }

        [Fact]
        public async Task DeleteFAQ_ReturnsNoContent_WhenFAQExists()
        {
            // Arrange
            var faqId = 1;
            _mockFaqRepository.Setup(repo => repo.DeleteAsync(faqId, It.IsAny<int>()))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.DeleteFAQ(faqId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteFAQ_ReturnsNotFound_WhenFAQDoesNotExist()
        {
            // Arrange
            var faqId = 999;
            _mockFaqRepository.Setup(repo => repo.DeleteAsync(faqId, It.IsAny<int>()))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.DeleteFAQ(faqId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task RecordFeedback_ReturnsOkResult_WhenFAQExists()
        {
            // Arrange
            var faqId = 1;
            var feedbackDto = new FAQFeedbackDto { IsHelpful = true };
            var faq = new FAQ
            {
                FaqId = faqId,
                HelpfulCount = 1,
                NotHelpfulCount = 0
            };

            _mockFaqRepository.Setup(repo => repo.RecordFeedbackAsync(faqId, true))
                .ReturnsAsync(faq);

            // Act
            var result = await _controller.RecordFeedback(faqId, feedbackDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<object>>(okResult.Value);
            Assert.True(response.Success);
        }

        [Fact]
        public async Task SuggestAnswer_ReturnsOkResult_WhenValidQuestionProvided()
        {
            // Arrange
            var request = new SuggestAnswerRequestDto
            {
                Question = "What is a valid test question?"
            };

            var suggestion = new SuggestAnswerResponseDto
            {
                SuggestedAnswer = "This is a suggested answer",
                Model = "test-model",
                TokensUsed = 50,
                FromCache = false
            };

            _mockAiService.Setup(service => service.SuggestAnswerAsync(It.IsAny<SuggestAnswerRequestDto>()))
                .ReturnsAsync(suggestion);

            // Act
            var result = await _controller.SuggestAnswer(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<SuggestAnswerResponseDto>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal(suggestion.SuggestedAnswer, response.Data!.SuggestedAnswer);
        }

        [Fact]
        public async Task GetStatistics_ReturnsOkResult_WithStatistics()
        {
            // Arrange
            var statistics = new StatisticsDto
            {
                TotalFAQs = 10,
                TotalCategories = 5,
                TotalTags = 15,
                TotalUsers = 3,
                TotalViews = 100,
                TotalHelpfulVotes = 50,
                TotalNotHelpfulVotes = 5
            };

            _mockFaqRepository.Setup(repo => repo.GetStatisticsAsync())
                .ReturnsAsync(statistics);

            // Act
            var result = await _controller.GetStatistics();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<ApiResponse<StatisticsDto>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal(10, response.Data!.TotalFAQs);
        }
    }
}
