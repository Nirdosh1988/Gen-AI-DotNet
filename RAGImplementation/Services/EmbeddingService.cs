using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace RAGImplementation.Services
{
    public class EmbeddingService
    {
        private readonly HttpClient _httpClient;

        private const string Model = "embeddinggemma";

        public EmbeddingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<float[]> CreateAsync(
            string text,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException(
                    "Text cannot be empty.",
                    nameof(text));
            }

            var request = new
            {
                model = Model,
                input = text
            };

            using var response =
                await _httpClient.PostAsJsonAsync(
                    "/api/embed",
                    request,
                    cancellationToken);

            response.EnsureSuccessStatusCode();

            var result =
                await response.Content
                    .ReadFromJsonAsync<EmbeddingResponse>(
                        cancellationToken);

            if (result?.Embeddings == null ||
                result.Embeddings.Count == 0)
            {
                throw new InvalidOperationException(
                    "No embedding was returned by Ollama.");
            }

            return result.Embeddings[0];
        }

        private class EmbeddingResponse
        {
            public List<float[]> Embeddings { get; set; } = [];
        }
    }
}
