using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using Pgvector;


namespace RAGImplementation.Services
{
    public class DocumentRepository
    {
        private readonly NpgsqlDataSource _dataSource;

        public DocumentRepository(
            NpgsqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public async Task<int> AddDocumentAsync(
            string fileName)
        {
            const string sql = """
            INSERT INTO documents
            (
                file_name
            )
            VALUES
            (
                @fileName
            )
            RETURNING id;
            """;

            await using var command =
                _dataSource.CreateCommand(sql);

            command.Parameters.AddWithValue(
                "fileName",
                fileName);

            var result =
                await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task AddChunkAsync(
            int documentId,
            string text,
            int pageNumber,
            float[] embedding)
        {
            const string sql = """
            INSERT INTO document_chunks
            (
                document_id,
                chunk_text,
                page_number,
                embedding
            )
            VALUES
            (
                @documentId,
                @chunkText,
                @pageNumber,
                @embedding
            );
            """;

            await using var command =
                _dataSource.CreateCommand(sql);

            command.Parameters.AddWithValue(
                "documentId",
                documentId);

            command.Parameters.AddWithValue(
                "chunkText",
                text);

            command.Parameters.AddWithValue(
                "pageNumber",
                pageNumber);

            command.Parameters.AddWithValue(
                "embedding",
                new Vector(embedding));

            await command.ExecuteNonQueryAsync();
        }
    }
}
