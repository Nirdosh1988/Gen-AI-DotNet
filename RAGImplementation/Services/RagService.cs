using RAGImplementation.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAGImplementation.Services
{
    public class RagService
    {
        private readonly EmbeddingService _embeddingService;
        private readonly VectorSearchService _vectorSearchService;
        private readonly OllamaService _ollamaService;

        public RagService(
            EmbeddingService embeddingService,
            VectorSearchService vectorSearchService,
            OllamaService ollamaService)
        {
            _embeddingService = embeddingService;
            _vectorSearchService = vectorSearchService;
            _ollamaService = ollamaService;
        }

        public async Task<RagResponse> AskAsync(
            string question,
            CancellationToken cancellationToken = default)
        {
            // ==========================================
            // 1. Create embedding for question
            // ==========================================

            var questionEmbedding =
                await _embeddingService.CreateAsync(
                    question,
                    cancellationToken);

            // ==========================================
            // 2. Search similar chunks
            // ==========================================

            var results =
                await _vectorSearchService.SearchAsync(
                    questionEmbedding,
                    topK: 3,
                    cancellationToken);

            // ==========================================
            // 3. No results
            // ==========================================

            if (results.Count == 0)
            {
                return new RagResponse
                {
                    Answer =
                        "I don't know based on the provided documents.",

                    Sources = []
                };
            }

            // ==========================================
            // 4. Build context
            // ==========================================

            var context = string.Join(
                "\n\n",
                results.Select((x, index) =>
                    $"""
                SOURCE {index + 1}
                File: {x.FileName}
                Page: {x.PageNumber}

                {x.Text}
                """));

            // ==========================================
            // 5. Build RAG prompt
            // ==========================================

            var prompt = $"""
        You are an enterprise document assistant.

        Answer the user's question using ONLY
        the provided context.

        Do not use outside knowledge.

        If the answer is not available in the
        context, respond exactly with:

        I don't know based on the provided documents.

        Context:
        =========================

        {context}

        =========================

        User Question:
        {question}

        Provide a concise and accurate answer.
        """;

            // ==========================================
            // 6. Generate answer
            // ==========================================

            var answer =
                await _ollamaService.GenerateAsync(
                    prompt,
                    cancellationToken);

            // ==========================================
            // 7. Return answer + sources
            // ==========================================

            return new RagResponse
            {
                Answer = answer,

                Sources = results
                    .Select(x => new Source
                    {
                        FileName = x.FileName,

                        PageNumber = x.PageNumber,

                        Similarity = x.Similarity
                    })
                    .ToList()
            };
        }
    }
}
