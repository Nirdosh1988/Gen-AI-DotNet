using Microsoft.Extensions.AI;
using OllamaSharp;

namespace TextCompletion.Ollama
{
    public class ChatUsingOllama
    {
        IChatClient _chatClient = new OllamaApiClient(new Uri("http://localhost:11434/"), "qwen3:4b");
        List<ChatMessage> _messages = new();
        public async Task Run()
        {
            Console.WriteLine("Type 'exit' to quit");
            Console.WriteLine();
            while (true)
            {
                Console.Write("You: ");
                var userInput = Console.ReadLine();
                if (userInput?.ToLower() == "exit")
                {
                    break;
                }
                _messages.Add(new ChatMessage(ChatRole.User, userInput));
                // Stream the AI response in real time
                await foreach (var update in _chatClient.GetStreamingResponseAsync(_messages))
                {
                    Console.Write($"AI: {update.Text}");
                    _messages.Add(new ChatMessage(ChatRole.Assistant, update.Text));

                }

            }
        }
    }
}
