using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace RAGImplementation.Services
{
    public class OllamaService
    {
        private readonly HttpClient _httpClient;

        private const string Model = "qwen3:1.7b";

        public OllamaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GenerateAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                throw new ArgumentException(
                    "Prompt cannot be empty.",
                    nameof(prompt));
            }

            var request = new
            {
                model = Model,

                messages = new[]
                {
                new
                {
                    role = "user",
                    content = prompt
                }
            },

                stream = false
            };

            using var response =
                await _httpClient.PostAsJsonAsync(
                    "/api/chat",
                    request,
                    cancellationToken);

            response.EnsureSuccessStatusCode();

            var result =
                await response.Content
                    .ReadFromJsonAsync<ChatResponse>(
                        cancellationToken);

            return result?.Message?.Content
                   ?? string.Empty;
        }

        private class ChatResponse
        {
            public MessageResponse Message { get; set; } = new();
        }

        private class MessageResponse
        {
            public string Content { get; set; } = string.Empty;
        }
    }
}
