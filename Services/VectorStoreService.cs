
using System.Text.Json;
using LargeDocumentRAG.Models;

namespace LargeDocumentRAG.Services;

public class VectorStoreService
{
    private readonly string _filePath;

    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public VectorStoreService(string filePath)
    {
        _filePath = filePath;
    }

    public async Task SaveAsync(List<VectorRecord> records)
    {
        string? directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(records, _options);

        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task<List<VectorRecord>> LoadAsync()
    {
        if (!File.Exists(_filePath))
            return new List<VectorRecord>();

        string json = await File.ReadAllTextAsync(_filePath);

        return JsonSerializer.Deserialize<List<VectorRecord>>(json)
               ?? new List<VectorRecord>();
    }
}
