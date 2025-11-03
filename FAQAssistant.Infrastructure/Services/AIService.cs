using FAQAssistant.Core.DTOs;
using FAQAssistant.Core.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FAQAssistant.Infrastructure.Services
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly string _apiKey;
        private readonly string _apiEndpoint;
        private readonly string _model;

        public AIService(HttpClient httpClient, IMemoryCache cache, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _cache = cache;
            _apiKey = configuration["AI:ApiKey"] ?? throw new ArgumentNullException("AI:ApiKey not configured");
            _apiEndpoint = configuration["AI:Endpoint"] ?? "https://api.groq.com/openai/v1/chat/completions";
            _model = configuration["AI:Model"] ?? "llama-3.1-70b-versatile";
        }

        public async Task<SuggestAnswerResponseDto> SuggestAnswerAsync(SuggestAnswerRequestDto request)
        {
            // Generate cache key based on question
            var cacheKey = GenerateCacheKey(request.Question);

            // Check cache first
            if (_cache.TryGetValue<SuggestAnswerResponseDto>(cacheKey, out var cachedResponse))
            {
                cachedResponse!.FromCache = true;
                return cachedResponse;
            }

            // Build the prompt
            var systemPrompt = @"You are an AI assistant helping to draft answers for a FAQ system.
Your task is to provide clear, concise, and helpful answers to frequently asked questions.
The answers should be professional, accurate, and easy to understand.
Format your answers in a structured way with numbered steps or bullet points when appropriate.";

            var userPrompt = $"Please provide a comprehensive answer to the following FAQ question:\n\nQuestion: {request.Question}";

            if (!string.IsNullOrWhiteSpace(request.Context))
            {
                userPrompt += $"\n\nAdditional context: {request.Context}";
            }

            // Call AI API
            var requestBody = new
            {
                model = _model,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                },
                temperature = 0.7,
                max_tokens = 500
            };

            var requestContent = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            var response = await _httpClient.PostAsync(_apiEndpoint, requestContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"AI API request failed: {response.StatusCode} - {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var aiResponse = JsonSerializer.Deserialize<GroqResponse>(responseContent);

            if (aiResponse == null || aiResponse.Choices == null || aiResponse.Choices.Length == 0)
            {
                throw new Exception("Invalid response from AI API");
            }

            var suggestedAnswer = aiResponse.Choices[0].Message.Content.Trim();
            var tokensUsed = aiResponse.Usage?.TotalTokens ?? 0;

            var result = new SuggestAnswerResponseDto
            {
                SuggestedAnswer = suggestedAnswer,
                Model = _model,
                TokensUsed = tokensUsed,
                FromCache = false
            };

            // Cache the response for 1 hour
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));
            _cache.Set(cacheKey, result, cacheOptions);

            return result;
        }

        private string GenerateCacheKey(string question)
        {
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(question.ToLowerInvariant()));
            return $"ai_suggestion_{Convert.ToBase64String(hashBytes)}";
        }

        // Groq API Response Models
        private class GroqResponse
        {
            [JsonPropertyName("id")]
            public string? Id { get; set; }

            [JsonPropertyName("choices")]
            public GroqChoice[]? Choices { get; set; }

            [JsonPropertyName("usage")]
            public GroqUsage? Usage { get; set; }
        }

        private class GroqChoice
        {
            [JsonPropertyName("index")]
            public int Index { get; set; }

            [JsonPropertyName("message")]
            public GroqMessage Message { get; set; } = new();

            [JsonPropertyName("finish_reason")]
            public string? FinishReason { get; set; }
        }

        private class GroqMessage
        {
            [JsonPropertyName("role")]
            public string Role { get; set; } = string.Empty;

            [JsonPropertyName("content")]
            public string Content { get; set; } = string.Empty;
        }

        private class GroqUsage
        {
            [JsonPropertyName("prompt_tokens")]
            public int PromptTokens { get; set; }

            [JsonPropertyName("completion_tokens")]
            public int CompletionTokens { get; set; }

            [JsonPropertyName("total_tokens")]
            public int TotalTokens { get; set; }
        }
    }
}
