using Npgsql;
using RAGImplementation.Services;

var connectionString =
    "Host=localhost;" +
    "Port=5432;" +
    "Database=localrag;" +
    "Username=postgres;" +
    "Password=sa;";

var dataSourceBuilder =
    new NpgsqlDataSourceBuilder(
        connectionString);

dataSourceBuilder.UseVector();

await using var dataSource =
    dataSourceBuilder.Build();

var httpClient = new HttpClient
{
    BaseAddress =
        new Uri("http://localhost:11434"),

    Timeout =
        TimeSpan.FromMinutes(5)
};

var embeddingService =
    new EmbeddingService(httpClient);

var vectorSearchService =
    new VectorSearchService(connectionString);

var ollamaService =
    new OllamaService(httpClient);

var ragService =
    new RagService(
        embeddingService,
        vectorSearchService,
        ollamaService);


Console.WriteLine(
    "====================================");

Console.WriteLine(
    "       LOCAL RAG APPLICATION");

Console.WriteLine(
    "====================================");


while (true)
{
    Console.WriteLine();
    Console.Write(
        "Ask question (exit to quit): ");

    var question =
        Console.ReadLine();

    if (string.IsNullOrWhiteSpace(question))
        continue;

    if (question.Equals(
        "exit",
        StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    try
    {
        Console.WriteLine();
        Console.WriteLine(
            "Searching documents...");

        var response =
            await ragService.AskAsync(question);

        Console.WriteLine();
        Console.WriteLine(
            "====================================");

        Console.WriteLine("ANSWER");

        Console.WriteLine(
            "====================================");

        Console.WriteLine(
            response.Answer);

        Console.WriteLine();
        Console.WriteLine("SOURCES");

        foreach (var source in response.Sources)
        {
            Console.WriteLine(
                $"{source.FileName} " +
                $"| Page {source.PageNumber} " +
                $"| Score {source.Similarity:F3}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine(
            $"ERROR: {ex.Message}");
    }
}