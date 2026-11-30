
using System.Net.Http.Json;
using LargeDocumentRAG.Models;

namespace LargeDocumentRAG.Services;

public class OllamaEmbeddingProvider : IEmbeddingProvider
{
    private readonly HttpClient _httpClient;

    private const string Model = "qwen3-embedding:0.6b";

    public OllamaEmbeddingProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Text cannot be empty.");

        var request = new
        {
            model = Model,
            input = text
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/embed",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<EmbeddingResponse>();

        var embedding = result?.Embeddings.FirstOrDefault();

        if (embedding == null || embedding.Length != 1024)
        {
            throw new InvalidOperationException(
                "Invalid embedding returned by Ollama.");
        }

        return embedding;
    }
}
