                                           **GenAI-DotNet**
**Funtion Call -** 
A .NET console application demonstrating Function Calling using Microsoft.Extensions.AI and GitHub Models.

**Key Features**

Use a list to highlight why someone should care.
 -> Uses gpt-4o-mini via GitHub Models.
 -> Demonstrates asynchronous tool calling.
 -> Lightweight implementation without Semantic Kernel.

**Prerequisites**
.NET 8.0 or 9.0 SDK
A GitHub Personal Access Token (PAT)
Setup
Clone the repo: git clone ...
Set your secret: dotnet user-secrets set "GitHubModels:Token" "your_token_here"
Run the app: dotnet run

// Example of adding a weather tool
var chatOptions = new ChatOptions {
    Tools = [AIFunctionFactory.Create(GetWeatherAsync, "get_weather", "Get weather")]
};

**Technologies Used**
.NET 9 , .NET 10
Microsoft.Extensions.AI
Azure.AI.Inference (GitHub Models)


---------29 Nov 2026------------------------
Output Strcture

# Adhar Card Image Extraction using OpenAI ChatClient

## 1. Project Overview

This project demonstrates how to extract Adhar card information directly from an uploaded image using OpenAI Vision capabilities, C# and the OpenAI .NET SDK.

The application uses the `ChatClient` API with Structured Outputs (JSON Schema) to extract specific information from a Adhar card image and return it as a strongly typed C# object.

**Important:** This project focuses only on image-based data extraction. It does not verify Adhar card authenticity or validate the extracted information against government records.

## 2. Technology Stack

- C#
- Console Application
- .NET 9
- OpenAI .NET SDK
- OpenAI Chat Completions API
- OpenAI Vision Model (`gpt-4o`)
- Structured Outputs
- JSON Schema
- System.Text.Json

## 3. Architecture

```text
          Client Application
                 |
                 |
          Upload Adhar Image ( Read from folder)
                 |
                 |
          Console Application
                 |
                 |
             ChatClient
                 |
                 |
          OpenAI Vision Model
                 |
                 |
         Image-Based Extraction
                 |
                 |
        Structured JSON Output
                 |
                 |
         C# Object Deserialization
                 |
                 |
           AdharCardData Object
```

## 4. Features

- Extract Adhar card details directly from images.
- No separate OCR service is required in this implementation.
- Uses OpenAI Vision capabilities to interpret image content.
- Uses strict JSON Schema for structured responses.
- Maps the JSON response directly into a C# model.
- Does not generate missing or unreadable information.
- Returns `null` for missing or unclear fields.
- Extracts only information visible in the uploaded image.

## 5. Information Extracted

| Field | Description |
|---|---|
| Name | Adhar card holder's name |
| FatherName | Father's name |
| AdharNumber | Adhar number |
| DateOfBirth | Date of birth |

## 6. Prerequisites

Before running the application, ensure you have:

1. .NET 9 SDK or compatible target framework.
2. OpenAI API key.
3. Visual Studio or VS Code.
4. Internet connectivity to access OpenAI APIs.

## 7. NuGet Package Installation

Install the official OpenAI SDK:

```bash
dotnet add package OpenAI
```

## 8. Configuration

Configure your OpenAI API key using an environment variable or a secure secret store.

For local development:

```bash
dotnet user-secrets init

dotnet user-secrets set "OpenAI:ApiKey" "YOUR_API_KEY"
```

## 9. Extraction Prompt

The application uses a strict system prompt to ensure that the model extracts information only from the uploaded image.

Key instructions:

- Extract information only from the uploaded image.
- Do not use external knowledge or assumptions.
- Do not guess missing information.
- Preserve the exact visible text.
- Return null for unreadable or missing fields.
- Do not correct spelling or numbers.
- Do not validate document authenticity.
- Return only the JSON matching the defined schema.

## 10. Structured Output

The application defines a JSON Schema containing the required Adhar card fields.

Example response:

```json
{
  "name": "RAHUL KUMAR",
  "Gender": "Male",
  "AdharNumber": "1213 3123 1212 1212",
  "dateOfBirth": "15/08/1990"
}
```

The JSON response is deserialized into the following C# model:

```csharp
    public class AdharCardData
    {
        public string? Name { get; set; }

        public string? Gender { get; set; }

        public string? AdharNumber { get; set; }

        public string? DateOfBirth { get; set; }
    }
```

## 11. Execution Flow

1. Client uploads a Adhar card image.
2. ASP.NET Core receives the image.
3. The image is converted into binary data.
4. ChatClient sends the image and system prompt to OpenAI.
5. OpenAI Vision analyzes the image.
6. Structured Output ensures the response follows the JSON Schema.
7. C# deserializes the JSON response into `AdharCardData`.
8. The application returns the extracted information.

## 12. Error Handling and Validation

Recommended production checks:

- Validate image file size.
- Allow only supported image formats.
- Handle empty or invalid images.
- Handle OpenAI API failures and timeouts.
- Handle rate limits.
- Handle empty or incomplete model responses.
- Validate Adhar format independently in C#.
- Send uncertain extractions for manual review.

## 13. Important Security Considerations

- Never commit API keys to source control.
- Store API keys in Azure Key Vault or environment variables.
- Protect uploaded Adhar images and extracted personal information.
- Avoid logging Adhar numbers or complete card images.
- Apply appropriate data retention and deletion policies.
- Use HTTPS for all API communications.
- Restrict access to uploaded documents.

## 14. Limitations

- Extraction accuracy depends on image quality.
- Blurred, rotated or damaged images can cause incorrect extraction.
- Structured Output guarantees schema conformity, not factual accuracy.
- The model cannot independently establish whether a Adhar card is genuine.
- Extracted values must be independently validated before business use.

## 15. Future Enhancements

- Integrate Adhar verification with an authorized verification provider.
- Add support for Aadhaar and other identity documents.
- Implement confidence and uncertainty assessment.
- Add image quality checks.
- Add human review for low-quality extractions.
- Implement secure document storage.
- Add audit logging and monitoring.
- Deploy the application to Azure App Service.

## 16. Conclusion

This project demonstrates how OpenAI Vision and Structured Outputs can simplify image-based information extraction in .NET applications.

By combining `ChatClient`, JSON Schema and C# deserialization, developers can build structured AI-powered document extraction solutions without implementing a separate OCR pipeline.

**Note:** This is an image-based extraction POC, not a complete KYC or identity verification solution.




