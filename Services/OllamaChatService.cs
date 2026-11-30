using System.Net.Http.Json;
using LargeDocumentRAG.Models;

namespace LargeDocumentRAG.Services;

public class OllamaChatService
{
    private readonly HttpClient _httpClient;

    private const string Model = "qwen3.5:4b";

    public OllamaChatService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GenerateAnswerAsync(
        string question,
        string context)
    {
        var request = new
        {
            model = Model,
            stream = false,
            messages = new[]
            {
                new
                {
                    role = "system",
                    content = """
                    You are a helpful document question-answering assistant.

                    Answer questions using ONLY the provided document context.

                    Rules:
                    1. Do not invent information.
                    2. If the answer is not available in the context,
                       say: "The provided documents do not contain this information."
                    3. Give clear and concise answers.
                    4. Mention the document name and page number
                       when relevant.
                    """
                },
                new
                {
                    role = "user",
                    content = $"""
                    DOCUMENT CONTEXT:

                    {context}

                    QUESTION:

                    {question}

                    Provide the answer based only on the document context.
                    """
                }
            }
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/chat",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaChatResponse>();

        return result?.Message.Content
            ?? "No answer was generated.";
    }
}