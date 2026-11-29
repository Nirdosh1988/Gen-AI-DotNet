using Npgsql;
using NpgsqlTypes;
using RAGImplementation.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAGImplementation.Services
{
    public class VectorSearchService
    {
        private readonly string _connectionString;

        public VectorSearchService(
            string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<SearchResult>> SearchAsync(
            float[] embedding,
            int topK = 3,
            CancellationToken cancellationToken = default)
        {
            var results = new List<SearchResult>();

            await using var connection =
                new NpgsqlConnection(_connectionString);

            await connection.OpenAsync(
                cancellationToken);

            const string sql = """
            SELECT
                dc.id,
                dc.document_id,
                dc.chunk_text,
                dc.page_number,
                d.file_name,

                1 - (dc.embedding <=> @embedding)
                    AS similarity

            FROM document_chunks dc

            INNER JOIN documents d
                ON d.id = dc.document_id

            ORDER BY dc.embedding <=> @embedding

            LIMIT @topK;
            """;

            await using var command =
                new NpgsqlCommand(sql, connection);

            // pgvector accepts the vector as string:
            // [0.123,0.456,...]

            command.Parameters.Add(
                new NpgsqlParameter(
                    "@embedding",
                    NpgsqlDbType.Text)
                {
                    Value = ToVectorString(embedding)
                });

            command.Parameters.Add(
                new NpgsqlParameter(
                    "@topK",
                    NpgsqlDbType.Integer)
                {
                    Value = topK
                });

            await using var reader =
                await command.ExecuteReaderAsync(
                    cancellationToken);

            while (await reader.ReadAsync(
                cancellationToken))
            {
                results.Add(new SearchResult
                {
                    Id = reader.GetInt32(0),

                    DocumentId =
                        reader.GetInt32(1),

                    Text =
                        reader.GetString(2),

                    PageNumber =
                        reader.GetInt32(3),

                    FileName =
                        reader.GetString(4),

                    Similarity =
                        reader.GetDouble(5)
                });
            }

            return results;
        }

        private static string ToVectorString(
            float[] vector)
        {
            return "[" +
                   string.Join(
                       ",",
                       vector.Select(x =>
                           x.ToString(
                               System.Globalization
                                   .CultureInfo
                                   .InvariantCulture))) +
                   "]";
        }
    }
}
