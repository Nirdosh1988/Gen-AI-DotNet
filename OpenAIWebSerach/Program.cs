using OpenAI.Responses;
#pragma warning disable OPENAI001

string key = Environment.GetEnvironmentVariable("OPENAI_API_KEY")!;
ResponsesClient client = new(key);

CreateResponseOptions requestBody = new()
{
    Model = "gpt-5",
    Tools =
    {
        ResponseTool.CreateWebSearchTool()
    }
};

Console.WriteLine("===================================");
Console.WriteLine(" Open AI Web Search tool Demo");
Console.WriteLine("===================================");
Console.WriteLine("Ask any question (type 'exit' to quit):");

while (true)
{
    Console.Write("You: ");
    string? question = Console.ReadLine();

    if (question is null || question.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    if (string.IsNullOrWhiteSpace(question))
    {
        continue;
    }
    requestBody.InputItems.Add(ResponseItem.CreateUserMessageItem(question));

    ResponseResult response = await client.CreateResponseAsync(requestBody);
    Console.WriteLine($"answer: {response.GetOutputText()}");

    bool isWebSearch = false;
    foreach(var item in response.OutputItems)
    {
        if(item.GetType().Name.Contains("WebSearch"))
        {
            isWebSearch = true;
        }
    }
    Console.WriteLine($"This is web search response true/ false: {isWebSearch}");
    Console.Out.Flush();
}
