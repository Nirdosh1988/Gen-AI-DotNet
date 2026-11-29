using OpenAI.Chat;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? throw new InvalidOperationException("Environment variable 'OPENAI_API_KEY' is not set");
var client = new ChatClient("gpt-4.1-mini", apiKey);
string imagePath = @"E:\Code Practice\Images\Birthday.png"; // Replace with the actual path to your image AdharCard.png

byte[] imageBytes = File.ReadAllBytes(imagePath);

var systemPrompt = """
You are an image data extraction engine.

Extract information ONLY from the uploaded image.

Rules:
- Never use external knowledge.
- Never guess or infer missing values.
- Preserve exact visible text.
- Return null for missing or unreadable fields.
- Do not correct spelling or numbers.
- Do not validate document authenticity.
- Return only structured JSON.

 Expected JSON Structure:
 {Name : "" , Gender : "" , AdharNumber : "" , DateOfBirth : ""}.
""";

var message = new List<ChatMessage>
{
    new SystemChatMessage(systemPrompt),
     new UserChatMessage(
        ChatMessageContentPart.CreateTextPart("Extract the Adhar card details Name, Gender, Adhar Number, and Date of Birth from the image."),
        ChatMessageContentPart.CreateImagePart(
            BinaryData.FromBytes(imageBytes),
            "image/png",
            ChatImageDetailLevel.High))
};

var chatCompletion = await client.CompleteChatAsync(message);

var jsonResponse = chatCompletion.Value.Content[0].Text;

Console.WriteLine(jsonResponse);
Console.ReadKey();