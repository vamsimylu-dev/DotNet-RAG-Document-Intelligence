using LargeDocumentRAG.Services;

using var httpClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:11434/"),
    Timeout = TimeSpan.FromMinutes(5)
};

IEmbeddingProvider embeddingProvider =
    new OllamaEmbeddingProvider(httpClient);

var chatService = new OllamaChatService(httpClient);

string vectorFile = Path.Combine(
    Directory.GetCurrentDirectory(),
    "vectors.json");

var vectorStore = new VectorStoreService(vectorFile);

var vectorSearch = new VectorSearchService();

var records = await vectorStore.LoadAsync();

if (records.Count == 0)
{
    Console.WriteLine("No vectors found. Run document indexing first.");
    return;
}

Console.WriteLine($"Loaded {records.Count} vectors.");

Console.WriteLine("\nLocal RAG Question Answering is ready!");

while (true)
{
    Console.WriteLine("\nEnter your question (or type exit):");

    string? question = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(question))
        continue;

    if (question.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    // 1. Generate question embedding
    float[] queryEmbedding =
        await embeddingProvider.GenerateEmbeddingAsync(question);

    // 2. Retrieve relevant document chunks
    var results = vectorSearch.Search(
        queryEmbedding,
        records,
        topK: 3);

    // 3. Prepare document context
    string context = string.Join(
        "\n\n",
        results.Select(result =>
            $"""
            Document: {result.Record.DocumentName}
            Page: {result.Record.PageNumber}
            Content: {result.Record.Content}
            """));

    Console.WriteLine("\nGenerating answer using Qwen3.5...");

    // 4. Generate final answer
    string answer = await chatService.GenerateAnswerAsync(
        question,
        context);

    Console.WriteLine("\n========== RAG ANSWER ==========");

    Console.WriteLine(answer);

    Console.WriteLine("\n========== SOURCES ==========");

    foreach (var result in results)
    {
        Console.WriteLine(
            $"{result.Record.DocumentName} | Page {result.Record.PageNumber} | " +
            $"Similarity: {result.SimilarityScore:P2}");
    }

    Console.WriteLine("\n===============================");
}