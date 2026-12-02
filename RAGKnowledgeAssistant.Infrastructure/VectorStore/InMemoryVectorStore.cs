using System.Collections.Concurrent;
using RAGKnowledgeAssistant.Application.Abstractions;
using RAGKnowledgeAssistant.Domain.Entities;

namespace RAGKnowledgeAssistant.Infrastructure.VectorStore;

public class InMemoryVectorStore : IVectorStore
{
    private readonly ConcurrentDictionary<Guid, DocumentChunk> _chunks = new();

    public void Add(DocumentChunk chunk)
    {
        if (chunk.Embedding.Length == 0)
            throw new ArgumentException("Chunk embedding cannot be empty.");

        _chunks[chunk.Id] = chunk;
    }

    public IReadOnlyList<VectorSearchResult> Search(
        float[] queryEmbedding,
        int topK = 3)
    {
        if (queryEmbedding.Length == 0)
            throw new ArgumentException("Query embedding cannot be empty.");

        if (topK <= 0)
            throw new ArgumentException("topK must be greater than zero.");

        return _chunks.Values
            .Select(chunk => new VectorSearchResult(
                chunk,
                CalculateCosineSimilarity(queryEmbedding, chunk.Embedding)))
            .OrderByDescending(result => result.SimilarityScore)
            .Take(topK)
            .ToList();
    }

    private static float CalculateCosineSimilarity(
        float[] vectorA,
        float[] vectorB)
    {
        if (vectorA.Length != vectorB.Length)
            throw new ArgumentException("Embedding dimensions do not match.");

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

        return (float)(dotProduct /
            (Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB)));
    }
}
