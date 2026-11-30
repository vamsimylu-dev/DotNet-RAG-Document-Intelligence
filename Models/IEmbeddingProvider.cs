
namespace LargeDocumentRAG.Services;

public interface IEmbeddingProvider
{
    Task<float[]> GenerateEmbeddingAsync(string text);
}
