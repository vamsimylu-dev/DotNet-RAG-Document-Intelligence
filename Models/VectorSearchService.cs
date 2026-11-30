
using LargeDocumentRAG.Models;

namespace LargeDocumentRAG.Services;

public class VectorSearchService
{
    public List<SearchResult> Search(
        float[] queryEmbedding,
        List<VectorRecord> records,
        int topK = 3)
    {
        if (queryEmbedding.Length != 1024)
            throw new ArgumentException("Invalid query embedding dimensions.");

        var results = new List<SearchResult>();

        foreach (var record in records)
        {
            if (record.Embedding.Length != queryEmbedding.Length)
                continue;

            double similarity = CosineSimilarity(
                queryEmbedding,
                record.Embedding);

            results.Add(new SearchResult
            {
                Record = record,
                SimilarityScore = similarity
            });
        }

        return results
            .OrderByDescending(x => x.SimilarityScore)
            .Take(topK)
            .ToList();
    }

    private static double CosineSimilarity(
        float[] vectorA,
        float[] vectorB)
    {
        double dotProduct = 0;
        double magnitudeA = 0;
        double magnitudeB = 0;

        for (int i = 0; i < vectorA.Length; i++)
        {
            dotProduct += vectorA[i] * vectorB[i];

            magnitudeA += vectorA[i] * vectorA[i];

            magnitudeB += vectorB[i] * vectorB[i];
        }

        if (magnitudeA == 0 || magnitudeB == 0)
            return 0;

        return dotProduct /
            (Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB));
    }
}
